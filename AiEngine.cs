// CinderCode Forge - Copyright (C) 2026 Gform
// SPDX-License-Identifier: GPL-3.0-or-later. Additional terms (keep the credit, mark changes): see NOTICE.md

using System.Net.Http;
using System.Runtime.CompilerServices;

namespace CppSnippetPad
{
    /// <summary>
    /// Runs a local GGUF model (Qwen2.5-Coder 7B or Qwen3-Coder 30B) through LLamaSharp.
    /// The 30B is split: some layers on the GPU, the rest in system RAM on the CPU.
    /// GPU = Vulkan backend (works on AMD cards like the RX 5700 XT).
    /// LLama types are written out in full on purpose so they never clash with WinForms names.
    /// </summary>
    public sealed class AiEngine : IDisposable
    {
        // ---------------------------------------------------------
        //  the models you can pick in the AI tab
        // ---------------------------------------------------------
        public sealed class ModelInfo
        {
            public string Key;              // short id, used for the settings file names
            public string Name;             // shown in the dropdown
            public string File;             // default file name when downloading
            public string Url;              // download link
            public string SizeText;         // "4.7 GB"
            public int DefaultGpuLayers;    // how many layers go on the GPU (99 = all of them)
            public uint ContextSize;        // tokens the model can see at once (guide + real code + your code + answer)
            public bool IsMoE;              // mixture-of-experts: split by "experts" instead of by whole layers
            public int LayerCount;          // layers in the model (MoE only, used to build the expert split)
            public int DefaultGpuExperts;   // MoE only: how many layers keep their experts on the GPU
            public int MaxAnswerTokens;     // longest answer before it stops (also limited by what's left of the context)
            public float Temperature = 0.2f;    // lower = safer, but too low makes big models loop
            public float RepeatPenalty = 1.0f;  // > 1 makes repeating the same text less likely (1 = off)
            public int TopK = 40;
            public float TopP = 0.9f;
            public bool Thinks;             // writes its reasoning in <think>...</think> before the answer (shown grey, never used as code)
            public bool UsesServer;         // runs in llama.cpp's own llama-server.exe (newer than LLamaSharp), not in LLamaSharp
            public bool HasMtp;             // the file has MTP layers (Qwen4): only then may llama-server use MTP (else it won't start)
            public bool NoSystemPrompt;     // the model was trained without a system prompt (DeepSeek-R1 distills): rules go in the user message
            public string[] ExtraUrls;      // more files to download next to the first one (split models: part 2 of 2 ...)
            public override string ToString() => Name;
        }

        public static readonly ModelInfo[] Models =
        {
            new ModelInfo
            {
                Key = "qwen25-7b",
                Name = "Qwen2.5-Coder 7B  (fast, all on GPU)",
                File = "Qwen2.5-Coder-7B-Instruct-Q4_K_M.gguf",
                Url = "https://huggingface.co/bartowski/Qwen2.5-Coder-7B-Instruct-GGUF/resolve/main/Qwen2.5-Coder-7B-Instruct-Q4_K_M.gguf",
                SizeText = "4.7 GB",
                DefaultGpuLayers = 99,
                ContextSize = 12288,
                MaxAnswerTokens = 900,
            },
            new ModelInfo
            {
                // Mixture-of-experts: 30B total, only ~3B used per word.
                // Split: every layer's attention + the context memory go on the GPU (used for every word),
                // the big "expert" weights stay in system RAM (CPU only reads the few it needs).
                // Experts are ~0.36 GB per layer; on an 8 GB card a few layers' experts also fit on the GPU.
                Key = "qwen3coder-30b",
                Name = "Qwen3-Coder 30B  (smarter, GPU + RAM)",
                File = "Qwen3-Coder-30B-A3B-Instruct-Q4_K_M.gguf",
                Url = "https://huggingface.co/lmstudio-community/Qwen3-Coder-30B-A3B-Instruct-GGUF/resolve/main/Qwen3-Coder-30B-A3B-Instruct-Q4_K_M.gguf",
                SizeText = "18.6 GB",
                DefaultGpuLayers = 99,
                ContextSize = 16384,
                IsMoE = true,
                LayerCount = 48,
                DefaultGpuExperts = 6,
                MaxAnswerTokens = 6000,     // room for a whole plugin (several full files) in one answer
                // At 0.2 with no penalty the 30B got stuck repeating the same #include lines until the limit.
                // Close to Qwen's own settings for Qwen3-Coder (top_k 20, top_p 0.8, repetition_penalty 1.05), a bit cooler for code.
                Temperature = 0.4f,
                RepeatPenalty = 1.08f,
                TopK = 20,
                TopP = 0.8f,
            },
            new ModelInfo
            {
                // Qwen3.6 (April 2026): newer mixture-of-experts, 35B total / ~3B per word, 40 layers
                // (30 "DeltaNet" + 10 attention, so the context memory is tiny). Thinks before it answers:
                // slower, smarter. Same GPU + RAM split as the 30B; the GPU memory limit picks the expert count.
                Key = "qwen36-35b",
                Name = "Qwen3.6 35B  (thinks first, smartest, GPU + RAM)",
                File = "Qwen3.6-35B-A3B-UD-Q4_K_M.gguf",
                Url = "https://huggingface.co/unsloth/Qwen3.6-35B-A3B-GGUF/resolve/main/Qwen3.6-35B-A3B-UD-Q4_K_M.gguf",
                SizeText = "22.1 GB",
                DefaultGpuLayers = 99,
                ContextSize = 32768,        // thinking needs room; this model's context memory is ~20 KB per token
                IsMoE = true,
                LayerCount = 40,
                DefaultGpuExperts = 40,     // "as many as fit": the GPU memory limit lowers it
                MaxAnswerTokens = MaxThinkTokens + AnswerReserve,   // thinking + several full files
                // Qwen's settings for thinking mode, precise coding: temp 0.6, top_p 0.95, top_k 20, no penalties
                Temperature = 0.6f,
                RepeatPenalty = 1.0f,
                TopK = 20,
                TopP = 0.95f,
                Thinks = true,
            },
            new ModelInfo
            {
                // The same Qwen3.6 file, run in llama.cpp's own llama-server.exe instead of LLamaSharp: that gives it the
                // Agent (tool calling), and dual mode. Uses the file the in-app Qwen3.6 entry already has (no second download).
                Key = "qwen36-35b-server",
                Name = "Qwen3.6 35B  (agent, runs in llama-server)",
                File = "Qwen3.6-35B-A3B-UD-Q4_K_M.gguf",
                Url = "https://huggingface.co/unsloth/Qwen3.6-35B-A3B-GGUF/resolve/main/Qwen3.6-35B-A3B-UD-Q4_K_M.gguf",
                SizeText = "22.1 GB",
                DefaultGpuLayers = 99,
                ContextSize = 32768,
                IsMoE = true,
                LayerCount = 40,
                DefaultGpuExperts = 40,
                MaxAnswerTokens = MaxThinkTokens + AnswerReserve,
                Temperature = 0.6f,
                RepeatPenalty = 1.0f,
                TopK = 20,
                TopP = 0.95f,
                Thinks = true,
                UsesServer = true,
            },
            new ModelInfo
            {
                // Qwen4 (Dec 2026): 35B MoE / ~3.8B per word, 40 layers, plus a ~20B "n-gram table" that stays on disk
                // and is read when needed. LLamaSharp 0.30 can't load it (model type "qwen4" is newer), so it runs in
                // llama.cpp's own llama-server.exe in the background (AI > llama-server (Qwen4)...).
                // Two files: part 1 = the model, part 2 = the n-gram table; pick part 1, the server finds part 2.
                Key = "qwen4-35b",
                Name = "Qwen4 35B  (newest, thinks first, runs in llama-server)",
                File = "Qwen4-35B-A3B-UD-Q4_K_XL-00001-of-00002.gguf",
                Url = "https://huggingface.co/unsloth/Qwen4-35B-A3B-GGUF/resolve/main/UD-Q4_K_XL/Qwen4-35B-A3B-UD-Q4_K_XL-00001-of-00002.gguf",
                ExtraUrls = new[] { "https://huggingface.co/unsloth/Qwen4-35B-A3B-GGUF/resolve/main/UD-Q4_K_XL/Qwen4-35B-A3B-UD-Q4_K_XL-00002-of-00002.gguf" },
                SizeText = "36.2 GB",
                DefaultGpuLayers = 99,
                ContextSize = 32768,
                IsMoE = true,
                LayerCount = 40,
                DefaultGpuExperts = 40,     // "as many as fit": the GPU memory limit lowers it (8 GB card: about 4)
                MaxAnswerTokens = MaxThinkTokens + AnswerReserve,
                // Qwen's thinking-mode settings (also for coding): temp 1.0, top_p 0.95, top_k 20, min_p 0, no penalties
                Temperature = 1.0f,
                RepeatPenalty = 1.0f,
                TopK = 20,
                TopP = 0.95f,
                Thinks = true,
                UsesServer = true,
                HasMtp = true,
            },
        };

