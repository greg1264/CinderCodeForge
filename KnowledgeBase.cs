// CinderCode Forge - Copyright (C) 2026 Gform
// SPDX-License-Identifier: GPL-3.0-or-later. Additional terms (keep the credit, mark changes): see NOTICE.md

using System.Text;
using System.Text.RegularExpressions;

namespace CppSnippetPad
{
    /// <summary>
    /// Separate knowledge base (Knowledge/ folder). Broader prose + reference articles.
    /// Used as a slower fallback / deep-reasoning source when the AI is unsure or the user asks for it.
    /// Format is the same as CodeLibrary entries so the parser can be shared.
    /// Auto-discovers a Knowledge folder next to the .exe or walking up from the app directory.
    /// </summary>
    public static class KnowledgeBase
    {
        /// <summary>The most characters one look-up gives.</summary>
        public static int MaxChars = 6000;

        public sealed class Entry
        {
            public string Path;
            public string Id;         // relative path without .md, e.g. "cryengine/movement/MoveBetweenTwoPoints": knowledge("<Id>") opens it
            public string Group;      // e.g. "cryengine/schematyc"
            public string Title;
            public string[] Tags = Array.Empty<string>();
            public string About = "";
            public string Status = "";
            public string Body = "";
            internal Dictionary<string, float> Words;      // stem -> weight (title and tags count most, then about, then the text)
        }

        private static string SettingsDir =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "CppSnippetPad");
        private static string FolderFile => Path.Combine(SettingsDir, "knowledge-folder.txt");

        public static string Folder
        {
            get
            {
                try
                {
                    string f = File.Exists(FolderFile) ? File.ReadAllText(FolderFile).Trim() : "";
                    if (f.Length > 0 && Directory.Exists(f)) return f;
                }
                catch { }

                // Auto-discover: Knowledge folder next to the .exe, or walking up a few levels
                // (covers running from bin/Debug/netX as well as the project root)
                string[] candidates = new[]
                {
                    Path.Combine(AppContext.BaseDirectory, "Knowledge"),
                    Path.Combine(AppContext.BaseDirectory, "..", "Knowledge"),
                    Path.Combine(AppContext.BaseDirectory, "..", "..", "Knowledge"),
                    Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Knowledge"),
                    Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Knowledge"),
                };
                foreach (var c in candidates)
                {
                    try
                    {
                        string full = Path.GetFullPath(c);
                        if (Directory.Exists(full) && Directory.EnumerateFiles(full, "*.md", SearchOption.AllDirectories).Any())
                            return full;
                    }
                    catch { }
                }
                return null;
            }
            set
            {
                try { Directory.CreateDirectory(SettingsDir); File.WriteAllText(FolderFile, value ?? ""); }
                catch { }
            }
        }

        // ---------------------------------------------------------
        //  loading: one file = one topic
        // ---------------------------------------------------------
        private static readonly object Lock = new();
        private static List<Entry> _entries;
        private static string _stamp = "";
        private static DateTime _checked = DateTime.MinValue;
        private static Dictionary<string, float> _idf = new(StringComparer.Ordinal);
        private static Dictionary<string, string> _folders = new(StringComparer.OrdinalIgnoreCase);      // folder -> what is in it (_folder.txt)
        private static List<string[]> _same = new();                                                     // synonyms.txt: one line = words for the same thing

        public static IReadOnlyList<Entry> Entries
        {
            get
            {
                string folder = Folder;
                if (folder == null || !Directory.Exists(folder)) return Array.Empty<Entry>();
                lock (Lock)
                {
                    // a file changed anywhere below counts too (the folder's own date only moves for files right inside it); looked at every 3 s at most
                    if (_entries != null && (DateTime.UtcNow - _checked).TotalSeconds < 3 && _stamp.StartsWith(folder + "|", StringComparison.Ordinal)) return _entries;
                    string stamp = Stamp(folder);
                    _checked = DateTime.UtcNow;
                    if (_entries != null && stamp == _stamp) return _entries;
                    Load(folder);
                    _stamp = stamp;
                    return _entries;
                }
            }
        }

        /// <summary>Words for the same thing (synonyms.txt), one array per line.</summary>
        public static IReadOnlyList<string[]> SameWords { get { _ = Entries; lock (Lock) return _same; } }

