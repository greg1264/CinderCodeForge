// CinderCode Forge - Copyright (C) 2026 Gform
// SPDX-License-Identifier: GPL-3.0-or-later. Additional terms (keep the credit, mark changes): see NOTICE.md

using System.Text;

namespace CppSnippetPad
{
    /// <summary>
    /// Reads the header of a .gguf model file (no weights are loaded) to learn:
    ///  - the architecture and number of layers
    ///  - how big each layer's "expert" weights are, and how big everything else is
    ///  - roughly how much context memory (KV cache) one token needs
    /// Used to pick how many layers' experts fit under the GPU memory limit.
    /// </summary>
    public sealed class GgufInfo
    {
        public string Arch = "";
        public int BlockCount;
        public long FileSize;
        public long OtherBytes;                                     // everything that is not an expert weight
        public long CpuOnlyBytes;                                   // kept off the card on purpose (Qwen4's n-gram table)
        public Dictionary<int, long> ExpertBytes = new();           // layer -> its expert weights
        public long KvBytesPerToken;                                // 0 = unknown

        public bool IsMoE => ExpertBytes.Count > 0;
        public bool IsQwen35Family => Arch.StartsWith("qwen35", StringComparison.OrdinalIgnoreCase);   // Qwen3.5 / 3.6 (think first)

        private static readonly Dictionary<string, GgufInfo> _cache = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>Header info for a file, or null if it can't be read. Cached per file.</summary>
        public static GgufInfo TryRead(string path)
        {
            try
            {
                var fi = new FileInfo(path);
                string key = path + "|" + fi.Length + "|" + fi.LastWriteTimeUtc.Ticks;
                lock (_cache)
                    if (_cache.TryGetValue(key, out var hit)) return hit;
                var info = Read(path);
                lock (_cache) _cache[key] = info;
                return info;
            }
            catch { return null; }
        }

        private static GgufInfo Read(string path)
        {
            var info = new GgufInfo();
            using var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 1 << 20);
            using var r = new BinaryReader(fs, Encoding.UTF8);
            info.FileSize = fs.Length;

            if (r.ReadUInt32() != 0x46554747) throw new InvalidDataException("not a GGUF file");   // "GGUF"
            uint version = r.ReadUInt32();
            if (version < 2) throw new InvalidDataException("GGUF version " + version + " is too old");
            long tensorCount = (long)r.ReadUInt64();
            long kvCount = (long)r.ReadUInt64();

            // ---- metadata (only the few numbers we need are kept) ----
            var nums = new Dictionary<string, long>(StringComparer.Ordinal);
            var arrays = new Dictionary<string, List<long>>(StringComparer.Ordinal);
            uint alignment = 32;
            for (long i = 0; i < kvCount; i++)
            {
                string k = ReadString(r);
                uint type = r.ReadUInt32();
                if (type == 8)
                {
                    string v = ReadString(r);
                    if (k == "general.architecture") info.Arch = v;
                }
                else if (type == 9)
                {
                    uint itemType = r.ReadUInt32();
                    long count = (long)r.ReadUInt64();
                    bool keep = k.Contains(".attention.head_count") && count <= 4096;
                    var list = keep ? new List<long>() : null;
                    for (long j = 0; j < count; j++)
                    {
                        long v = ReadScalar(r, itemType);
                        list?.Add(v);
                    }
                    if (keep) arrays[k] = list;
                }
                else
                {
                    long v = ReadScalar(r, type);
                    nums[k] = v;
                    if (k == "general.alignment" && v > 0) alignment = (uint)v;
                }
            }

            string a = info.Arch;
            info.BlockCount = (int)Get(nums, a + ".block_count");

            // ---- tensor list: name + where its data starts ----
            var tensors = new List<(string name, long offset)>();
            for (long i = 0; i < tensorCount; i++)
            {
                string name = ReadString(r);
                uint nd = r.ReadUInt32();
                for (int d = 0; d < nd; d++) r.ReadUInt64();
                r.ReadUInt32();                       // type
                long off = (long)r.ReadUInt64();
                tensors.Add((name, off));
            }
            long dataStart = (fs.Position + alignment - 1) / alignment * alignment;

