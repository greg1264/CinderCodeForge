// CinderCode Forge - Copyright (C) 2026 Gform
// SPDX-License-Identifier: GPL-3.0-or-later. Additional terms (keep the credit, mark changes): see NOTICE.md

using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;

namespace CppSnippetPad
{
    /// <summary>
    /// A word index of one agent folder (engine Code, game Code, assets...), so search_code reads only the files
    /// that can have the words, and find_files doesn't walk the disk.
    ///  - every file name (any type) -> find_files
    ///  - every word (letters, digits, _ ; 3+ long, case ignored) of the text files -> the files that have it
    /// A search for "REGISTER_VIEWPANE_FACTORY(CMaterialPane" splits into the words registerviewpane_factory + cmaterialpane;
    /// only files that have a word CONTAINING each of them are read, so nothing that a full search would find is missed.
    /// Saved in %AppData%\CppSnippetPad\fileindex. A refresh only re-reads files whose size or date changed.
    /// Read only: it never changes anything in the folders.
    /// </summary>
    internal sealed class FileIndex
    {
        public const int MinWord = 3;           // shorter words aren't indexed (and can't narrow a search)
        public const long MaxTextBytes = 2_000_000;   // same limit search_code reads
        private const int FileVersion = 2;   // 2: word lists stored as gap bytes
        private const int MaxFiles = 3_000_000;   // whole engine folders, SDKs and all

        public string Root { get; private set; } = "";
        /// <summary>every file under the folder (any type), full paths, sorted</summary>
        public string[] AllFiles { get; private set; } = Array.Empty<string>();
        /// <summary>the text files that are word-indexed, full paths, sorted</summary>
        public string[] TextFiles { get; private set; } = Array.Empty<string>();
        public DateTime BuiltUtc { get; private set; }
        /// <summary>how many text files the last build/refresh had to read (0 = nothing changed)</summary>
        public int LastReadCount { get; private set; }
        public int WordCount => _words.Length;
        /// <summary>Text files that are too long for the word index (they have no words in it).</summary>
        public IEnumerable<string> TooBigToIndex() => TextFiles.Where((_, i) => i < _sizes.Length && _sizes[i] > MaxTextBytes);

        /// <summary>Windows paths ignore case; elsewhere (the Linux test harness) two folders can differ only by case.</summary>
        private static readonly StringComparer PathCmp = OperatingSystem.IsWindows() ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal;

        private long[] _sizes = Array.Empty<long>(), _times = Array.Empty<long>();
        private string[] _words = Array.Empty<string>();
        private byte[][] _postings = Array.Empty<byte[]>();    // word -> its text-file numbers, sorted, as gaps (7-bit numbers): ~1-2 bytes each

        private static byte[] Encode(List<int> sorted)
        {
            var buf = new byte[sorted.Count * 5];
            int n = 0, prev = 0;
            foreach (int f in sorted)
            {
                uint v = (uint)(f - prev); prev = f;
                while (v >= 0x80) { buf[n++] = (byte)(v | 0x80); v >>= 7; }
                buf[n++] = (byte)v;
            }
            Array.Resize(ref buf, n);
            return buf;
        }

        /// <summary>The text-file numbers of one word.</summary>
        private IEnumerable<int> FilesOf(int w)
        {
            var b = _postings[w];
            int i = 0, f = 0;
            while (i < b.Length)
            {
                uint v = 0; int shift = 0;
                while (true) { byte x = b[i++]; v |= (uint)(x & 0x7F) << shift; if (x < 0x80) break; shift += 7; }
                f += (int)v;
                yield return f;
            }
        }

        // =========================================================
        //  searching
        // =========================================================

        /// <summary>
        /// A word of a search and how it sits in the query: "class ApiIndex" -> "class" must END a word in the file
        /// (something comes after it in the query), "apiindex" must START one. A word with something on both sides
        /// must be a whole word; a query that is one word alone can be inside any word.
        /// </summary>
        public sealed class Term
        {
            public string Word;
            public bool Left, Right;    // the query has a non-word character before / after it
        }