        /// <summary>Most tokens a thinking model may spend thinking. Fewer when the question is big: the answer always keeps
        /// AnswerReserve tokens (a whole editor plugin is about 4000), and the context is shared by question + thinking + answer.</summary>
        public const int MaxThinkTokens = 18000;
        public const int AnswerReserve = 6000;

        public const string SystemPrompt =
            "You are a friendly programming tutor built into a beginner's code editor. " +
            "The user learns C++ (often for CRYENGINE 5.7) or C#. Use the language they asked for. " +
            "If they ask for C#, C# app, WinForms, or .cs, answer in C# only — never C++. " +
            "Answer in plain, simple English and keep it short. " +
            "Put C++ code in ```cpp blocks and C# code in ```csharp blocks. " +
            "Start each code block with a file-name comment on the first line: // Name.cpp, // Name.cs, or // Name.csproj. " +
            "A C# app always includes a .csproj file in its own block. " +
            "When fixing a file I sent as EXISTING, change it only with the EDIT FILE edits explained below, never as a whole file. " +
            "When fixing a snippet that is not an EXISTING file, show the full corrected snippet once, then list what changed.";

        private LLama.LLamaWeights _weights;
        private LLama.Common.ModelParams _params;

        /// <summary>llama.cpp's own server (Qwen4). One for the whole app, so its log stays readable in the llama-server window.</summary>
        public readonly LlamaServer Server = new();
        private bool _usingServer;
        public bool UsingServer => _usingServer;

        /// <summary>Sampling for Agent steps: the loaded model's thinking-mode settings (Qwen4: temp 1.0, top_p 0.95, top_k 20).</summary>
        public LlamaServer.Sampling AgentSampling() => new()
        {
            Temperature = _loadedModel?.Temperature ?? 1.0f,
            TopP = _loadedModel?.TopP ?? 0.95f,
            TopK = _loadedModel?.TopK ?? 20,
            MinP = 0f,
            RepeatPenalty = _loadedModel?.RepeatPenalty ?? 1.0f,
        };

        public bool IsLoaded => _weights != null || (_usingServer && Server.IsReady && Server.IsRunning && Server.StartedSignature == LlamaServer.CurrentSignature);
        public bool OnGpu { get; private set; }
        public int GpuLayers { get; private set; }
        public bool SplitByExperts { get; private set; }
        private int _maxAnswerTokens = 900;
        private ModelInfo _loadedModel;
        private bool _thinks;
        /// <summary>The thinking text of a "thinks first" model goes here (not into the answer). Called from a background thread.</summary>
        public Action<string> ThinkingSink;
        /// <summary>True while the current answer is still in its thinking part.</summary>
        public bool IsThinking { get; private set; }
        /// <summary>True if the last answer stopped because it hit the length limit (not because it was finished).</summary>
        public bool LastAnswerHitLimit { get; private set; }
        public int GpuExperts { get; private set; }
        public string ModelPath { get; private set; }

        // ---------------------------------------------------------
        //  settings: remembers which .gguf file to use
        // ---------------------------------------------------------
        private static string SettingsDir =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "CppSnippetPad");
        private static string SettingsFile => Path.Combine(SettingsDir, "ai-model.txt");

