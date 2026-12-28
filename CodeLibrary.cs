// CinderCode Forge - Copyright (C) 2026 Gform
// SPDX-License-Identifier: GPL-3.0-or-later. Additional terms (keep the credit, mark changes): see NOTICE.md

using System.Text;
using System.Text.RegularExpressions;

namespace CppSnippetPad
{
    /// <summary>
    /// The code library: a folder (you pick it) full of .md entries, each one a working, tested example.
    /// Every question is matched against the entries' tags/title/about, and the best 1-3 entries are sent
    /// to the AI in full, so it copies working code instead of guessing.
    ///
    /// Entry file format (any sub folder, any name ending in .md, except index.md):
    ///   # Title
    ///   tags: word, two words, std::vector, ...
    ///   about: one line saying what it shows
    ///   status: tested / built and working / not tested
    ///   ---
    ///   notes and ```cpp code blocks
    /// </summary>
    public static class CodeLibrary
    {
        /// <summary>Most characters of library entries sent with one question (the app raises it for models with a bigger memory).</summary>
        public static int MaxChars = 5000;
        public const int MaxEntries = 3;

        public sealed class Entry
        {
            public string Path;       // full path of the .md file
            public string Group;      // sub folder, e.g. "Cpp/Containers"
            public string Title;
            public string[] Tags = Array.Empty<string>();
            public string About = "";
            public string Status = "";
            public string Body = "";  // everything after the --- line
        }

        // ---------------------------------------------------------
        //  settings: which folder
        // ---------------------------------------------------------
        private static string SettingsDir =>
            System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "CppSnippetPad");
        private static string FolderFile => System.IO.Path.Combine(SettingsDir, "ai-library-folder.txt");

        /// <summary>The library folder, or null when none is picked yet.</summary>
        public static string Folder
        {
            get
            {
                try
                {
                    string f = File.Exists(FolderFile) ? File.ReadAllText(FolderFile).Trim() : "";
                    return f.Length > 0 ? f : null;
                }
                catch { return null; }
            }
            set
            {
                try { Directory.CreateDirectory(SettingsDir); File.WriteAllText(FolderFile, value ?? ""); }
                catch { /* not important */ }
                lock (_lock) _loadedKey = null;
            }
        }

        /// <summary>The starter entries shipped next to the .exe (Library\Cpp\...).</summary>
        public static string StarterFolder => System.IO.Path.Combine(AppContext.BaseDirectory, "Library");

        // ---------------------------------------------------------
        //  loading (re-read only when files change)
        // ---------------------------------------------------------
        private static readonly object _lock = new();
        private static List<Entry> _entries = new();
        private static string _loadedKey;

        public static IReadOnlyList<Entry> Entries { get { lock (_lock) { EnsureLoaded(); return _entries.ToList(); } } }

        private static string Key(string folder)
        {
            if (folder == null || !Directory.Exists(folder)) return "none";
            var files = Directory.EnumerateFiles(folder, "*.md", SearchOption.AllDirectories)
                                 .Where(f => !IsIndex(f)).ToList();
            long newest = files.Count == 0 ? 0 : files.Max(f => File.GetLastWriteTimeUtc(f).Ticks);
            return folder + "|" + files.Count + "|" + newest;
        }

        private static bool IsIndex(string f) => string.Equals(System.IO.Path.GetFileName(f), "index.md", StringComparison.OrdinalIgnoreCase);

        private static void EnsureLoaded()
        {
            string folder = Folder;
            string key;
            try { key = Key(folder); } catch { key = "none"; }
            if (key == _loadedKey) return;

            var list = new List<Entry>();
            if (folder != null && Directory.Exists(folder))
            {
                foreach (var f in Directory.EnumerateFiles(folder, "*.md", SearchOption.AllDirectories))
                {
                    if (IsIndex(f)) continue;
                    var e = Parse(f, folder);
                    if (e != null) list.Add(e);
                }
            }
            _entries = list.OrderBy(e => e.Group).ThenBy(e => e.Title).ToList();
            _loadedKey = key;
        }

        private static Entry Parse(string file, string root)
        {
            try
            {
                string text = File.ReadAllText(file).Replace("\r\n", "\n");
                var e = new Entry
                {
                    Path = file,
                    Group = System.IO.Path.GetRelativePath(root, System.IO.Path.GetDirectoryName(file) ?? root).Replace('\\', '/'),
                    Title = System.IO.Path.GetFileNameWithoutExtension(file),
                };
                if (e.Group == ".") e.Group = "";

                var lines = text.Split('\n');
                int i = 0;
                for (; i < lines.Length; i++)
                {
                    string l = lines[i].Trim();
                    if (l == "---") { i++; break; }
                    if (l.StartsWith("# ")) e.Title = l.Substring(2).Trim();
                    else if (l.StartsWith("tags:", StringComparison.OrdinalIgnoreCase))
                        e.Tags = l.Substring(5).Split(',').Select(t => t.Trim().ToLowerInvariant()).Where(t => t.Length > 0).ToArray();
                    else if (l.StartsWith("about:", StringComparison.OrdinalIgnoreCase)) e.About = l.Substring(6).Trim();
                    else if (l.StartsWith("status:", StringComparison.OrdinalIgnoreCase)) e.Status = l.Substring(7).Trim();
                }
                // no --- line: the whole file is the body
                e.Body = i >= lines.Length ? text : string.Join("\n", lines.Skip(i)).Trim();
                return e;
            }
            catch { return null; }
        }