        private static string Stamp(string folder)
        {
            long files = 0, size = 0, newest = 0;
            foreach (var f in new DirectoryInfo(folder).EnumerateFiles("*", SearchOption.AllDirectories))
            {
                files++;
                size += f.Length;
                newest = Math.Max(newest, f.LastWriteTimeUtc.Ticks);
            }
            return folder + "|" + files + "|" + size + "|" + newest;
        }

        private static void Load(string folder)
        {
            var list = new List<Entry>();
            foreach (var file in Directory.EnumerateFiles(folder, "*.md", SearchOption.AllDirectories))
            {
                string name = Path.GetFileName(file);
                if (name.Equals("index.md", StringComparison.OrdinalIgnoreCase) || name.Equals("README.md", StringComparison.OrdinalIgnoreCase)) continue;
                try
                {
                    var e = Parse(File.ReadAllText(file).Replace("\r\n", "\n"));
                    if (e == null) continue;
                    e.Path = file;
                    string rel = Path.GetRelativePath(folder, file).Replace('\\', '/');
                    e.Id = rel.Substring(0, rel.Length - 3);
                    e.Group = e.Id.Contains('/') ? e.Id.Substring(0, e.Id.LastIndexOf('/')) : ".";
                    if (string.IsNullOrWhiteSpace(e.Title)) e.Title = Path.GetFileNameWithoutExtension(file);
                    list.Add(e);
                }
                catch { /* skip bad file */ }
            }
            list.Sort((x, y) => string.Compare(x.Id, y.Id, StringComparison.OrdinalIgnoreCase));

            var folders = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var file in Directory.EnumerateFiles(folder, "_folder.txt", SearchOption.AllDirectories))
                try { folders[Path.GetRelativePath(folder, Path.GetDirectoryName(file) ?? folder).Replace('\\', '/')] = File.ReadAllText(file).Trim().Replace("\r", "").Replace("\n", " "); } catch { }

            var same = new List<string[]>();
            try
            {
                string f = Path.Combine(folder, "synonyms.txt");
                if (File.Exists(f))
                    foreach (var line in File.ReadAllLines(f))
                        if (!line.TrimStart().StartsWith("#"))
                        {
                            var words = line.Split(',').Select(w => string.Join(" ", Words(w))).Where(w => w.Length > 0).Distinct().ToArray();
                            if (words.Length > 1) same.Add(words);
                        }
            }
            catch { }