        public static string DefaultModelFolder =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "CppSnippetPad", "models");

        // The 7B keeps the old ai-model.txt so an existing setup still finds its file.
        private static string SettingFile(string name) => Path.Combine(SettingsDir, name);
        private static string PathFileFor(ModelInfo m) => m == Models[0] ? SettingsFile : SettingFile("ai-model-" + m.Key + ".txt");

        private static string ReadSetting(string file)
        {
            try { return File.Exists(file) ? File.ReadAllText(file).Trim() : null; }
            catch { return null; }
        }

        private static void WriteSetting(string file, string value)
        {
            try { Directory.CreateDirectory(SettingsDir); File.WriteAllText(file, value ?? ""); }
            catch { /* not important */ }
        }

        /// <summary>Which model is picked in the dropdown.</summary>
        public static ModelInfo SelectedModel
        {
            get
            {
                string key = ReadSetting(SettingFile("ai-choice.txt"));
                return Models.FirstOrDefault(m => m.Key == key) ?? Models[0];
            }
            set => WriteSetting(SettingFile("ai-choice.txt"), value?.Key);
        }

        /// <summary>The .gguf file for a model (null if not set yet).</summary>
        public static string GetModelPath(ModelInfo m)
        {
            string p = ReadSetting(PathFileFor(m));
            if (!string.IsNullOrEmpty(p)) return p;
            // two entries can use the same file (Qwen3.6 in the app / in llama-server): take the one already picked
            foreach (var o in Models)
            {
                if (o == m || !string.Equals(o.File, m.File, StringComparison.OrdinalIgnoreCase)) continue;
                string q = ReadSetting(PathFileFor(o));
                if (!string.IsNullOrEmpty(q) && File.Exists(q)) return q;
            }
            return p;
        }
        public static void SetModelPath(ModelInfo m, string path) => WriteSetting(PathFileFor(m), path);

        /// <summary>The .gguf file of the currently picked model.</summary>
        public static string SavedModelPath
        {
            get => GetModelPath(SelectedModel);
            set => SetModelPath(SelectedModel, value);
        }

        /// <summary>GPU layers for a model (your own number if you changed it, else the model's default).</summary>
        public static int GetGpuLayers(ModelInfo m)
        {
            string v = ReadSetting(SettingFile("ai-gpulayers-" + m.Key + ".txt"));
            return int.TryParse(v, out int n) ? Math.Clamp(n, 0, 99) : m.DefaultGpuLayers;
        }
        public static void SetGpuLayers(ModelInfo m, int n) => WriteSetting(SettingFile("ai-gpulayers-" + m.Key + ".txt"), n.ToString());

        /// <summary>MoE models: how many layers keep their experts on the GPU (the rest of the experts stay in RAM).</summary>
        public static int GetGpuExperts(ModelInfo m)
        {
            string v = ReadSetting(SettingFile("ai-gpuexperts-" + m.Key + ".txt"));
            return int.TryParse(v, out int n) ? Math.Clamp(n, 0, m.LayerCount) : m.DefaultGpuExperts;
        }
        public static void SetGpuExperts(ModelInfo m, int n) => WriteSetting(SettingFile("ai-gpuexperts-" + m.Key + ".txt"), n.ToString());

        /// <summary>
        /// GPU memory limit in GB (default 7.5 for an 8 GB card). MoE models never put more experts on the card
        /// than fit under it, so nothing spills into slow "shared GPU memory".
        /// </summary>
        public static double GpuLimitGb
        {
            get
            {
                string v = ReadSetting(SettingFile("ai-gpulimit.txt"));
                return double.TryParse(v, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out double g)
                    ? Math.Clamp(g, 1, 128) : 7.5;
            }
            set => WriteSetting(SettingFile("ai-gpulimit.txt"), value.ToString(System.Globalization.CultureInfo.InvariantCulture));
        }

        /// <summary>The number shown in the AI tab box: GPU layers, or for MoE models, expert layers on the GPU.</summary>
        public static int GetGpuNumber(ModelInfo m) => m.IsMoE ? GetGpuExperts(m) : GetGpuLayers(m);
        public static void SetGpuNumber(ModelInfo m, int n) { if (m.IsMoE) SetGpuExperts(m, n); else SetGpuLayers(m, n); }

        /// <summary>
        /// CPU threads for the part of the model in RAM. Default 4: RAM speed is the limit there, so
        /// 4 cores are about as fast as 6 and Windows keeps 2 free. Never more than the physical cores.
        /// </summary>
        public static int MaxCpuThreads => Math.Max(1, Environment.ProcessorCount / 2);
        public static int CpuThreads
        {
            get
            {
                string v = ReadSetting(SettingFile("ai-threads.txt"));
                int n = int.TryParse(v, out int t) ? t : 4;
                return Math.Clamp(n, 1, MaxCpuThreads);
            }
            set => WriteSetting(SettingFile("ai-threads.txt"), value.ToString());
        }

        // ---------------------------------------------------------
        //  load / unload
        // ---------------------------------------------------------
        /// <summary>
        /// Loads the model. With the GPU on:
        ///  - normal model: "gpuNumber" layers go on the GPU (99 = all), the rest in system RAM.
        ///  - MoE model: all layers on the GPU except the experts; "gpuNumber" layers keep their experts
        ///    on the GPU too, every other layer's experts stay in system RAM.
        /// Falls back to CPU only if the GPU fails. Returns a status note.
        /// </summary>
        public async Task<string> LoadAsync(string path, bool useGpu, int gpuNumber, uint contextSize, ModelInfo model,
                                            IProgress<string> status = null, CancellationToken ct = default)
        {
            Unload();
            string note = "";
            _maxAnswerTokens = model != null && model.MaxAnswerTokens > 0 ? model.MaxAnswerTokens : 900;
            _loadedModel = model;
            if (model != null && model.UsesServer)
                return await LoadServerAsync(path, useGpu, gpuNumber, contextSize, model, status, ct);

            // what's really in the file: layer count, expert sizes, Qwen3.5/3.6 family (thinks first)
            var info = await Task.Run(() => GgufInfo.TryRead(path));
            bool moe = model != null && model.IsMoE && (info == null || info.IsMoE);
            int layerCount = info != null && info.BlockCount > 0 ? info.BlockCount : model?.LayerCount ?? 48;
            _thinks = (model?.Thinks ?? false) || (info?.IsQwen35Family ?? false);

            if (moe && info != null && useGpu)
            {
                // never more experts on the card than fit under the GPU memory limit
                long limit = (long)(GpuLimitGb * 1024 * 1024 * 1024);
                int fit = info.ExpertLayersThatFit(limit, contextSize);
                int want = Math.Clamp(gpuNumber, 0, layerCount);
                if (want > fit)
                {
                    note += $"Experts on GPU: using {fit} instead of {want}, so the card stays under its {GpuLimitGb:0.#} GB limit " +
                            $"(about {info.GpuBytesWith(fit, contextSize) / 1073741824.0:0.0} GB).\n";
                    gpuNumber = fit;
                }
                else gpuNumber = want;
            }
            LastLoadInfo = info;

            if (useGpu && (moe || gpuNumber > 0))
            {
                try
                {
                    await LoadInternal(path, moe ? 99 : gpuNumber, contextSize, moe ? layerCount : 0, gpuNumber);
                    OnGpu = true;
                    GpuLayers = moe ? 99 : gpuNumber;
                    SplitByExperts = moe;
                    GpuExperts = moe ? gpuNumber : 0;
                    ModelPath = path;
                    return note;
                }
                catch (Exception ex)
                {
                    Unload();
                    note += "GPU didn't work (" + ex.Message + "), using CPU instead." +
                           (moe ? " If it said out of memory, lower \"Experts on GPU\" by 2 and ask again." : "");
                }
            }

            await LoadInternal(path, 0, contextSize, 0, 0);
            OnGpu = false;
            GpuLayers = 0;
            ModelPath = path;
            return note;
        }

        // ---------------------------------------------------------
        //  Load the Vulkan engine DLLs ourselves.
        //  This app is .NET 10, so it gets LLamaSharp's .NET 10 build. That build sets its own DLL resolver, and .NET allows
        //  only ONE per assembly: never call NativeLibrary.SetDllImportResolver for LLamaSharp here, or its NativeApi fails with
        //  "A resolver is already set for the assembly". We load the files (so we can report which one fails and why)
        //  and tell LLamaSharp which llama.dll to use with NativeLibraryConfig.
        // ---------------------------------------------------------
        private static bool _nativeConfigured;
        private static readonly Dictionary<string, IntPtr> _nativeHandles = new(StringComparer.OrdinalIgnoreCase);
        public static string NativeSetupNote { get; private set; } = "";
        public static string CpuEngineUsed { get; private set; } = "";

        private static void ConfigureNative()
        {
            if (_nativeConfigured) return;
            _nativeConfigured = true;

            string dir = Path.Combine(AppContext.BaseDirectory, "runtimes", "win-x64", "native", "vulkan");
            if (!File.Exists(Path.Combine(dir, "llama.dll")))
            {
                NativeSetupNote = "Vulkan llama.dll not found in " + dir;
                return;
            }

            // The Vulkan folder has no ggml-cpu.dll — that comes from the CPU package
            // (runtimes\win-x64\native\avx2 etc.). Pick the best one for this processor.
            string native = Path.Combine(AppContext.BaseDirectory, "runtimes", "win-x64", "native");
            string cpuDll = null;
            var cpuFolders = new List<string>();
            if (System.Runtime.Intrinsics.X86.Avx512F.IsSupported) cpuFolders.Add("avx512");
            if (System.Runtime.Intrinsics.X86.Avx2.IsSupported) cpuFolders.Add("avx2");
            if (System.Runtime.Intrinsics.X86.Avx.IsSupported) cpuFolders.Add("avx");
            cpuFolders.Add("noavx");
            foreach (var cf in cpuFolders)
            {
                string f = Path.Combine(native, cf, "ggml-cpu.dll");
                if (File.Exists(f)) { cpuDll = f; break; }
            }

            // Load in dependency order: base -> cpu -> vulkan -> ggml -> llama -> mtmd.
            // Loading by full path in this order makes every later DLL reuse the ones already loaded.
            var order = new List<string> { Path.Combine(dir, "ggml-base.dll") };
            if (cpuDll != null) order.Add(cpuDll);
            order.Add(Path.Combine(dir, "ggml-vulkan.dll"));
            order.Add(Path.Combine(dir, "ggml.dll"));
            order.Add(Path.Combine(dir, "llama.dll"));
            order.Add(Path.Combine(dir, "mtmd.dll"));

            var errors = new Dictionary<string, string>();
            if (cpuDll == null)
                errors["ggml-cpu.dll"] = "not found in any runtimes\\win-x64\\native\\(avx512|avx2|avx|noavx) folder";

            foreach (var f in order)
            {
                if (!File.Exists(f)) { errors[f] = "file missing"; continue; }
                try
                {
                    _nativeHandles[Path.GetFileNameWithoutExtension(f)] = System.Runtime.InteropServices.NativeLibrary.Load(f);
                }
                catch (Exception ex)
                {
                    errors[f] = ex.Message;
                }
            }
            CpuEngineUsed = cpuDll != null ? Path.GetFileName(Path.GetDirectoryName(cpuDll)) : "none";

            if (errors.Count > 0)
                NativeSetupNote = "Some engine files would not load (Windows' reason):\n" +
                    string.Join("\n", errors.Select(kv => "  " + Path.GetFileName(kv.Key) + ": " + kv.Value));

            var config = LLama.Native.NativeLibraryConfig.All;
            if (_nativeHandles.ContainsKey("llama"))
            {
                // The files are loaded already: LLamaSharp gets the same ones by full path.
                config.WithLibrary(Path.Combine(dir, "llama.dll"), Path.Combine(dir, "mtmd.dll"));
                return;
            }

            // The Vulkan engine didn't load (a PC without a Vulkan driver): let go of the half-loaded files, so they don't mix
            // with the CPU engine's own copies, and let LLamaSharp pick the CPU engine.
            foreach (var f in Enumerable.Reverse(order))
                if (_nativeHandles.Remove(Path.GetFileNameWithoutExtension(f), out var handle))
                    System.Runtime.InteropServices.NativeLibrary.Free(handle);
            config.WithCuda(false).WithVulkan(false);
        }

        /// <summary>
        /// Qwen4 etc.: start llama-server with the same settings the AI tab boxes give LLamaSharp models
        /// (Use GPU, Experts on GPU (lowered to fit the GPU limit), CPU threads).
        /// </summary>
        private async Task<string> LoadServerAsync(string path, bool useGpu, int gpuNumber, uint contextSize, ModelInfo model,
                                                   IProgress<string> status, CancellationToken ct)
        {
            string note = "";
            contextSize = LlamaServer.ContextTokens;   // the server's Context setting (32K / 64K / 128K), not the model entry's
            var info = await Task.Run(() => GgufInfo.TryRead(path));
            int layerCount = info != null && info.BlockCount > 0 ? info.BlockCount : model.LayerCount;
            int gpuExperts = Math.Clamp(gpuNumber, 0, layerCount);
            bool autoFit = useGpu && LlamaServer.AutoFit;

            // picture input: the vision file goes on the card too (~0.9 GB)
            string vision = LlamaServer.PictureInput ? LlamaServer.FindMmproj(path) : null;
            long visionBytes = 0;
            if (vision != null) { try { visionBytes = new FileInfo(vision).Length; } catch { } }
            if (LlamaServer.PictureInput && vision == null)
                note += "Picture input is on, but no vision file (mmproj*.gguf) was found next to the model, so it started without it. " +
                        "Use \"Download vision file\" or \"Pick file...\" in AI > llama-server (Qwen4)...\n";

            if (autoFit) { /* llama.cpp measures and fills the card itself */ }
            else if (useGpu && info != null && info.IsMoE)
            {
                long limit = (long)(GpuLimitGb * 1024 * 1024 * 1024) - visionBytes;
                // 8-bit context memory on the server: half of what GgufInfo counts (it assumes 16-bit)
                int fit = info.ExpertLayersThatFit(limit, contextSize / 2);
                if (gpuExperts > fit)
                {
                    note += $"Experts on GPU: using {fit} instead of {gpuExperts}, so the card stays under its {GpuLimitGb:0.#} GB limit " +
                            $"(about {info.GpuBytesWith(fit, contextSize / 2) / 1073741824.0:0.0} GB).\n";
                    gpuExperts = fit;
                }
            }
            else if (useGpu && gpuExperts > 4)
            {
                // couldn't read the file's sizes: stay safe on an 8 GB card (about 0.54 GB per expert layer)
                note += $"Experts on GPU: using 4 instead of {gpuExperts} (couldn't read the model file's sizes to check what fits).\n";
                gpuExperts = 4;
            }
            LastLoadInfo = info;
            _thinks = LlamaServer.ReasoningEffort != "off";

            await Server.StartAsync(new LlamaServer.StartOptions
            {
                ModelPath = path,
                ContextSize = contextSize,
                UseGpu = useGpu,
                CpuMoeLayers = useGpu ? layerCount - gpuExperts : 0,
                Threads = CpuThreads,
                AutoFit = autoFit,
                FitMarginMb = LlamaServer.FitMarginMb,
                MmprojPath = vision,
                AllowMtp = model?.HasMtp ?? false,
                NoSystemPrompt = model?.NoSystemPrompt ?? false,
            }, status, ct);
            if (vision != null) note += "Picture input on: " + Path.GetFileName(vision) + " loaded.\n";

            if (autoFit)
            {
                string placed = Server.PlacementSummary();
                if (Server.FitFailed())
                    note += "Warning: llama.cpp could not fill the card automatically (see the lines below). If it is slow or the driver crashes, " +
                            "turn off \"Fill the graphics card automatically\" in AI > llama-server (Qwen4)... and use Experts on GPU.\n";
                if (placed.Length > 0) note += "What llama.cpp put where:\n" + placed + "\n";
            }
            if (Server.RunningBuild > 0 && Server.RunningBuild < LlamaServer.MinBuildQwen4)
                note += "Note: llama-server build " + Server.RunningBuild + " is older than " + LlamaServer.MinBuildQwen4 +
                        " (the first with Qwen4). Use \"Download newest llama.cpp\" in AI > llama-server (Qwen4)... if it misbehaves.\n";
            _usingServer = true;
            OnGpu = useGpu;
            GpuLayers = useGpu ? 99 : 0;
            SplitByExperts = useGpu;
            GpuExperts = !useGpu ? 0 : autoFit ? -1 : gpuExperts;   // -1 = automatic
            ModelPath = path;
            return note;
        }

        /// <summary>Header info of the last loaded file (null if it couldn't be read).</summary>
        public GgufInfo LastLoadInfo { get; private set; }

        /// <param name="moeLayerCount">MoE models: number of layers (0 = not split by experts)</param>
        private async Task LoadInternal(string path, int gpuLayers, uint contextSize, int moeLayerCount, int gpuExperts)
        {
            ConfigureNative();
            _params = new LLama.Common.ModelParams(path)
            {
                ContextSize = contextSize,
                GpuLayerCount = gpuLayers,
            };
            // MoE split: send the expert weights of layers gpuExperts..last to system RAM ("CPU" buffer).
            // Expert tensors are named like "blk.12.ffn_up_exps.weight".
            if (moeLayerCount > 0 && gpuLayers > 0)
            {
                string pattern = ExpertsToCpuPattern(gpuExperts, moeLayerCount);
                if (pattern != null)
                    _params.TensorBufferOverrides.Add(new LLama.Abstractions.TensorBufferOverride(pattern, "CPU"));
            }
            // CPU threads for the part that runs from RAM (set in the AI tab, default 4).
            // Set by name because the property type (int? / uint?) has changed between LLamaSharp versions.
            SetNumber(_params, "Threads", CpuThreads);
            SetNumber(_params, "BatchThreads", CpuThreads);
            _weights = await Task.Run(() => LLama.LLamaWeights.LoadFromFile(_params));
        }

        /// <summary>Regex matching the expert tensors of layers [firstCpuLayer .. layerCount-1]. Null = none (all experts on GPU).</summary>
        private static string ExpertsToCpuPattern(int firstCpuLayer, int layerCount)
        {
            if (firstCpuLayer >= layerCount) return null;
            if (firstCpuLayer <= 0) return @"\.ffn_.*_exps\.";
            var nums = new List<string>();
            for (int i = firstCpuLayer; i < layerCount; i++) nums.Add(i.ToString());
            return @"^blk\.(" + string.Join("|", nums) + @")\.ffn_.*_exps\.";
        }

        private static void SetNumber(object target, string property, int value)
        {
            try
            {
                var p = target.GetType().GetProperty(property);
                if (p == null || !p.CanWrite) return;
                var t = Nullable.GetUnderlyingType(p.PropertyType) ?? p.PropertyType;
                p.SetValue(target, Convert.ChangeType(value, t));
            }
            catch { /* LLamaSharp picks its own default then */ }
        }

        /// <summary>The whole error chain (the useful reason is usually in an inner exception).</summary>
        public static string FullError(Exception ex)
        {
            var sb = new System.Text.StringBuilder();
            int depth = 0;
            for (var e = ex; e != null && depth < 6; e = e.InnerException, depth++)
                sb.AppendLine(new string(' ', depth * 2) + e.GetType().Name + ": " + e.Message);
            return sb.ToString();
        }

        /// <summary>Lists the native engine files next to the .exe, so we can see what NuGet actually copied.</summary>
        public static string NativeFilesReport()
        {
            var sb = new System.Text.StringBuilder();
            string baseDir = AppContext.BaseDirectory;
            sb.AppendLine("App folder: " + baseDir);
            sb.AppendLine("64-bit process: " + Environment.Is64BitProcess);

            foreach (var asm in new[] { "LLamaSharp.dll" })
            {
                string f = Path.Combine(baseDir, asm);
                if (File.Exists(f))
                    sb.AppendLine(asm + " version: " + System.Diagnostics.FileVersionInfo.GetVersionInfo(f).FileVersion);
                else
                    sb.AppendLine(asm + ": NOT FOUND");
            }

            string runtimes = Path.Combine(baseDir, "runtimes");
            if (!Directory.Exists(runtimes))
            {
                sb.AppendLine("runtimes folder: NOT FOUND (no engine files were copied)");
                return sb.ToString();
            }

            var files = Directory.GetFiles(runtimes, "*.dll", SearchOption.AllDirectories)
                                 .Where(f => f.Contains("win-x64", StringComparison.OrdinalIgnoreCase))
                                 .ToList();
            if (files.Count == 0) sb.AppendLine("No win-x64 engine .dll files found under runtimes");
            foreach (var f in files)
                sb.AppendLine("  " + Path.GetRelativePath(baseDir, f) + "  (" + new FileInfo(f).Length / 1024 + " KB, " +
                              File.GetLastWriteTime(f).ToString("yyyy-MM-dd") + ")");

            string vk = Path.Combine(Environment.SystemDirectory, "vulkan-1.dll");
            sb.AppendLine("Vulkan driver (vulkan-1.dll): " + (File.Exists(vk) ? "found" : "NOT FOUND"));
            return sb.ToString();
        }

        public void Unload()
        {
            _weights?.Dispose();
            _weights = null;
            if (_usingServer || Server.IsRunning) Server.Stop();
            _usingServer = false;
            ModelPath = null;
            OnGpu = false;
            GpuLayers = 0;
            SplitByExperts = false;
            GpuExperts = 0;
        }

        public void Dispose() => Unload();

        // ---------------------------------------------------------
        //  ask
        // ---------------------------------------------------------
        /// <summary>Streams the answer a few characters at a time. Call from a background thread.
        /// "checklist" goes right after the question — the spot a small model pays most attention to.</summary>
        /// <param name="pictures">pictures as "data:image/png;base64,..." (PictureFiles.ToDataUrl). Only sent when llama-server
        /// runs with Picture input (Server.HasVision); otherwise ignored.</param>
        /// <param name="quickThinking">explain-only questions: think on "low" for this question (llama-server, when the setting is higher)</param>
        public async IAsyncEnumerable<string> AskAsync(string question, string extraRules = null, string checklist = null, [EnumeratorCancellation] CancellationToken ct = default,
                                                      IReadOnlyList<string> pictures = null, bool quickThinking = false)
        {
            if (_weights == null && !_usingServer) throw new InvalidOperationException("No model loaded.");
            if (pictures != null && (pictures.Count == 0 || !_usingServer || !Server.HasVision)) pictures = null;

            string systemText = SystemPrompt + (string.IsNullOrWhiteSpace(extraRules) ? "" : "\n\n" + extraRules);
            if (pictures != null)
                systemText += "\n\nPICTURES: the user sent " + pictures.Count + " picture(s) with this question. Look at them carefully. " +
                              "Read any text in them (error messages, code, file and property names) exactly as written. " +
                              "Say only what you can actually see; if a part is too small or unclear, say so instead of guessing.";
            int pictureTokens = pictures == null ? 0 : pictures.Count * PictureFiles.TokensPerPicture;
            string effort = quickThinking && _usingServer && (LlamaServer.ReasoningEffort == "high" || LlamaServer.ReasoningEffort == "xhigh") ? "low" : null;
            string userText = question + (string.IsNullOrWhiteSpace(checklist) ? "" : "\n\n" + checklist);

            // Qwen "ChatML" prompt format (LLamaSharp; llama-server uses the model's own template)
            string prompt =
                "<|im_start|>system\n" + systemText + "<|im_end|>\n" +
                "<|im_start|>user\n" + userText + "<|im_end|>\n" +
                "<|im_start|>assistant\n" +
                (_thinks ? "<think>\n" : "");     // thinking models: start in the thinking part

            async Task<int> CountTokens(string text) => _usingServer
                ? await Server.CountTokensAsync(text, ct) + 40       // + the template's own tokens
                : _weights.Tokenize(text, true, true, System.Text.Encoding.UTF8).Length;

            // Answer length: the model's limit, but never more than what's left of the context after the question.
            int ctx = _usingServer ? (int)Server.ContextSize : (int)(_params.ContextSize ?? 4096);
            int promptTokens = await CountTokens(_usingServer ? systemText + "\n" + userText : prompt) + pictureTokens;
            if (ctx - promptTokens < 300)
                throw new InvalidOperationException($"The question + guide + library" + (pictures != null ? " + pictures" : "") +
                    $" is {promptTokens} tokens, too big for this model's {ctx}-token memory. " +
                    "Send less code (select only the part you mean) or turn off CRYENGINE mode for plain C++ questions.");
            int maxTokens = Math.Max(256, Math.Min(_maxAnswerTokens, ctx - promptTokens - 32));

            var serverState = new LlamaServer.StreamState();
            var inference = _usingServer ? null : new LLama.Common.InferenceParams
            {
                MaxTokens = maxTokens,
                AntiPrompts = new[] { "<|im_end|>", "<|im_start|>" },
                SamplingPipeline = new LLama.Sampling.DefaultSamplingPipeline
                {
                    Temperature = _loadedModel?.Temperature ?? 0.2f,
                    RepeatPenalty = _loadedModel?.RepeatPenalty ?? 1.0f,
                    PenaltyCount = 256,     // look back this many tokens for repeats
                    TopK = _loadedModel?.TopK ?? 40,
                    TopP = _loadedModel?.TopP ?? 0.9f,
                },
            };

            LastAnswerHitLimit = false;
            int produced = 0;
            bool looped = false;
            var lines = new List<string>();
            var lineSb = new System.Text.StringBuilder();
            IsThinking = _thinks;
            var thinkBuf = new System.Text.StringBuilder();   // holds back the last few characters in case "</think>" is split over pieces
            // runaway thinking: the same sentence again and again, or too much of the length limit spent thinking.
            // Then thinking is stopped and the model is asked for the answer (see below).
            var thinkAll = new System.Text.StringBuilder();
            var thinkSentence = new System.Text.StringBuilder();
            var sentenceCounts = new Dictionary<string, int>();   // prose sentences (code taken out), normalized
            var codeSpan = new System.Text.StringBuilder();
            var codeSpanCounts = new Dictionary<string, int>();   // `inline code` pieces of 30+ characters
            bool inTick = false, inFence = false;
            var lineCounts = new Dictionary<string, int>();   // long lines (also code) written 6 times = going round in circles (normal thinking: 4 at most)
            char prevCh = '\0';
            int thinkTokens = 0;
            // thinking may use what's left after the answer's share (up to MaxThinkTokens). maxTokens is already cut to what is
            // left of the context, so after a stop the answer still has at least that share.
            int thinkBudget = Math.Max(2000, Math.Min(MaxThinkTokens, maxTokens - Math.Min(AnswerReserve, maxTokens * 2 / 5)));
            string stopThinking = null;   // why thinking was stopped (null = it wasn't)
            var source = _usingServer
                ? ServerPieces(systemText, userText, maxTokens, false, serverState, pictures, effort, ct)
                : new LLama.StatelessExecutor(_weights, _params).InferAsync(prompt, inference, ct);
            await foreach (var piece in source.WithCancellation(ct))
            {
                produced++;     // one piece per token
                string clean = piece.Replace("<|im_end|>", "").Replace("<|im_start|>", "");
                if (IsThinking)
                {
                    thinkTokens++;
                    string tc = clean.Replace("<think>", "");
                    thinkAll.Append(tc);
                    foreach (char ch in tc)
                    {
                        // 1. the same `inline code` over and over ("I'll change it to `const AABB box(...)`" x12)
                        if (ch == '`')
                        {
                            if (inTick && CountThought(codeSpanCounts, codeSpan.ToString(), 30, 6) && stopThinking == null) stopThinking = "it kept going over the same code";
                            codeSpan.Clear();
                            inTick = !inTick;
                        }
                        else if (ch == '\n') { inTick = false; codeSpan.Clear(); }
                        else if (inTick) codeSpan.Append(ch);

                        // 2. the same sentence over and over (code lines and code blocks don't count)
                        thinkSentence.Append(ch);
                        bool endOfSentence = ch == '\n' || ((ch == ' ' || ch == '\t') && (prevCh == '.' || prevCh == '!' || prevCh == '?'));
                        prevCh = ch;
                        if (!endOfSentence) continue;
                        string sentence = thinkSentence.ToString().Trim();
                        thinkSentence.Clear();
                        if (sentence.StartsWith("```")) { inFence = !inFence; continue; }
                        if (inFence) continue;
                        string prose = System.Text.RegularExpressions.Regex.Replace(sentence, "`[^`]*`", " ");
                        if (System.Text.RegularExpressions.Regex.IsMatch(prose, @"[;{}]|^#|^//")) continue;
                        string key = System.Text.RegularExpressions.Regex.Replace(prose.ToLowerInvariant(), "[^a-z]+", " ").Trim();
                        if (CountThought(sentenceCounts, key, 25, 5) && stopThinking == null) stopThinking = "it kept repeating itself";
                    }
                    if (stopThinking == null && thinkTokens >= thinkBudget)
                        stopThinking = "it used " + thinkTokens + " tokens, its limit for this question" +
                                       (thinkBudget < MaxThinkTokens ? " (" + MaxThinkTokens + " when the question leaves room)" : "");
                    if (stopThinking != null && !tc.Contains("</")) break;   // (not when it is just closing its thinking)
                    thinkBuf.Append(tc);
                    string t = thinkBuf.ToString();
                    int end = t.IndexOf("</think>", StringComparison.Ordinal);
                    if (end >= 0)
                    {
                        if (end > 0) ThinkingSink?.Invoke(t.Substring(0, end));
                        IsThinking = false;
                        thinkBuf.Clear();
                        lines.Clear();
                        lineSb.Clear();
                        lineCounts.Clear();
                        string rest = t.Substring(end + 8).TrimStart('\r', '\n');
                        if (rest.Length > 0) yield return rest;
                        continue;
                    }
                    if (t.Length > 8)
                    {
                        ThinkingSink?.Invoke(t.Substring(0, t.Length - 8));
                        thinkBuf.Remove(0, t.Length - 8);
                    }
                }
                else if (clean.Length > 0) yield return clean;

                // loop guard: stop when the same block of lines repeats 3 times in a row,
                // or the same long line comes 6 times anywhere (a 60-line list written out again and again)
                foreach (char c in clean)
                {
                    if (c != '\n') { lineSb.Append(c); continue; }
                    lines.Add(lineSb.ToString().Trim());
                    lineSb.Clear();
                    if (IsLooping(lines)) { looped = true; break; }
                    if (CountThought(lineCounts, lines[lines.Count - 1], 25, 6))
                    {
                        if (IsThinking) { if (stopThinking == null) stopThinking = "it kept writing the same lines"; }
                        else { looped = true; break; }
                    }
                }
                if (looped) break;
            }
            if (serverState.HitLength) produced = Math.Max(produced, maxTokens);
            if (IsThinking && looped && stopThinking == null)
            {
                stopThinking = "it kept repeating itself";   // the line loop guard fired inside the thinking
                looped = false;
            }
            if (IsThinking && stopThinking != null && !ct.IsCancellationRequested)
            {
                // runaway thinking: keep what it worked out (each repeated sentence once) and ask for the answer
                if (thinkBuf.Length > 0) ThinkingSink?.Invoke(thinkBuf.ToString());
                thinkBuf.Clear();
                ThinkingSink?.Invoke("\n[thinking stopped: " + stopThinking + ". Answering now.]\n");
                IsThinking = false;

                string kept = DropRepeatedSentences(thinkAll.ToString());
                // LLamaSharp: continue the same prompt with the thinking and close it.
                // llama-server: a new question with the thinking as notes, thinking switched off.
                string Prompt2(string k) => _usingServer
                    ? userText + (k.Trim().Length > 0 ? "\n\nMy notes from thinking about this so far:\n" + k.TrimEnd() : "") +
                      "\n\nThat is enough thinking. Now write the answer."
                    : prompt + k.TrimEnd() + "\n\nThat is enough thinking. Now I write the answer.\n</think>\n\n";
                async Task<int> Count2(string p2) => await CountTokens(_usingServer ? systemText + "\n" + p2 : p2) + pictureTokens;
                string prompt2 = Prompt2(kept);
                int tokens2 = await Count2(prompt2);
                while (ctx - tokens2 < 3000 && kept.Length > 2000)
                {
                    kept = kept.Substring(kept.Length / 3);   // drop the oldest third: the end usually has the plan
                    prompt2 = Prompt2(kept);
                    tokens2 = await Count2(prompt2);
                }
                if (ctx - tokens2 < 600)
                {
                    prompt2 = Prompt2("");
                    tokens2 = await Count2(prompt2);
                }
                maxTokens = Math.Max(256, Math.Min(_maxAnswerTokens, ctx - tokens2 - 32));
                var serverState2 = new LlamaServer.StreamState();
                var inference2 = _usingServer ? null : new LLama.Common.InferenceParams
                {
                    MaxTokens = maxTokens,
                    AntiPrompts = new[] { "<|im_end|>", "<|im_start|>" },
                    SamplingPipeline = new LLama.Sampling.DefaultSamplingPipeline
                    {
                        Temperature = _loadedModel?.Temperature ?? 0.2f,
                        RepeatPenalty = _loadedModel?.RepeatPenalty ?? 1.0f,
                        PenaltyCount = 256,
                        TopK = _loadedModel?.TopK ?? 40,
                        TopP = _loadedModel?.TopP ?? 0.9f,
                    },
                };
                var source2 = _usingServer
                    ? ServerPieces(systemText, prompt2, maxTokens, true, serverState2, pictures, null, ct)
                    : new LLama.StatelessExecutor(_weights, _params).InferAsync(prompt2, inference2, ct);
                produced = 0;
                looped = false;
                lines.Clear();
                lineSb.Clear();
                lineCounts.Clear();
                await foreach (var piece in source2.WithCancellation(ct))
                {
                    produced++;
                    string clean = piece.Replace("<|im_end|>", "").Replace("<|im_start|>", "").Replace("<think>", "").Replace("</think>", "");
                    if (clean.Length > 0) yield return clean;
                    foreach (char c in clean)
                    {
                        if (c != '\n') { lineSb.Append(c); continue; }
                        lines.Add(lineSb.ToString().Trim());
                        lineSb.Clear();
                        if (IsLooping(lines) || CountThought(lineCounts, lines[lines.Count - 1], 25, 6)) { looped = true; break; }
                    }
                    if (looped) break;
                }
                if (serverState2.HitLength) produced = Math.Max(produced, maxTokens);
            }
            if (IsThinking)
            {
                // ran out (or stopped) while still thinking: no answer at all
                if (thinkBuf.Length > 0) ThinkingSink?.Invoke(thinkBuf.ToString());
                IsThinking = false;
                if (!ct.IsCancellationRequested)
                {
                    LastAnswerHitLimit = true;
                    yield return "\n\n[The AI " + (looped ? "got stuck repeating itself" : "used up its length limit") + " while still thinking, so there is no answer. " +
                                 "Ask a smaller question or send less code.]\n";
                }
                yield break;
            }
            if (looped)
            {
                LastAnswerHitLimit = true;
                yield return "\n\n[Stopped: the model got stuck repeating the same lines. Ask again — rewording the question a little usually helps.]\n";
            }
            else if (produced >= maxTokens && !ct.IsCancellationRequested)
            {
                LastAnswerHitLimit = true;
                yield return "\n\n[Answer was cut off at the length limit (" + maxTokens + " tokens) — some files may be missing or unfinished.]\n";
            }
        }

        /// <summary>
        /// llama-server answer as the same text pieces LLamaSharp gives: thinking first, then "&lt;/think&gt;", then the answer,
        /// so the thinking/loop guards above work the same for both.
        /// answerPass: the "now answer" pass: thinking switched off, any thinking that still comes goes straight to the grey text.
        /// </summary>
        private async IAsyncEnumerable<string> ServerPieces(string system, string user, int maxTokens, bool answerPass,
                                                            LlamaServer.StreamState state, IReadOnlyList<string> pictures, string effort,
                                                            [EnumeratorCancellation] CancellationToken ct)
        {
            var m = _loadedModel;
            bool effortOff = LlamaServer.ReasoningEffort == "off";
            var s = effortOff || answerPass
                // Qwen's non-thinking settings
                ? new LlamaServer.Sampling { Temperature = 0.7f, TopP = 0.8f, TopK = 20, MinP = 0f, PresencePenalty = 1.5f }
                : new LlamaServer.Sampling { Temperature = m?.Temperature ?? 1.0f, TopP = m?.TopP ?? 0.95f, TopK = m?.TopK ?? 20, MinP = 0f,
                                             RepeatPenalty = m?.RepeatPenalty ?? 1.0f };
            bool thinkOpen = _thinks && !answerPass;    // the caller is in its thinking part until "</think>" comes
            bool firstContent = true;
            await foreach (var (reasoning, content) in Server.ChatStreamAsync(system, user, s, maxTokens, answerPass, state, ct, pictures, effort))
            {
                if (reasoning.Length > 0)
                {
                    if (thinkOpen) yield return reasoning;
                    else ThinkingSink?.Invoke(reasoning);
                }
                if (content.Length > 0)
                {
                    if (thinkOpen)
                    {
                        thinkOpen = false;
                        // the server didn't split the thinking off: its own <think>...</think> text goes through as is
                        if (firstContent && content.TrimStart().StartsWith("<think>", StringComparison.Ordinal)) { yield return content; firstContent = false; continue; }
                        yield return "</think>" + content;
                    }
                    else yield return content;
                    firstContent = false;
                }
            }
        }

        /// <summary>Counts one more of this thought; true when it has now come up "limit" times (short ones don't count).</summary>
        private static bool CountThought(Dictionary<string, int> counts, string key, int minLength, int limit)
        {
            if (key == null || key.Length < minLength) return false;
            counts[key] = counts.TryGetValue(key, out int n) ? n + 1 : 1;
            return counts[key] >= limit;
        }

        /// <summary>The thinking with every sentence of 40+ characters kept only the first time (so a loop isn't fed back in).</summary>
        private static string DropRepeatedSentences(string text)
        {
            var seen = new HashSet<string>();
            var outSb = new System.Text.StringBuilder();
            var cur = new System.Text.StringBuilder();
            void Flush()
            {
                string s = cur.ToString();
                cur.Clear();
                string key = s.Trim();
                if (key.Length >= 40 && !seen.Add(key)) return;   // seen before: leave out
                outSb.Append(s);
            }
            foreach (char ch in text)
            {
                cur.Append(ch);
                if (ch == '\n' || ch == '.' || ch == '!' || ch == '?') Flush();
            }
            Flush();
            // the left-out sentences leave runs of blank lines behind
            return System.Text.RegularExpressions.Regex.Replace(outSb.ToString(), @"\n{3,}", "\n\n");
        }

        /// <summary>
        /// True when the last lines are one block of 1–8 lines repeated 3 times in a row
        /// (blank lines and lone braces don't count as a loop on their own).
        /// </summary>
        private static bool IsLooping(List<string> lines)
        {
            for (int size = 1; size <= 8; size++)
            {
                int need = size * 3;
                if (lines.Count < need) break;
                int start = lines.Count - need;
                bool same = true;
                for (int i = 0; i < size && same; i++)
                    for (int r = 1; r < 3 && same; r++)
                        same = lines[start + i] == lines[start + r * size + i];
                if (!same) continue;
                // ignore "loops" made only of tiny lines like "", "}", "{"
                int real = 0;
                for (int i = 0; i < size; i++) if (lines[start + i].Length > 3) real++;
                if (real > 0) return true;
            }
            return false;
        }

        // ---------------------------------------------------------
        //  one-time model download (with progress)
        // ---------------------------------------------------------
        /// <summary>progress gets (bytesDone, bytesTotal or -1).</summary>
        public static async Task DownloadAsync(string url, string targetFile, IProgress<(long done, long total)> progress, CancellationToken ct)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(targetFile));
            string part = targetFile + ".part";

            using var http = new HttpClient { Timeout = Timeout.InfiniteTimeSpan };
            http.DefaultRequestHeaders.UserAgent.ParseAdd("CppSnippetPad/1.0");

            using var resp = await http.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, ct);
            resp.EnsureSuccessStatusCode();
            long total = resp.Content.Headers.ContentLength ?? -1;

            await using (var src = await resp.Content.ReadAsStreamAsync(ct))
            await using (var dst = new FileStream(part, FileMode.Create, FileAccess.Write, FileShare.None, 1 << 20, true))
            {
                var buf = new byte[1 << 20];
                long done = 0;
                var lastReport = DateTime.MinValue;
                int n;
                while ((n = await src.ReadAsync(buf, ct)) > 0)
                {
                    await dst.WriteAsync(buf.AsMemory(0, n), ct);
                    done += n;
                    if ((DateTime.Now - lastReport).TotalMilliseconds > 250)
                    {
                        progress?.Report((done, total));
                        lastReport = DateTime.Now;
                    }
                }
                progress?.Report((done, total));
            }

            if (File.Exists(targetFile)) File.Delete(targetFile);
            File.Move(part, targetFile);
        }
    }
}