            // size of each tensor = gap to the next one (the file stores them back to back)
            var sorted = tensors.OrderBy(t => t.offset).ToList();
            for (int i = 0; i < sorted.Count; i++)
            {
                long end = i + 1 < sorted.Count ? sorted[i + 1].offset : info.FileSize - dataStart;
                long size = Math.Max(0, end - sorted[i].offset);
                string n = sorted[i].name;
                int layer = ExpertLayer(n);
                if (layer >= 0) info.ExpertBytes[layer] = info.ExpertBytes.GetValueOrDefault(layer) + size;
                else if (n.StartsWith("per_layer_token_embd", StringComparison.Ordinal)) info.CpuOnlyBytes += size;   // Qwen4 n-gram table: never on the card
                else info.OtherBytes += size;
            }

            // ---- context memory per token (f16 K + V on the layers that have attention) ----
            long keyLen = Get(nums, a + ".attention.key_length");
            long valLen = Get(nums, a + ".attention.value_length");
            long heads = Get(nums, a + ".attention.head_count");
            long embed = Get(nums, a + ".embedding_length");
            if (keyLen == 0 && heads > 0) keyLen = embed / heads;
            if (valLen == 0) valLen = keyLen;
            long kvSum = 0;
            if (arrays.TryGetValue(a + ".attention.head_count_kv", out var perLayer))
                kvSum = perLayer.Sum();                                   // 0 on layers without attention
            else
            {
                long kvHeads = Get(nums, a + ".attention.head_count_kv");
                if (kvHeads == 0) kvHeads = heads;
                long interval = Get(nums, a + ".full_attention_interval");
                long attnLayers = interval > 1 ? info.BlockCount / interval : info.BlockCount;
                kvSum = kvHeads * attnLayers;
            }
            info.KvBytesPerToken = kvSum * (keyLen + valLen) * 2;
            return info;
        }

        /// <summary>"blk.12.ffn_up_exps.weight" -> 12 (routed experts only; shared experts "_shexp" stay with the rest).</summary>
        private static int ExpertLayer(string name)
        {
            if (!name.StartsWith("blk.", StringComparison.Ordinal) || !name.Contains("_exps")) return -1;
            int dot = name.IndexOf('.', 4);
            return dot > 4 && int.TryParse(name.AsSpan(4, dot - 4), out int n) && name.IndexOf(".ffn_", dot, StringComparison.Ordinal) == dot ? n : -1;
        }

        private static long Get(Dictionary<string, long> d, string k) => d.TryGetValue(k, out var v) ? v : 0;

        private static string ReadString(BinaryReader r)
        {
            long len = (long)r.ReadUInt64();
            if (len < 0 || len > 1 << 24) throw new InvalidDataException("bad string length");
            return Encoding.UTF8.GetString(r.ReadBytes((int)len));
        }

        private static long ReadScalar(BinaryReader r, uint type)
        {
            switch (type)
            {
                case 0: return r.ReadByte();
                case 1: return r.ReadSByte();
                case 2: return r.ReadUInt16();
                case 3: return r.ReadInt16();
                case 4: return r.ReadUInt32();
                case 5: return r.ReadInt32();
                case 6: return (long)r.ReadSingle();
                case 7: return r.ReadByte();
                case 8: ReadString(r); return 0;
                case 10: return (long)r.ReadUInt64();
                case 11: return r.ReadInt64();
                case 12: return (long)r.ReadDouble();
                case 9:
                {
                    uint it = r.ReadUInt32();
                    long c = (long)r.ReadUInt64();
                    for (long j = 0; j < c; j++) ReadScalar(r, it);
                    return 0;
                }
                default: throw new InvalidDataException("unknown GGUF value type " + type);
            }
        }

        // ---------------------------------------------------------
        //  how many layers' experts fit on the GPU
        // ---------------------------------------------------------
        /// <summary>Room kept free on the card for the engine's work buffers (prompt reading, the word scores).</summary>
        public const long WorkBufferBytes = 1200L * 1024 * 1024;

        /// <summary>GPU memory used with the first n layers' experts on the card (plus everything else and the context memory).</summary>
        public long GpuBytesWith(int n, uint contextSize)
        {
            long experts = 0;
            for (int i = 0; i < n; i++) experts += ExpertBytes.GetValueOrDefault(i);
            long kv = (KvBytesPerToken > 0 ? KvBytesPerToken : 100 * 1024) * contextSize;
            return OtherBytes + experts + kv + WorkBufferBytes;
        }

        /// <summary>The most layers whose experts fit under the limit (0 if even the rest doesn't fit).</summary>
        public int ExpertLayersThatFit(long limitBytes, uint contextSize)
        {
            int n = 0;
            while (n < BlockCount && GpuBytesWith(n + 1, contextSize) <= limitBytes) n++;
            return n;
        }
    }
}