        /// <summary>The words of a query that can narrow a search (3+ long, lower case, no repeats).</summary>
        public static List<Term> QueryTerms(string query)
        {
            query ??= "";
            var list = new List<Term>();
            int i = 0, n = query.Length;
            while (i < n)
            {
                while (i < n && !IsWordChar(query[i])) i++;
                int start = i;
                while (i < n && IsWordChar(query[i])) i++;
                if (i - start < MinWord) continue;
                var t = new Term { Word = query.Substring(start, i - start).ToLowerInvariant(), Left = start > 0, Right = i < n };
                if (!list.Any(x => x.Word == t.Word && x.Left == t.Left && x.Right == t.Right)) list.Add(t);
            }
            return list;
        }

        /// <summary>The first word (sorted list) that is >= key.</summary>
        private int LowerBound(string key)
        {
            int lo = 0, hi = _words.Length;
            while (lo < hi)
            {
                int mid = (lo + hi) >> 1;
                if (string.CompareOrdinal(_words[mid], key) < 0) lo = mid + 1; else hi = mid;
            }
            return lo;
        }

        /// <summary>The words that can hold this term (see Term).</summary>
        private IEnumerable<int> WordsFor(Term t)
        {
            if (t.Left)
            {
                // starts with (or is) the term: one run in the sorted list
                for (int w = LowerBound(t.Word); w < _words.Length && _words[w].StartsWith(t.Word, StringComparison.Ordinal); w++)
                    if (!t.Right || _words[w].Length == t.Word.Length) yield return w;
                yield break;
            }
            for (int w = 0; w < _words.Length; w++)
                if (t.Right ? _words[w].EndsWith(t.Word, StringComparison.Ordinal) : _words[w].Contains(t.Word, StringComparison.Ordinal))
                    yield return w;
        }

        /// <summary>
        /// The text files that may hold the (plain, case-ignored) query, in file order.
        /// Null when the query has no word of 3+ letters: then every file has to be read.
        /// </summary>
        public List<string> Candidates(string query) => Candidates(QueryTerms(query));

        /// <summary>
        /// The words a regular expression MUST match, as index terms (so a regex search reads only the files that have them).
        /// Conservative: words inside ( ) groups, words made optional by ? * {0, and the whole pattern when it has a | outside
        /// a group are left out. A word is only marked as starting / ending at a word edge when a literal non-word character
        /// stands next to it in the pattern. Null when nothing can narrow the search (then every file is read, as before).
        /// </summary>
        public static List<Term> RegexTerms(string pattern)
        {
            if (string.IsNullOrEmpty(pattern)) return null;
            var terms = new List<Term>();
            var run = new StringBuilder();
            bool runLeft = false;          // a literal non-word character stands before the run
            int depth = 0, i = 0, n = pattern.Length;

            void End(bool right)
            {
                if (run.Length >= MinWord)
                {
                    var t = new Term { Word = run.ToString().ToLowerInvariant(), Left = runLeft, Right = right };
                    if (!terms.Any(x => x.Word == t.Word && x.Left == t.Left && x.Right == t.Right)) terms.Add(t);
                }
                run.Clear();
                runLeft = false;
            }
            bool QuantifierAt(int k) => k < n && (pattern[k] == '?' || pattern[k] == '*' || (pattern[k] == '{' && k + 1 < n && pattern[k + 1] == '0'));

            while (i < n)
            {
                char c = pattern[i];
                if (c == '\\')
                {
                    if (i + 1 >= n) return null;
                    char e = pattern[i + 1];
                    bool literalPunct = !char.IsLetterOrDigit(e) && e != '_';
                    i += 2;
                    if (depth > 0) continue;
                    // \( \. \: ... is that character itself: a non-word character (an edge for the words around it)
                    if (literalPunct && !QuantifierAt(i)) { End(true); runLeft = true; }
                    else End(false);   // \w \d \b \s \x41 ...: can't tell
                    continue;
                }
                if (c == '[')
                {
                    // a character class: skip to its ]
                    int k = i + 1;
                    if (k < n && pattern[k] == '^') k++;
                    if (k < n && pattern[k] == ']') k++;
                    while (k < n && pattern[k] != ']') { if (pattern[k] == '\\') k++; k++; }
                    i = k + 1;
                    if (depth == 0) End(false);
                    continue;
                }
                if (c == '(') { if (depth == 0) End(false); depth++; i++; continue; }
                if (c == ')') { depth = Math.Max(0, depth - 1); i++; continue; }
                if (c == '|') { if (depth == 0) return null; i++; continue; }   // a choice at the top: no word is required
                if (depth > 0) { i++; continue; }
                if (c == '?' || c == '*' || c == '+' || c == '{' || c == '.' || c == '^' || c == '$')
                {
                    if (c == '{') { int k = pattern.IndexOf('}', i); i = k < 0 ? n : k + 1; } else i++;
                    End(false);
                    continue;
                }
                // a literal character: optional when a ? * {0 follows it
                if (QuantifierAt(i + 1)) { End(false); i++; continue; }
                if (IsWordChar(c)) run.Append(c);
                else { End(true); runLeft = true; }
                i++;
            }
            End(false);
            return terms.Count == 0 ? null : terms;
        }