            Index(list);
            _entries = list;
            _folders = folders;
            _same = same;
        }

        /// <summary>An entry from its text, or null when it has no "---" line between head and body.</summary>
        private static Entry Parse(string text)
        {
            int sep = text.IndexOf("\n---\n", StringComparison.Ordinal);
            if (sep < 0) return null;
            var e = new Entry { Body = text.Substring(sep + 5).Trim() };
            foreach (var line in text.Substring(0, sep).Split('\n'))
            {
                if (line.StartsWith("# ")) e.Title = line.Substring(2).Trim();
                else if (line.StartsWith("tags:", StringComparison.OrdinalIgnoreCase))
                    e.Tags = line.Substring(5).Split(',').Select(t => t.Trim().ToLowerInvariant()).Where(t => t.Length > 0).ToArray();
                else if (line.StartsWith("about:", StringComparison.OrdinalIgnoreCase)) e.About = line.Substring(6).Trim();
                else if (line.StartsWith("status:", StringComparison.OrdinalIgnoreCase)) e.Status = line.Substring(7).Trim();
            }
            return e;
        }

        // ---------------------------------------------------------
        //  the search: a word counts for more the fewer files have it, and more in the title or tags than in the text
        // ---------------------------------------------------------
        private static readonly HashSet<string> Small = new(StringComparer.Ordinal)
        {
            "the", "a", "an", "and", "or", "to", "of", "in", "on", "for", "with", "is", "it", "its", "that", "this", "these", "be", "as", "at", "by", "from", "my", "me",
            "i", "you", "your", "we", "do", "does", "can", "will", "would", "should", "if", "when", "then", "so", "but", "not", "no", "how", "what", "which", "who", "are",
            "was", "were", "has", "have", "had", "make", "made", "create", "write", "want", "need", "please", "add", "get", "set", "let", "use", "using", "used", "one", "two",
            "doesn", "don", "isn", "won", "can", "didn", "work", "works", "without", "some", "any", "all", "also", "just", "like", "into", "out", "up", "there", "able", "settable", "setable",
        };

        /// <summary>The words of a text as stems: "Doors" and "door" are the same, RayWorldIntersection also counts as ray, world, intersection.</summary>
        private static IEnumerable<string> Words(string text)
        {
            text = (text ?? "").Replace("C#", "csharp").Replace("c#", "csharp").Replace("C++", "cpp").Replace("c++", "cpp");
            foreach (Match m in Regex.Matches(text, @"[A-Za-z_][A-Za-z0-9_]*"))
            {
                string w = m.Value.Trim('_');
                if (w.Length < 2) continue;
                string low = w.ToLowerInvariant();
                if (!Small.Contains(low)) yield return Stem(low);
                if (w.Length < 6) continue;
                var parts = Regex.Matches(w, @"[A-Z]+(?![a-z])|[A-Z]?[a-z]+|[0-9]+");
                if (parts.Count < 2) continue;
                foreach (Match p in parts)
                {
                    string part = p.Value.ToLowerInvariant();
                    if (part.Length > 2 && !Small.Contains(part)) yield return Stem(part);
                }
            }
        }

        private static string Stem(string w)
        {
            if (w.Length > 4 && w.EndsWith("ies")) w = w.Substring(0, w.Length - 3) + "y";
            else if (w.Length > 5 && w.EndsWith("ing")) w = w.Substring(0, w.Length - 3);
            else if (w.Length > 4 && w.EndsWith("ed")) w = w.Substring(0, w.Length - 2);
            else if (w.Length > 3 && w.EndsWith("s") && !w.EndsWith("ss")) w = w.Substring(0, w.Length - 1);
            if (w.Length > 4 && w[^1] == w[^2] && w[^1] != 's' && w[^1] != 'l') w = w.Substring(0, w.Length - 1);      // running -> runn -> run
            return w.Length > 3 && w[^1] == 'e' ? w.Substring(0, w.Length - 1) : w;
        }

        private static void Index(List<Entry> list)
        {
            double average = Math.Max(1, list.Count == 0 ? 1 : list.Average(e => (double)e.Body.Length));
            var inFiles = new Dictionary<string, int>(StringComparer.Ordinal);
            foreach (var e in list)
            {
                var words = new Dictionary<string, float>(StringComparer.Ordinal);
                void Count(string text, float weight) { foreach (var w in Words(text)) words[w] = words.TryGetValue(w, out var old) ? old + weight : weight; }
                Count(e.Title, 4);
                Count(string.Join(" , ", e.Tags), 3);
                Count(e.About, 2);
                Count(e.Body, (float)(1 / (0.4 + 0.6 * e.Body.Length / average)));      // a word in a short text says more than in a long one
                e.Words = words;
                foreach (var w in words.Keys) inFiles[w] = inFiles.TryGetValue(w, out var n) ? n + 1 : 1;
            }
            _idf = inFiles.ToDictionary(p => p.Key, p => (float)Math.Log(1 + (list.Count - p.Value + 0.5) / (p.Value + 0.5)), StringComparer.Ordinal);
        }

        /// <summary>The entries that fit the question, best first. minimum: the lowest score that counts.</summary>
        public static List<(Entry entry, double score)> Search(string question, string code = null, double minimum = 5)
        {
            var entries = Entries;
            var found = new List<(Entry, double)>();
            if (entries.Count == 0) return found;
            Dictionary<string, float> idf;
            List<string[]> same;
            lock (Lock) { idf = _idf; same = _same; }

            var asked = new Dictionary<string, double>(StringComparer.Ordinal);
            void Ask(string word, double weight) { if (!asked.TryGetValue(word, out var old) || old < weight) asked[word] = weight; }
            string line = " " + string.Join(" ", Words(question)) + " ";
            foreach (var w in line.Split(' ', StringSplitOptions.RemoveEmptyEntries)) Ask(w, 1);
            foreach (var group in same)
                if (group.Any(g => line.Contains(" " + g + " ")))
                    foreach (var g in group) foreach (var w in g.Split(' ')) Ask(w, 0.5);
            if (code != null) foreach (var w in Words(code).Distinct().Take(400)) if (!asked.ContainsKey(w)) asked[w] = 0.08;

            foreach (var e in entries)
            {
                double score = 0;
                foreach (var (word, weight) in asked)
                    if (e.Words.TryGetValue(word, out var f) && idf.TryGetValue(word, out var rare)) score += weight * rare * f / (f + 1.5);
                // the lessons on writing code before the manual's pages on clicking through the editor
                if (e.Group.StartsWith("cryengine", StringComparison.OrdinalIgnoreCase)) score *= 1.25;
                else if (e.Group.StartsWith("manual", StringComparison.OrdinalIgnoreCase) && !e.Group.StartsWith("manual/logic-in-code", StringComparison.OrdinalIgnoreCase)) score *= 0.8;
                if (score >= minimum) found.Add((e, score));
            }
            return found.OrderByDescending(x => x.Item2).ThenBy(x => x.Item1.Body.Length).ToList();
        }

        /// <summary>
        /// The best entry whole (a second one when it fits nearly as well), then the other matches as index lines: id - what it is about. deep: look wider.
        /// </summary>
        public static string Lookup(string question, string code = null, bool deep = false)
        {
            var found = Search(question, code, deep ? 1.5 : 5);
            if (found.Count == 0) return "";
            double top = found[0].score;

            var sb = new StringBuilder("## Local knowledge\n(Reference only. If anything here disagrees with the CRYENGINE rules above or with my EXISTING files, those win.)\n");
            const int LinesRoom = 1500;
            int whole = 0;
            foreach (var (e, score) in found.Take(deep ? 3 : 2))
            {
                if (whole > 0 && score < top * (deep ? 0.6 : 0.75)) break;
                string block = "\n### " + e.Title + "  (" + e.Id + ")\n" + e.Body + "\n";
                if (whole == 0 && block.Length > MaxChars - LinesRoom - sb.Length) block = block.Substring(0, MaxChars - LinesRoom - sb.Length) + "\n[cut: open it whole with knowledge(\"" + e.Id + "\")]\n";
                if (sb.Length + block.Length > MaxChars - LinesRoom) break;
                sb.Append(block);
                whole++;
            }
            var rest = found.Skip(whole).Where(x => x.score >= top * 0.35).Take(deep ? 12 : 8).ToList();
            if (rest.Count > 0)
            {
                sb.Append("\nALSO IN THE INDEX (open one with knowledge(\"<id>\"), only when you need it):\n");
                foreach (var (e, _) in rest)
                {
                    string l = Line(e) + "\n";
                    if (sb.Length + l.Length > MaxChars) break;
                    sb.Append(l);
                }
            }
            return sb.ToString();
        }

        private static string Line(Entry e) => "- " + e.Id + " - " + (e.About.Length == 0 ? e.Title : e.About.Length > 130 ? e.About.Substring(0, 127) + "..." : e.About);

        // ---------------------------------------------------------
        //  the index: folders -> files -> one line each
        // ---------------------------------------------------------
        /// <summary>One entry by its id, or null.</summary>
        public static Entry Find(string id)
        {
            id = (id ?? "").Trim().Trim('/').Replace('\\', '/');
            if (id.EndsWith(".md", StringComparison.OrdinalIgnoreCase)) id = id.Substring(0, id.Length - 3);
            return id.Length == 0 ? null : Entries.FirstOrDefault(e => e.Id.Equals(id, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>The index of one folder ("" = the top): its folders with what is in them, then its files with one line each. Null when there is no such folder.</summary>
        public static string Index(string folder)
        {
            folder = (folder ?? "").Trim().Trim('/').Replace('\\', '/');
            var entries = Entries;
            string start = folder.Length == 0 ? "" : folder + "/";
            var inside = entries.Where(e => e.Id.StartsWith(start, StringComparison.OrdinalIgnoreCase)).ToList();
            if (inside.Count == 0) return null;
            Dictionary<string, string> about;
            lock (Lock) about = _folders;

            var sb = new StringBuilder("# Index" + (folder.Length == 0 ? "" : ": " + folder) + "\n");
            sb.Append("(a folder: knowledge(\"index " + (folder.Length == 0 ? "cryengine" : folder + "/...") + "\"), a file: knowledge(\"<id>\"))\n");
            foreach (var g in inside.Where(e => e.Id.IndexOf('/', start.Length) > 0)
                                    .GroupBy(e => e.Id.Substring(0, e.Id.IndexOf('/', start.Length)), StringComparer.OrdinalIgnoreCase))
                sb.Append("- ").Append(g.Key).Append("/ (").Append(g.Count()).Append(g.Count() == 1 ? " file)" : " files)")
                  .Append(about.TryGetValue(g.Key, out var what) && what.Length > 0 ? " - " + what : "").Append('\n');
            foreach (var e in inside.Where(e => e.Id.IndexOf('/', start.Length) < 0)) sb.Append(Line(e)).Append('\n');
            return sb.ToString();
        }

        /// <summary>Writes an index.md in every folder, for reading by hand (the app and the agent make their own from the files). Returns how many.</summary>
        public static int WriteIndexFiles()
        {
            string root = Folder;
            if (root == null) return 0;
            var folders = Entries.SelectMany(e =>
            {
                var up = new List<string> { "" };
                for (int i = e.Id.IndexOf('/'); i > 0; i = e.Id.IndexOf('/', i + 1)) up.Add(e.Id.Substring(0, i));
                return up;
            }).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            foreach (var f in folders)
                File.WriteAllText(Path.Combine(root, f.Replace('/', Path.DirectorySeparatorChar), "index.md"),
                    string.Join("\n", Index(f).Split('\n').Where((_, i) => i != 1)).TrimEnd() + "\n");
            return folders.Count;
        }

        /// <summary>version.txt of a Knowledge folder, 0 when it has none (older than 2.49).</summary>
        private static int VersionOf(string folder)
        {
            try { return int.TryParse(File.ReadAllText(Path.Combine(folder, "version.txt")).Trim(), out int v) ? v : 0; } catch { return 0; }
        }

        /// <summary>A sentence when the folder the user picked is older than the one that came with the app, else null.</summary>
        public static string OutdatedNote()
        {
            string own = Path.Combine(AppContext.BaseDirectory, "Knowledge"), used = Folder;
            if (used == null || !Directory.Exists(own) || Path.GetFullPath(used).TrimEnd('\\', '/').Equals(Path.GetFullPath(own).TrimEnd('\\', '/'), StringComparison.OrdinalIgnoreCase)) return null;
            int have = VersionOf(used), can = VersionOf(own);
            return have >= can ? null : "Your picked Knowledge folder is older than the one that came with this version (" + used + "). AI > Knowledge > Use the app's own folder switches to the new one.";
        }

        /// <summary>True if the question or a previous answer looks like the user wants deep reasoning / is unsure.</summary>
        public static bool WantsDeep(string question, string previousAnswer = null)
        {
            string q = (question ?? "").ToLowerInvariant();
            if (q.Contains("deep") || q.Contains("think carefully") || q.Contains("check knowledge")
                || q.Contains("are you sure") || q.Contains("look it up") || q.Contains("knowledge base"))
                return true;

            if (!string.IsNullOrWhiteSpace(previousAnswer))
            {
                string a = previousAnswer.ToLowerInvariant();
                if (a.Contains("couldn't find this in the 5.7 code") || a.Contains("could not find this in the 5.7 code")
                    || a.Contains("i'm not sure") || a.Contains("i am not sure") || a.Contains("i think")
                    || a.Contains("might be") || a.Contains("probably") || a.Contains("guess")
                    || a.Contains("not certain") || a.Contains("uncertain"))
                    return true;
            }
            return false;
        }

        public static string Info()
        {
            string folder = Folder;
            if (folder == null) return "No knowledge folder found (AI > Knowledge > Pick folder, or place a Knowledge folder next to the app).";
            if (!Directory.Exists(folder)) return "Knowledge folder not found: " + folder;
            return $"{Entries.Count} knowledge entries in {folder}" + (OutdatedNote() is { } old ? "\n" + old : "");
        }
    }
}