        // ---------------------------------------------------------
        //  index.md (for you to read; the app itself matches on the entries)
        // ---------------------------------------------------------
        public static int WriteIndex()
        {
            string folder = Folder;
            if (folder == null || !Directory.Exists(folder)) return 0;
            var entries = Entries;
            var sb = new StringBuilder();
            sb.AppendLine("# Code library index");
            sb.AppendLine("Made by CppSnippetPad (AI > Code library > Rebuild index). Edit the entries, not this file.");
            sb.AppendLine($"{entries.Count} entries.");
            foreach (var g in entries.GroupBy(e => e.Group))
            {
                sb.AppendLine();
                sb.AppendLine("## " + (g.Key.Length == 0 ? "(top folder)" : g.Key));
                foreach (var e in g)
                {
                    string rel = System.IO.Path.GetRelativePath(folder, e.Path).Replace('\\', '/');
                    sb.AppendLine($"- [{e.Title}]({rel}) — {e.About}");
                    if (e.Tags.Length > 0) sb.AppendLine("  tags: " + string.Join(", ", e.Tags));
                }
            }
            try { File.WriteAllText(System.IO.Path.Combine(folder, "index.md"), sb.ToString()); } catch { }
            return entries.Count;
        }

        /// <summary>
        /// Starter entries that had a mistake in them: the SHA-256 of the old text (LF). Such a file is replaced, but only when it is still exactly that
        /// text; one the user changed stays. SampleRotator.md (to 2.50): m_started = false on the entering Reset lost what a Start signal had begun.
        /// </summary>
        private static readonly Dictionary<string, string> Mistaken = new(StringComparer.OrdinalIgnoreCase)
        {
            ["Cryengine/Components/SampleRotator.md"] = "342E8920463B55CEE9CAEF69EF118E5006736CD4B883CB1802FD321E837A6F87",
        };