        /// <summary>The text files that hold every term (see Term). Null when there are no terms.</summary>
        public List<string> Candidates(List<Term> terms)
        {
            if (terms == null || terms.Count == 0) return null;
            // whole words first (cheapest lookups), then longest: the set shrinks quickest
            terms = terms.OrderByDescending(t => t.Left && t.Right).ThenByDescending(t => t.Left).ThenByDescending(t => t.Word.Length).ToList();
            bool[] keep = null;
            foreach (var t in terms)
            {
                var have = new bool[TextFiles.Length];
                bool any = false;
                foreach (int w in WordsFor(t))
                    foreach (int f in FilesOf(w)) if ((uint)f < (uint)have.Length) { have[f] = true; any = true; }
                if (!any) return new List<string>();
                if (keep == null) keep = have;
                else
                {
                    any = false;
                    for (int f = 0; f < keep.Length; f++) { keep[f] &= have[f]; any |= keep[f]; }
                    if (!any) return new List<string>();
                }
            }
            var result = new List<string>();
            for (int f = 0; f < keep.Length; f++) if (keep[f]) result.Add(TextFiles[f]);
            return result;
        }

        // =========================================================
        //  words
        // =========================================================

        private static bool IsWordChar(char c) => (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || c == '_';

        /// <summary>Runs of letters / digits / _ that are 3+ long, lower case.</summary>
        public static IEnumerable<string> Words(string text)
        {
            int i = 0, n = text.Length;
            while (i < n)
            {
                while (i < n && !IsWordChar(text[i])) i++;
                int start = i;
                while (i < n && IsWordChar(text[i])) i++;
                if (i - start >= MinWord) yield return text.Substring(start, i - start).ToLowerInvariant();
            }
        }

        // =========================================================
        //  building / refreshing
        // =========================================================

        private sealed class Found
        {
            public string Path;
            public long Size, Time;
        }

        /// <summary>
        /// A fresh index of the folder. Files whose size and date are the same as in "old" keep their words
        /// without being read again. Never throws for a single unreadable file (it just has no words).
        /// </summary>
        public static FileIndex Build(string root, FileIndex old, CancellationToken ct)
        {
            var sw = Stopwatch.StartNew();
            root = Path.GetFullPath(root.TrimEnd('\\', '/'));

            // 1. walk the folder (names, sizes and dates only)
            var all = new List<string>();
            var text = new List<Found>();
            var stack = new Stack<string>();
            stack.Push(root);
            while (stack.Count > 0 && all.Count < MaxFiles)
            {
                ct.ThrowIfCancellationRequested();
                string dir = stack.Pop();
                try
                {
                    var di = new DirectoryInfo(dir);
                    foreach (var fi in di.EnumerateFiles())
                    {
                        all.Add(fi.FullName);
                        if (AgentTools.IsText(fi.FullName))
                            text.Add(new Found { Path = fi.FullName, Size = fi.Length, Time = fi.LastWriteTimeUtc.Ticks });
                    }
                    foreach (var d in di.EnumerateDirectories())
                        if ((d.Attributes & FileAttributes.ReparsePoint) == 0 && !AgentTools.IsBuildOutput(d.FullName)) stack.Push(d.FullName);   // every folder; links/junctions not followed (loops)
                }
                catch { /* no access: skip */ }
            }
            all.Sort(StringComparer.OrdinalIgnoreCase);
            text.Sort((a, b) => StringComparer.OrdinalIgnoreCase.Compare(a.Path, b.Path));

            // 2. which files kept their size + date (their words come from the old index)
            int nf = text.Count;
            var oldNumber = new int[nf];
            Dictionary<string, int> oldByPath = null;
            if (old != null && string.Equals(old.Root, root, StringComparison.OrdinalIgnoreCase))
            {
                oldByPath = new Dictionary<string, int>(old.TextFiles.Length, PathCmp);
                for (int i = 0; i < old.TextFiles.Length; i++) oldByPath[old.TextFiles[i]] = i;
            }
            var toRead = new List<int>();
            for (int i = 0; i < nf; i++)
            {
                oldNumber[i] = -1;
                if (oldByPath != null && oldByPath.TryGetValue(text[i].Path, out int o) &&
                    old._sizes[o] == text[i].Size && old._times[o] == text[i].Time)
                    oldNumber[i] = o;
                else toRead.Add(i);
            }

            // nothing changed: same words, only the full file list may differ (new pictures etc.)
            if (oldByPath != null && toRead.Count == 0 && nf == old.TextFiles.Length)
            {
                return new FileIndex
                {
                    Root = root, AllFiles = all.ToArray(), TextFiles = old.TextFiles, _sizes = old._sizes, _times = old._times,
                    _words = old._words, _postings = old._postings, BuiltUtc = DateTime.UtcNow, LastReadCount = 0,
                };
            }

            // 3. read the new / changed files (several threads)
            var newWords = new string[toRead.Count][];
            Parallel.For(0, toRead.Count, new ParallelOptions { CancellationToken = ct, MaxDegreeOfParallelism = Math.Max(2, Environment.ProcessorCount - 1) }, k =>
            {
                var f = text[toRead[k]];
                if (f.Size > MaxTextBytes) { newWords[k] = Array.Empty<string>(); return; }
                try { newWords[k] = new HashSet<string>(Words(File.ReadAllText(f.Path)), StringComparer.Ordinal).ToArray(); }
                catch { newWords[k] = Array.Empty<string>(); }
            });
            ct.ThrowIfCancellationRequested();

            // 4. word -> files: the old lists (renumbered, changed/removed files dropped) + the files just read
            var lists = new Dictionary<string, List<int>>(StringComparer.Ordinal);
            if (oldByPath != null)
            {
                var renumber = new int[old.TextFiles.Length];
                Array.Fill(renumber, -1);
                for (int i = 0; i < nf; i++) if (oldNumber[i] >= 0) renumber[oldNumber[i]] = i;
                for (int w = 0; w < old._words.Length; w++)
                {
                    List<int> l = null;
                    foreach (int f in old.FilesOf(w))
                    {
                        int to = (uint)f < (uint)renumber.Length ? renumber[f] : -1;
                        if (to >= 0) (l ??= new List<int>()).Add(to);
                    }
                    if (l != null) lists[old._words[w]] = l;
                }
            }
            for (int k = 0; k < toRead.Count; k++)
            {
                int fileNo = toRead[k];
                foreach (var w in newWords[k])
                {
                    if (!lists.TryGetValue(w, out var l)) lists[w] = l = new List<int>();
                    l.Add(fileNo);
                }
            }

            var words = lists.Keys.ToArray();
            Array.Sort(words, StringComparer.Ordinal);
            var postings = new byte[words.Length][];
            for (int w = 0; w < words.Length; w++)
            {
                var l = lists[words[w]];
                l.Sort();
                postings[w] = Encode(l);
            }

            var idx = new FileIndex
            {
                Root = root,
                AllFiles = all.ToArray(),
                TextFiles = text.Select(t => t.Path).ToArray(),
                _sizes = text.Select(t => t.Size).ToArray(),
                _times = text.Select(t => t.Time).ToArray(),
                _words = words,
                _postings = postings,
                BuiltUtc = DateTime.UtcNow,
                LastReadCount = toRead.Count,
            };
            return idx;
        }

        // =========================================================
        //  saving / loading (paths are stored relative to the folder)
        // =========================================================

        public void Save(string file)
        {
            string tmp = file + ".tmp";
            Directory.CreateDirectory(Path.GetDirectoryName(file));
            using (var fs = new FileStream(tmp, FileMode.Create, FileAccess.Write, FileShare.None, 1 << 16))
            using (var bw = new BinaryWriter(fs, Encoding.UTF8))
            {
                bw.Write("CCFI");
                bw.Write(FileVersion);
                bw.Write(Root);
                bw.Write(BuiltUtc.Ticks);
                bw.Write(AllFiles.Length);
                foreach (var f in AllFiles) bw.Write(Rel(f));
                bw.Write(TextFiles.Length);
                for (int i = 0; i < TextFiles.Length; i++) { bw.Write(Rel(TextFiles[i])); bw.Write(_sizes[i]); bw.Write(_times[i]); }
                bw.Write(_words.Length);
                for (int w = 0; w < _words.Length; w++)
                {
                    bw.Write(_words[w]);
                    bw.Write7BitEncodedInt(_postings[w].Length);
                    bw.Write(_postings[w]);
                }
                bw.Write("END");
            }
            File.Move(tmp, file, true);
        }

        /// <summary>The saved index of this folder, or null when there is none / it is for another folder / it is damaged.</summary>
        public static FileIndex Load(string file, string root)
        {
            try
            {
                if (!File.Exists(file)) return null;
                root = Path.GetFullPath(root.TrimEnd('\\', '/'));
                using var fs = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.Read, 1 << 16);
                using var br = new BinaryReader(fs, Encoding.UTF8);
                if (br.ReadString() != "CCFI" || br.ReadInt32() != FileVersion) return null;
                if (!string.Equals(br.ReadString(), root, StringComparison.OrdinalIgnoreCase)) return null;
                var idx = new FileIndex { Root = root, BuiltUtc = new DateTime(br.ReadInt64(), DateTimeKind.Utc) };
                string Abs(string rel) => rel.Length == 0 ? root : Path.Combine(root, rel);
                int na = br.ReadInt32();
                var all = new string[na];
                for (int i = 0; i < na; i++) all[i] = Abs(br.ReadString());
                int nt = br.ReadInt32();
                var tf = new string[nt]; var sz = new long[nt]; var tm = new long[nt];
                for (int i = 0; i < nt; i++) { tf[i] = Abs(br.ReadString()); sz[i] = br.ReadInt64(); tm[i] = br.ReadInt64(); }
                int nw = br.ReadInt32();
                var words = new string[nw]; var post = new byte[nw][];
                for (int w = 0; w < nw; w++)
                {
                    words[w] = br.ReadString();
                    int c = br.Read7BitEncodedInt();
                    post[w] = br.ReadBytes(c);
                    if (post[w].Length != c) return null;
                }
                if (br.ReadString() != "END") return null;
                idx.AllFiles = all; idx.TextFiles = tf; idx._sizes = sz; idx._times = tm; idx._words = words; idx._postings = post;
                return idx;
            }
            catch { return null; }
        }

        private string Rel(string full) =>
            full.Length > Root.Length && full.StartsWith(Root, StringComparison.OrdinalIgnoreCase) ? full.Substring(Root.Length + 1) : "";
    }

    /// <summary>
    /// The file indexes of the agent's folders: loaded from disk, refreshed in the background, saved after a change.
    /// Get() never waits for a big build: while there's no index yet, the tools fall back to reading every file.
    /// </summary>
    internal static class FileIndexes
    {
        private sealed class Slot
        {
            public string Label, Root;
            public FileIndex Index;
            public Task Building;
            public DateTime LastLook = DateTime.MinValue;
            public string Status = "not built";
        }

        private static readonly Dictionary<string, Slot> _slots = new(StringComparer.OrdinalIgnoreCase);
        private static readonly object _lock = new();

        /// <summary>Raised (background thread) when a folder's index was built or refreshed with changes: label, index, seconds.</summary>
        public static event Action<string, FileIndex, double> Ready;

        /// <summary>Small folders (game code) are refreshed before a search when older than this; big ones (engine) in the background.</summary>
        private static readonly TimeSpan SmallRefresh = TimeSpan.FromSeconds(15), BigRefresh = TimeSpan.FromMinutes(3);
        private const int SmallFolderFiles = 20000;

        public static string Folder => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "CppSnippetPad", "fileindex");