        private static bool IsMistaken(string rel, string path)
        {
            if (!Mistaken.TryGetValue(rel.Replace('\\', '/'), out var old)) return false;
            try { return Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(Encoding.UTF8.GetBytes(File.ReadAllText(path).Replace("\r\n", "\n")))) == old; }
            catch { return false; }
        }

        /// <summary>Copies the starter entries into the library folder. Existing files are never overwritten (except Mistaken ones nobody changed). Returns how many were added.</summary>
        public static int InstallStarter(out int corrected)
        {
            corrected = 0;
            string folder = Folder;
            if (folder == null) return 0;
            if (!Directory.Exists(StarterFolder)) return -1;
            int added = 0;
            foreach (var src in Directory.EnumerateFiles(StarterFolder, "*.md", SearchOption.AllDirectories))
            {
                string rel = System.IO.Path.GetRelativePath(StarterFolder, src);
                string dst = System.IO.Path.Combine(folder, rel);
                if (File.Exists(dst))
                {
                    if (IsMistaken(rel, dst)) try { File.Copy(src, dst, true); corrected++; } catch { /* read-only: it stays */ }
                    continue;
                }
                Directory.CreateDirectory(System.IO.Path.GetDirectoryName(dst));
                File.Copy(src, dst);
                added++;
            }
            lock (_lock) _loadedKey = null;
            WriteIndex();
            return added;
        }

        // ---------------------------------------------------------
        //  adding entries (AI tab: Add to library)
        // ---------------------------------------------------------

        /// <summary>Sub folders that already hold entries, e.g. "Cpp/Containers", "Mine".</summary>
        public static List<string> Groups()
        {
            var g = Entries.Select(e => e.Group).Where(x => x.Length > 0).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            if (!g.Contains("Mine", StringComparer.OrdinalIgnoreCase)) g.Insert(0, "Mine");
            return g;
        }

        /// <summary>File name made from a title: letters, digits, '-' and '_' only.</summary>
        public static string SafeFileName(string title)
        {
            var sb = new StringBuilder();
            bool upper = true;
            foreach (char c in title ?? "")
            {
                if (char.IsLetterOrDigit(c) || c == '_' || c == '-') { sb.Append(upper ? char.ToUpperInvariant(c) : c); upper = false; }
                else upper = true;
                if (sb.Length >= 60) break;
            }
            return sb.Length == 0 ? "Entry" : sb.ToString();
        }

        /// <summary>Full path the entry would be saved to.</summary>
        public static string PathFor(string group, string title)
        {
            string folder = Folder ?? "";
            string g = (group ?? "").Replace('\\', '/').Trim('/', ' ');
            foreach (var part in g.Split('/'))
                if (part == ".." || part == ".") g = "Mine";
            return System.IO.Path.Combine(folder, g.Replace('/', System.IO.Path.DirectorySeparatorChar), SafeFileName(title) + ".md");
        }

        /// <summary>Tag ideas from the question and the code: plain words + C++/engine names used in the code.</summary>
        public static string SuggestTags(string question, IEnumerable<string> codes)
        {
            var tags = new List<string>();
            void Add(string t)
            {
                t = t.Trim().ToLowerInvariant();
                if (t.Length >= 3 && !StopWords.Contains(t) && !tags.Contains(t)) tags.Add(t);
            }
            foreach (Match m in Regex.Matches(question ?? "", @"[A-Za-z_][A-Za-z0-9_]{2,}")) Add(m.Value);
            string all = string.Join("\n", codes ?? Enumerable.Empty<string>());
            // names that say what the code is about: classes, engine/std types, macros, C# types
            foreach (Match m in Regex.Matches(all, @"\b(?:std::\w+|C[A-Z]\w{3,}|I[A-Z]\w{3,}|S[A-Z]\w{3,}|SCHEMATYC_\w+|Schematyc::\w+|E[A-Z]\w{3,}|List<|Dictionary<|Task<|async |await )"))
                Add(m.Value.TrimEnd('<', ' '));
            return string.Join(", ", tags.Take(16));
        }

        public sealed class NewEntry
        {
            public string Group = "Mine";
            public string Title = "";
            public string Tags = "";
            public string About = "";
            public string Status = "built and working";
            public string Note = "";
            public string History = "";
            public List<(string name, string code)> Files = new();
        }

        /// <summary>
        /// Writes the entry. If the file already exists, its code and note are replaced and its
        /// history lines are kept, with the new history line added at the end. Returns the path.
        /// </summary>
        public static string Save(NewEntry n)
        {
            string path = PathFor(n.Group, n.Title);
            Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path));

            var history = new List<string>();
            if (File.Exists(path))
            {
                string old = File.ReadAllText(path).Replace("\r\n", "\n");
                int h = old.IndexOf("\n## History\n", StringComparison.Ordinal);
                if (h >= 0)
                    history.AddRange(old.Substring(h + 12).Split('\n').Select(l => l.TrimEnd()).Where(l => l.StartsWith("- ")));
                File.Copy(path, path + ".bak", true);
            }
            if (!string.IsNullOrWhiteSpace(n.History))
                history.Add("- " + DateTime.Now.ToString("yyyy-MM-dd") + " " + n.History.Trim().Replace("\r", "").Replace("\n", " "));

            var sb = new StringBuilder();
            sb.Append("# ").Append(n.Title.Trim()).Append('\n');
            sb.Append("tags: ").Append(n.Tags.Trim()).Append('\n');
            sb.Append("about: ").Append(n.About.Trim().Replace("\r", "").Replace("\n", " ")).Append('\n');
            sb.Append("status: ").Append(n.Status.Trim()).Append('\n');
            sb.Append("---\n");
            if (!string.IsNullOrWhiteSpace(n.Note)) sb.Append(n.Note.Replace("\r\n", "\n").Trim()).Append("\n\n");
            foreach (var (name, code) in n.Files)
            {
                // Real GUIDs never go into the library: the AI would copy them and two components would share one.
                // {NEW-GUID} is filled with a fresh GUID by the app whenever an answer uses it.
                string body = Regex.Replace(code.Replace("\r\n", "\n").TrimEnd(),
                    @"""\{[0-9A-Fa-f]{8}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{12}\}""_cry_guid",
                    @"""{NEW-GUID}""_cry_guid");
                string first = body.Split('\n').FirstOrDefault(l => l.Trim().Length > 0) ?? "";
                bool cmake = name.EndsWith(".txt", StringComparison.OrdinalIgnoreCase) || name.EndsWith(".cmake", StringComparison.OrdinalIgnoreCase);
                bool csharp = name.EndsWith(".cs", StringComparison.OrdinalIgnoreCase)
                              || (n.Group ?? "").IndexOf("CSharp", StringComparison.OrdinalIgnoreCase) >= 0
                              || (n.Group ?? "").IndexOf("C#", StringComparison.OrdinalIgnoreCase) >= 0;
                if (!first.Contains(name)) body = (cmake ? "# " : "// ") + name + "\n" + body;   // keep the file name on line 1
                string lang = cmake ? "cmake" : (csharp ? "csharp" : "cpp");
                sb.Append("```").Append(lang).Append('\n').Append(body).Append("\n```\n\n");
            }
            if (history.Count > 0)
            {
                sb.Append("## History\n");
                foreach (var l in history) sb.Append(l).Append('\n');
            }
            File.WriteAllText(path, sb.ToString().Replace("\n", "\r\n"));
            lock (_lock) _loadedKey = null;
            WriteIndex();
            return path;
        }

        // ---------------------------------------------------------
        //  lookup
        // ---------------------------------------------------------
        private static readonly HashSet<string> StopWords = new(StringComparer.OrdinalIgnoreCase)
        {
            "the","and","for","with","how","what","why","can","you","does","this","that","make","use","using","need",
            "want","write","code","give","show","into","from","have","has","get","set","not","are","was","its","all",
            "please","when","which","there","their","them","then","than","should","would","could","like","just","one",
            "here","some","way","about","help","new","add","fix","error","work","works","working","file","files","cpp","c++",
        };

        /// <summary>
        /// The best matching entries for this question (and the code sent with it), as text for the AI.
        /// Empty when nothing matches well enough.
        /// </summary>
        public static string Lookup(string question, string code)
        {
            List<Entry> entries;
            lock (_lock) { EnsureLoaded(); entries = _entries; }
            if (entries.Count == 0) return "";

            string q = " " + Regex.Replace((question ?? "").ToLowerInvariant(), @"[^a-z0-9_:+#\.]+", " ") + " ";
            var qWords = new HashSet<string>(Regex.Matches(q, @"[a-z_][a-z0-9_:+]*[a-z0-9_+]|[a-z]{3,}").Select(m => m.Value)
                                                  .Where(w => w.Length >= 3 && !StopWords.Contains(w)));
            // C++ names in the sent code (std::vector, unique_ptr, find_if...) count a little
            var codeWords = new HashSet<string>(Regex.Matches((code ?? "").ToLowerInvariant(), @"std::[a-z_]+|\b[a-z_]{4,}\b")
                                                  .Select(m => m.Value.StartsWith("std::") ? m.Value.Substring(5) : m.Value));

            var scored = new List<(Entry e, int score)>();
            foreach (var e in entries)
            {
                int s = 0;
                foreach (var tag in e.Tags)
                {
                    if (tag.Contains(' '))
                    {
                        if (q.Contains(" " + tag + " ")) s += 14;                  // a whole phrase from the tags
                    }
                    else if (qWords.Contains(tag)) s += 10;
                    else if (Regex.IsMatch(tag, @"[^a-z0-9_]") && q.Contains(" " + tag + " ")) s += 10;   // std::vector, c_str, operator+ ...
                    else if (tag.Length >= 5 && qWords.Any(w => w.Length >= 4 && (tag.StartsWith(w) || w.StartsWith(tag)))) s += 5;   // vectors / vector
                    else if (codeWords.Contains(tag.StartsWith("std::") ? tag.Substring(5) : tag)) s += 2;
                }
                foreach (var w in Regex.Matches(e.Title.ToLowerInvariant(), @"[a-z_]{4,}").Select(m => m.Value).Distinct())
                    if (qWords.Contains(w)) s += 3;
                foreach (var w in Regex.Matches(e.About.ToLowerInvariant(), @"[a-z_]{5,}").Select(m => m.Value).Distinct())
                    if (qWords.Contains(w)) s += 1;
                if (s >= 10) scored.Add((e, s));
            }
            if (scored.Count == 0) return "";

            var sb = new StringBuilder();
            sb.Append("## Code library — tested examples that match the question. Copy these patterns; they compile.\n");
            int used = 0;
            foreach (var (e, _) in scored.OrderByDescending(x => x.score).ThenBy(x => x.e.Body.Length))
            {
                string block = "\n### " + e.Title + (e.Status.Length > 0 ? "  [" + e.Status + "]" : "") + "\n" + e.Body + "\n";
                if (sb.Length + block.Length > MaxChars)
                {
                    if (used == 0) { sb.Append(block.Substring(0, Math.Max(0, MaxChars - sb.Length))).Append("\n[cut]\n"); used++; }
                    break;
                }
                sb.Append(block);
                if (++used >= MaxEntries) break;
            }
            return sb.ToString();
        }

        /// <summary>Short status line for the menu / messages.</summary>
        public static string Info()
        {
            string folder = Folder;
            if (folder == null) return "No code library folder picked (AI > Code library > Pick folder).";
            if (!Directory.Exists(folder)) return "Code library folder not found: " + folder;
            return $"{Entries.Count} entries in {folder}";
        }
    }
}