        private static string FileFor(string label, string root)
        {
            byte[] h = SHA1.HashData(Encoding.UTF8.GetBytes(Path.GetFullPath(root.TrimEnd('\\', '/')).ToLowerInvariant()));
            string safe = new string(label.Select(c => char.IsLetterOrDigit(c) || c == '-' ? c : '_').ToArray());
            return Path.Combine(Folder, safe + "-" + Convert.ToHexString(h, 0, 4).ToLowerInvariant() + ".idx");
        }

        /// <summary>Loads / builds the index of every agent folder (call at start and when the folders change).</summary>
        public static void StartAll()
        {
            var roots = AgentTools.Roots();
            foreach (var r in roots)
                if (AgentTools.OuterOf(r.Path, roots) == null)   // engine-cmake / assets use the engine / game index
                    Get(r.Label, r.Path, waitIfSmall: false);
        }

        /// <summary>AI > Folders > Rebuild: forget the saved indexes and read every file again.</summary>
        public static void RebuildAll()
        {
            lock (_lock)
            {
                foreach (var s in _slots.Values) { s.Index = null; s.LastLook = DateTime.MinValue; }
                _slots.Clear();
            }
            try { if (Directory.Exists(Folder)) foreach (var f in Directory.GetFiles(Folder, "*.idx")) File.Delete(f); } catch { }
            StartAll();
        }

        /// <summary>
        /// The index of a folder, or null while it's still being built the first time.
        /// A small folder whose index is older than 15 s is refreshed first (quick: only changed files are read).
        /// </summary>
        public static FileIndex Get(string label, string root, bool waitIfSmall = true)
        {
            if (string.IsNullOrWhiteSpace(root)) return null;
            string full;
            try { full = Path.GetFullPath(root.TrimEnd('\\', '/')); } catch { return null; }
            Slot s;
            Task wait = null;
            lock (_lock)
            {
                if (!_slots.TryGetValue(full, out s)) _slots[full] = s = new Slot { Label = label, Root = full };
                bool small = s.Index != null && s.Index.AllFiles.Length < SmallFolderFiles;
                var every = small ? SmallRefresh : BigRefresh;
                if ((s.Building == null || s.Building.IsCompleted) && DateTime.UtcNow - s.LastLook > every)
                {
                    s.LastLook = DateTime.UtcNow;
                    var slot = s;
                    s.Building = Task.Run(() => Refresh(slot));
                }
                if (waitIfSmall && small && s.Building != null && !s.Building.IsCompleted) wait = s.Building;
            }
            if (wait != null) { try { wait.Wait(TimeSpan.FromSeconds(10)); } catch { } }
            lock (_lock) return s.Index;
        }

        private static void Refresh(Slot s)
        {
            var sw = Stopwatch.StartNew();
            try
            {
                FileIndex cur;
                lock (_lock) cur = s.Index;
                string file = FileFor(s.Label, s.Root);
                if (cur == null)
                {
                    s.Status = "loading";
                    cur = FileIndex.Load(file, s.Root);
                    if (cur != null) lock (_lock) s.Index = cur;    // usable at once, even before the refresh below
                }
                if (!Directory.Exists(s.Root)) { s.Status = "folder not found"; return; }
                s.Status = cur == null ? "building" : "refreshing";
                var fresh = FileIndex.Build(s.Root, cur, CancellationToken.None);
                lock (_lock) { if (_slots.TryGetValue(s.Root, out var still) && still == s) s.Index = fresh; else return; }
                bool changed = cur == null || fresh.LastReadCount > 0 || fresh.TextFiles.Length != cur.TextFiles.Length;
                if (changed)
                {
                    try { fresh.Save(file); } catch { /* the index still works from memory */ }
                }
                s.Status = "ready";
                if (changed) Ready?.Invoke(s.Label, fresh, sw.Elapsed.TotalSeconds);
            }
            catch (Exception ex) { s.Status = "failed: " + ex.Message; }
        }

        /// <summary>One line per folder, for the AI tab: "engine: 48,210 files, 812,004 words (ready)".</summary>
        public static string StatusText()
        {
            var sb = new StringBuilder();
            lock (_lock)
                foreach (var s in _slots.Values)
                {
                    sb.Append(s.Label).Append(": ");
                    if (s.Index != null) sb.Append(s.Index.TextFiles.Length.ToString("N0")).Append(" text files, ")
                                           .Append(s.Index.WordCount.ToString("N0")).Append(" words, ");
                    sb.Append(s.Status).Append('\n');
                }
            return sb.Length == 0 ? "(no folders)\n" : sb.ToString();
        }
    }
}
