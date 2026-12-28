// CinderCode Forge - Copyright (C) 2026 Gform
// SPDX-License-Identifier: GPL-3.0-or-later. Additional terms (keep the credit, mark changes): see NOTICE.md

namespace CppSnippetPad
{
    /// <summary>
    /// The CRYENGINE guide for the AI, in %AppData%\CppSnippetPad\cryengine-guide\ as two levels:
    /// a folder per category (with _about.md, index.md, learned.md) holding small topic files.
    /// The AI gets Golden rules + Components every time, then the categories the question is about,
    /// and inside those only the topics that fit.
    /// </summary>
    public static class CryRules
    {
        public const string GoldenCategory = "Golden rules";
        /// <summary>Takes the place of Components when the question is about a Flow Graph node (the component template only misleads there).</summary>
        public const string FlowGraphCategory = "Flow Graph nodes";
        public const string LearnedHeader = "## Learned rules (added as we go — newest at the bottom)";

        /// <summary>Most characters of guide sent to the AI (the model only has room for so much).</summary>
        public const int MaxChars = 16000;
        /// <summary>Room for the guide when the question is only about CMakeLists.txt (one category, incl. the real file ending).</summary>
        public const int CMakeMaxChars = 24000;

        public static string Folder =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "CppSnippetPad", "cryengine-guide");

        private static string OldSingleFile =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "CppSnippetPad", "cryengine-rules.md");

        /// <summary>GUIDs that appeared in older templates — the AI tends to copy them, so the editor replaces them.</summary>
        public static readonly string[] TemplateGuids =
        {
            "8C6B9B4A-1E2F-4A7B-9C3D-5E6F7A8B9C0D",
            "1A2B3C4D-5E6F-4A1B-8C2D-3E4F5A6B7C8D",
            "1A2B3C4D-5E6F-4A1B-8C2D-3E4F5A6B7C8E",
        };

        /// <summary>
        /// The code the user sent with the last question. When an answer writes {NEW-GUID} for a component,
        /// function or GUID constant that already had a GUID there, the OLD GUID is put back: a fix must never
        /// change existing GUIDs (every entity and graph node using them would break). The one exception is a
        /// function whose parameters or return type changed (guide 4b.2): see RestoreKnownGuids.
        /// </summary>
        public static string KnownGuidSource = "";

        private const string RealGuid = @"\{[0-9A-Fa-f]{8}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{12}\}";
        private const string NewGuid = @"\{\s*NEW-GUID\s*\}";

        // (kind, pattern): group 2 = the name (function, class, constant), group 3 = the GUID
        private static (string kind, string pattern)[] GuidPatterns(string guid) => new[]
        {
            ("fn", @"(SCHEMATYC_MAKE_ENV_FUNCTION\s*\(\s*&?\s*([\w:]+)\s*,\s*"")(" + guid + @")(""_cry_guid)"),
            ("ty", @"(CTypeDesc\s*<\s*([\w:]+)\s*>(?:(?!CTypeDesc)[\s\S])*?SetGUID\s*\(\s*"")(" + guid + @")(""_cry_guid)"),
            ("co", @"(\b(\w+)\s*=\s*"")(" + guid + @")(""_cry_guid)"),
        };

        /// <summary>The AI's last answer (code blocks and EDIT FILE edits). Set by MainForm; used to see a changed declaration
        /// that sits in another file of the answer than the registration being checked.</summary>
        public static Func<string> AnswerSource;

        /// <summary>Nodes that got a NEW GUID because their parameters or return type changed (guide 4b.2). MainForm shows them.</summary>
        public static readonly HashSet<string> SignatureChanges = new(StringComparer.Ordinal);

        /// <summary>
        /// 1) A component/function/constant that already has a GUID in the user's files keeps THAT GUID,
        ///    whatever the answer wrote ({NEW-GUID}, a made-up one, or one copied from another project).
        ///    Exception (guide 4b.2): a registered function whose parameters or return type changed gets a NEW GUID,
        ///    because old graph nodes with the old pins would crash. Only when both the old and the new declaration
        ///    are found and each is unambiguous; when in doubt the old GUID is kept.
        /// 2) Every other real GUID in the answer that is not in the user's files (made up by the AI, or copied
        ///    from the library / engine code / examples) becomes {NEW-GUID}, so it gets a fresh one below.
        /// </summary>
        public static string RestoreKnownGuids(string code, string source)
        {
            if (string.IsNullOrEmpty(code)) return code;
            source ??= "";
            var known = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var (kind, pattern) in GuidPatterns(RealGuid))
                foreach (System.Text.RegularExpressions.Match m in System.Text.RegularExpressions.Regex.Matches(source, pattern))
                    known.TryAdd(kind + ":" + m.Groups[2].Value, m.Groups[3].Value);
            if (known.Count > 0)
            {
                string after = null;   // the new code: this file plus the answer without its SEARCH parts (built only when needed)
                foreach (var (kind, pattern) in GuidPatterns("(?:" + RealGuid + "|" + NewGuid + ")"))
                    code = System.Text.RegularExpressions.Regex.Replace(code, pattern,
                        m =>
                        {
                            string name = m.Groups[2].Value;
                            if (!known.TryGetValue(kind + ":" + name, out var old)) return m.Value;
                            if (kind == "fn")
                            {
                                after ??= code + "\n" + System.Text.RegularExpressions.Regex.Replace(AnswerSource?.Invoke() ?? "",
                                    @"<<<<<<< SEARCH\r?\n.*?\r?\n=======\r?\n", "", System.Text.RegularExpressions.RegexOptions.Singleline);
                                if (SignatureChanged(name, source, after))
                                {
                                    SignatureChanges.Add(name);
                                    return m.Groups[1].Value + "{NEW-GUID}" + m.Groups[4].Value;
                                }
                            }
                            return m.Groups[1].Value + old + m.Groups[4].Value;
                        },
                        System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            }

            // any other GUID literal that isn't one of the user's own: replace (it was made up or copied)
            code = System.Text.RegularExpressions.Regex.Replace(code, @"""(" + RealGuid + @")""_cry_guid",
                m => source.IndexOf(m.Groups[1].Value, StringComparison.OrdinalIgnoreCase) >= 0 || WasMade(m.Groups[1].Value) ? m.Value : @"""{NEW-GUID}""_cry_guid");
            return code;
        }

        // words that are a type on their own, so "unsigned int" keeps its "int" when the parameter name is dropped
        private static readonly HashSet<string> TypeWords = new(StringComparer.Ordinal)
        {
            "int", "float", "bool", "double", "char", "long", "short", "unsigned", "signed", "void", "auto",
            "int8", "int16", "int32", "int64", "uint8", "uint16", "uint32", "uint64", "f32", "f64", "EntityId", "string",
        };

        /// <summary>"ret(type,type)" of each declaration or definition of method `name` in the text (parameter names and defaults dropped).</summary>
        private static HashSet<string> Signatures(string text, string name)
        {
            var set = new HashSet<string>(StringComparer.Ordinal);
            if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(name)) return set;
            var rx = new System.Text.RegularExpressions.Regex(
                @"(?<ret>[\w:]+(?:\s*<[^<>;(){}]*>)?\s*[\*&]?)\s+(?:\w+::)*" + System.Text.RegularExpressions.Regex.Escape(name) +
                @"\s*\((?<args>[^()]*)\)\s*(?:const\b\s*)?(?:(?:override|final)\b\s*)*[{;]");
            foreach (System.Text.RegularExpressions.Match m in rx.Matches(text))
            {
                string ret = System.Text.RegularExpressions.Regex.Replace(m.Groups["ret"].Value, @"\s+", "");
                if (ret is "return" or "new" or "else" or "case" or "throw" or "delete") continue;   // a call, not a declaration
                var parts = new List<string>();
                foreach (var raw in m.Groups["args"].Value.Split(','))
                {
                    string p = System.Text.RegularExpressions.Regex.Replace(raw, @"=.*$", "", System.Text.RegularExpressions.RegexOptions.Singleline).Trim();
                    if (p.Length == 0 || p == "void") continue;
                    p = System.Text.RegularExpressions.Regex.Replace(p, @"\s*([\*&])\s*", " $1 ").Trim();
                    var toks = System.Text.RegularExpressions.Regex.Split(p, @"\s+").ToList();
                    if (toks.Count > 1 && System.Text.RegularExpressions.Regex.IsMatch(toks[^1], @"^[A-Za-z_]\w*$") && !TypeWords.Contains(toks[^1]))
                        toks.RemoveAt(toks.Count - 1);   // the parameter name
                    parts.Add(string.Join("", toks));
                }
                set.Add(ret + "(" + string.Join(",", parts) + ")");
            }
            return set;
        }

        /// <summary>True only when the old and the new code each have ONE clear signature for this function, and they differ.</summary>
        private static bool SignatureChanged(string fnName, string before, string after)
        {
            int cut = fnName.LastIndexOf("::", StringComparison.Ordinal);
            string name = cut >= 0 ? fnName.Substring(cut + 2) : fnName;
            var was = Signatures(before, name);
            var now = Signatures(after, name);
            return was.Count == 1 && now.Count == 1 && !was.SetEquals(now);
        }

        /// <summary>
        /// Code or a whole answer -> the text of the user's own files with those names (Components/Elevator.h + .cpp in the real game, the
        /// work folder). A component that is already there keeps its GUIDs when its file is written again. Set by MainForm.
        /// </summary>
        public static Func<string, string> GuidFiles;

        // GUIDs the app made for this answer. FillGuids runs every time the answer's files are read (Build & fix, Save files, each fix round):
        // without this, every read gave new ones, and Save after Build & fix replaced a built component's GUIDs (seen 2026-12-24, Elevator.h).
        private static readonly object MadeLock = new();
        private static readonly Dictionary<string, string> MadeFor = new(StringComparer.Ordinal);      // "ty:CElevatorComponent" -> GUID
        private static readonly HashSet<string> Made = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>A new question: its answer gets GUIDs of its own.</summary>
        public static void ForgetMadeGuids() { lock (MadeLock) { MadeFor.Clear(); Made.Clear(); } }

        private static bool WasMade(string guid) { lock (MadeLock) return Made.Contains(guid); }

        private static string MakeGuid()
        {
            string g = "{" + Guid.NewGuid().ToString().ToUpperInvariant() + "}";
            lock (MadeLock) Made.Add(g);
            return g;
        }

        /// <summary>{NEW-GUID} of a component, signal or Class::Function that already got one in this answer: the same one again.</summary>
        private static string ReuseMadeGuids(string code)
        {
            var used = new HashSet<string>(StringComparer.OrdinalIgnoreCase);      // never the same GUID twice in one text
            foreach (System.Text.RegularExpressions.Match m in System.Text.RegularExpressions.Regex.Matches(code, RealGuid)) used.Add(m.Value);
            foreach (var (kind, pattern) in GuidPatterns(NewGuid))
            {
                if (kind == "co") continue;      // a constant's name (kGuid) says too little: two files can both have one
                code = System.Text.RegularExpressions.Regex.Replace(code, pattern, m =>
                {
                    string name = m.Groups[2].Value, key = kind + ":" + name;
                    if (kind == "fn" && !name.Contains("::")) return m.Value;      // &Run can be in two files as well
                    string g;
                    lock (MadeLock) MadeFor.TryGetValue(key, out g);
                    if (g != null && used.Contains(g)) return m.Value;
                    if (g == null) { g = MakeGuid(); lock (MadeLock) MadeFor[key] = g; }
                    used.Add(g);
                    return m.Groups[1].Value + g + m.Groups[4].Value;
                }, System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            }
            return code;
        }

        /// <summary>Replaces {NEW-GUID} placeholders and copied template GUIDs with fresh unique GUIDs.</summary>
        public static string FillGuids(string code)
        {
            if (string.IsNullOrEmpty(code)) return code;
            string source = KnownGuidSource ?? "";
            try { source += "\n" + (GuidFiles?.Invoke(code) ?? ""); } catch { }   // a file that can't be read: go on without it
            code = RestoreKnownGuids(code, source);   // fixes keep the user's existing GUIDs
            code = ReuseMadeGuids(code);              // and the same answer keeps the GUIDs it got the first time
            code = System.Text.RegularExpressions.Regex.Replace(code, @"\{\s*NEW-GUID\s*\}", _ => MakeGuid(),
                System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            foreach (var g in TemplateGuids)
                code = System.Text.RegularExpressions.Regex.Replace(code, System.Text.RegularExpressions.Regex.Escape(g),
                    _ => Guid.NewGuid().ToString().ToUpperInvariant(), System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            return code;
        }

        // =========================================================
        //  The guide on disk (two levels):
        //    cryengine-guide\index.md                  categories (made by the app)
        //    cryengine-guide\Physics\_about.md          the category's about / keywords (and the built-in version)
        //    cryengine-guide\Physics\index.md           its topics (made by the app)
        //    cryengine-guide\Physics\20 Impulse and velocity.md   one topic: about / keywords / always, then the text
        //    cryengine-guide\Physics\learned.md         rules taught with "Teach AI a rule..."
        //  Picking: the categories the question is about, then only the topics inside them that fit.
        // =========================================================
        public sealed class Topic
        {
            public string Category = "", Title = "", File = "", About = "", Body = "";
            public string[] Keys = Array.Empty<string>();
            public bool Always;
            public int Order;
        }

        private const string LearnedFile = "learned.md";
        private const string AboutFile = "_about.md";
        private const string IndexFile = "index.md";

        public static string CategoryFolder(string category) => Path.Combine(Folder, SafeName(category));

        /// <summary>The file "Teach AI a rule..." adds to for a category.</summary>
        public static string FileFor(string category) => Path.Combine(CategoryFolder(category), LearnedFile);

        private static string SafeName(string category)
        {
            var bad = Path.GetInvalidFileNameChars();
            var clean = new string((category ?? "").Trim().Select(c => bad.Contains(c) ? '-' : c).ToArray());
            return clean.Length == 0 ? "General" : clean;
        }

        /// <summary>Stable number for a text: when a built-in category's text changes, its topic files are written again.</summary>
        private static string Version(string text)
        {
            uint h = 2166136261;
            foreach (char c in text) { h ^= c; h *= 16777619; }
            return h.ToString("x8");
        }

        // ---------------------------------------------------------
        //  built-in categories -> topics (split at "### " headings; the lines right under a heading
        //  starting with about: / keywords: / always: describe the topic)
        // ---------------------------------------------------------
        private static List<Topic> BuiltInTopics(string category)
        {
            var list = new List<Topic>();
            string text = Defaults[category].Replace("\r\n", "\n");
            var parts = System.Text.RegularExpressions.Regex.Split(text, @"(?m)^(?=### )");
            int order = 0;
            foreach (var part in parts)
            {
                if (part.Trim().Length == 0) continue;
                var t = new Topic { Category = category, Order = order };
                var lines = part.Split('\n').ToList();
                if (lines[0].StartsWith("### "))
                {
                    t.Title = lines[0].Substring(4).Trim();
                    lines.RemoveAt(0);
                }
                else t.Title = "Overview";     // the text before the first ### (the category's own short rules)
                while (lines.Count > 0)
                {
                    var m = System.Text.RegularExpressions.Regex.Match(lines[0], @"^(about|keywords|always)\s*:\s*(.*)$", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                    if (!m.Success) break;
                    string key = m.Groups[1].Value.ToLowerInvariant(), val = m.Groups[2].Value.Trim();
                    if (key == "about") t.About = val;
                    else if (key == "keywords") t.Keys = SplitKeys(val);
                    else t.Always = val.StartsWith("y", StringComparison.OrdinalIgnoreCase);
                    lines.RemoveAt(0);
                }
                if (t.Keys.Length == 0) t.Always = true;     // no keywords = goes whenever its category goes
                t.Body = (t.Title == "Overview" ? "" : "### " + t.Title + "\n") + string.Join("\n", lines).Trim('\n') + "\n";
                t.File = $"{order * 10:00} {FileTitle(t.Title)}.md";
                list.Add(t);
                order++;
            }
            return list;
        }

        private static string FileTitle(string title)
        {
            string t = System.Text.RegularExpressions.Regex.Replace(title, @"\s*\(.*$", "");      // drop "(…)" tails
            t = System.Text.RegularExpressions.Regex.Replace(t, @"[^\w \-]", " ").Trim();
            t = System.Text.RegularExpressions.Regex.Replace(t, @"\s+", " ");
            if (t.Length > 50) t = t.Substring(0, 50).Trim();
            return t.Length == 0 ? "Topic" : t;
        }

        private static string[] SplitKeys(string s) =>
            s.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries).Select(k => k.Trim().ToLowerInvariant()).Where(k => k.Length > 0).ToArray();

        private static string TopicFileText(Topic t) =>
            "about: " + t.About + "\n" +
            "keywords: " + string.Join(", ", t.Keys) + "\n" +
            "always: " + (t.Always ? "yes" : "no") + "\n" +
            "---\n" + t.Body;

        private static Topic ReadTopic(string category, string path)
        {
            string text = File.ReadAllText(path).Replace("\r\n", "\n");
            var t = new Topic { Category = category, File = Path.GetFileName(path) };
            string name = Path.GetFileNameWithoutExtension(path);
            var om = System.Text.RegularExpressions.Regex.Match(name, @"^(\d+)\s+(.*)$");
            t.Order = om.Success ? int.Parse(om.Groups[1].Value) : 999;
            t.Title = om.Success ? om.Groups[2].Value : name;
            int sep = text.IndexOf("\n---\n", StringComparison.Ordinal);
            string head = sep >= 0 ? text.Substring(0, sep) : "";
            t.Body = sep >= 0 ? text.Substring(sep + 5) : text;
            bool hasAlways = false;
            foreach (var line in head.Split('\n'))
            {
                var m = System.Text.RegularExpressions.Regex.Match(line, @"^(about|keywords|always)\s*:\s*(.*)$", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                if (!m.Success) continue;
                string key = m.Groups[1].Value.ToLowerInvariant(), val = m.Groups[2].Value.Trim();
                if (key == "about") t.About = val;
                else if (key == "keywords") t.Keys = SplitKeys(val);
                else { t.Always = val.StartsWith("y", StringComparison.OrdinalIgnoreCase); hasAlways = true; }
            }
            if (!hasAlways && t.Keys.Length == 0) t.Always = true;
            return t;
        }

        // ---------------------------------------------------------
        //  Setup / migration
        // ---------------------------------------------------------
        private static bool _ensured;
        private static DateTime _ensuredAt;

        /// <summary>
        /// Makes the folders: built-in categories (written again when the app has a newer version; learned rules and your own
        /// topic files are kept), the old one-file-per-category guide moved into folders (backup kept), and the index files.
        /// </summary>
        public static void EnsureFolder()
        {
            // cheap to call often: the full pass runs at most every 10 seconds
            if (_ensured && (DateTime.Now - _ensuredAt).TotalSeconds < 10 && Directory.Exists(Folder)) return;
            _ensured = true; _ensuredAt = DateTime.Now;
            try
            {
                Directory.CreateDirectory(Folder);
                MigrateOldFile();
                MigrateFlatFiles();
                RetireOldBuiltIns();
                foreach (var cat in Defaults.Keys) WriteBuiltIn(cat);
                WriteIndexes();
            }
            catch { /* the guide is a help, never a reason to fail */ }
        }

        private static void WriteBuiltIn(string category)
        {
            string dir = CategoryFolder(category);
            string aboutPath = Path.Combine(dir, AboutFile);
            string version = Version(Defaults[category]);
            if (File.Exists(aboutPath) && File.ReadAllText(aboutPath).Contains("version: " + version)) return;   // up to date

            var topics = BuiltInTopics(category);
            Directory.CreateDirectory(dir);
            // an older built-in version: back it up, remove only the files the app wrote before (yours stay)
            if (File.Exists(aboutPath))
            {
                string old = File.ReadAllText(aboutPath);
                var m = System.Text.RegularExpressions.Regex.Match(old, @"(?m)^builtin-files:\s*(.*)$");
                string bak = dir + ".bak";
                try { if (Directory.Exists(bak)) Directory.Delete(bak, true); CopyDir(dir, bak); } catch { }
                if (m.Success)
                    foreach (var f in m.Groups[1].Value.Split('|', StringSplitOptions.RemoveEmptyEntries))
                        try { File.Delete(Path.Combine(dir, f.Trim())); } catch { }
            }
            foreach (var t in topics) File.WriteAllText(Path.Combine(dir, t.File), TopicFileText(t));
            if (!File.Exists(Path.Combine(dir, LearnedFile))) File.WriteAllText(Path.Combine(dir, LearnedFile), LearnedHeader + "\n");
            Keywords.TryGetValue(category, out var keys);
            string about = Defaults[category].Split('\n')[0].TrimStart('#', ' ').Trim();
            File.WriteAllText(aboutPath,
                "about: " + about + "\n" +
                "keywords: " + string.Join(", ", keys ?? Array.Empty<string>()) + "\n" +
                "version: " + version + "\n" +
                "builtin-files: " + string.Join("|", topics.Select(t => t.File)) + "\n" +
                "(Built-in category: the app rewrites its numbered topic files when it has a newer version - a copy goes to the .bak folder.\n" +
                " Your own topic files and learned.md are always kept. Change about/keywords of your own categories freely.)\n");
        }

        /// <summary>
        /// Built-in categories the app renamed ("Global nodes" became "svfire API": a name with "nodes" in it was sent with
        /// every question that said "node"). The old folder becomes name.bak, unless you put your own topic files or
        /// learned rules in it: then it stays as your own category.
        /// </summary>
        private static readonly string[] RetiredBuiltIns = { "Global nodes" };

        private static void RetireOldBuiltIns()
        {
            foreach (var cat in RetiredBuiltIns)
            {
                try
                {
                    string dir = CategoryFolder(cat), aboutPath = Path.Combine(dir, AboutFile);
                    if (!Directory.Exists(dir) || !File.Exists(aboutPath)) continue;
                    var m = System.Text.RegularExpressions.Regex.Match(File.ReadAllText(aboutPath), @"(?m)^builtin-files:\s*(.*)$");
                    if (!m.Success) continue;   // not written by the app
                    var appFiles = new HashSet<string>(m.Groups[1].Value.Split('|', StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()),
                                                       StringComparer.OrdinalIgnoreCase) { AboutFile, LearnedFile, IndexFile };
                    if (Directory.GetFiles(dir).Any(f => !appFiles.Contains(Path.GetFileName(f)))) continue;   // your own topic files
                    string learned = Path.Combine(dir, LearnedFile);
                    if (File.Exists(learned))
                    {
                        string text = File.ReadAllText(learned).Replace("\r\n", "\n");
                        int h = text.IndexOf(LearnedHeader, StringComparison.Ordinal);
                        if (SplitEntries(h >= 0 ? text.Substring(h + LearnedHeader.Length) : text).Count > 0) continue;   // your learned rules
                    }
                    string bak = dir + ".bak";
                    if (Directory.Exists(bak)) Directory.Delete(bak, true);
                    Directory.Move(dir, bak);
                }
                catch { /* the guide is a help, never a reason to fail */ }
            }
        }

        private static void CopyDir(string from, string to)
        {
            Directory.CreateDirectory(to);
            foreach (var f in Directory.GetFiles(from)) File.Copy(f, Path.Combine(to, Path.GetFileName(f)), true);
        }

        /// <summary>The earlier guide was one .md per category in the guide folder: move each into a category folder.</summary>
        private static void MigrateFlatFiles()
        {
            var flat = Directory.GetFiles(Folder, "*.md").Where(f => !Path.GetFileName(f).Equals(IndexFile, StringComparison.OrdinalIgnoreCase)).ToList();
            if (flat.Count == 0) return;
            string backup = Folder + ".bak-before-topics";
            if (!Directory.Exists(backup)) CopyDir(Folder, backup);
            foreach (var f in flat)
            {
                string cat = Path.GetFileNameWithoutExtension(f);
                string text = File.ReadAllText(f).Replace("\r\n", "\n");
                int h = text.IndexOf(LearnedHeader, StringComparison.Ordinal);
                string top = h >= 0 ? text.Substring(0, h) : text;
                string learned = h >= 0 ? text.Substring(h + LearnedHeader.Length).Trim('\n') : "";
                string dir = CategoryFolder(cat);
                Directory.CreateDirectory(dir);
                string lf = Path.Combine(dir, LearnedFile);
                if (!File.Exists(lf)) File.WriteAllText(lf, LearnedHeader + "\n");
                if (learned.Trim().Length > 0) File.AppendAllText(lf, learned + "\n");
                if (!Defaults.ContainsKey(cat))
                {
                    // your own category: its text becomes one topic that always goes with it
                    File.WriteAllText(Path.Combine(dir, "10 Main.md"), "about: " + cat + "\nkeywords: \nalways: yes\n---\n" + top.TrimEnd() + "\n");
                    File.WriteAllText(Path.Combine(dir, AboutFile), "about: " + cat + "\nkeywords: " + string.Join(", ", Words(cat)) + "\n");
                }
                File.Delete(f);   // a copy is in the backup folder
            }
        }

        /// <summary>The first version kept everything in one cryengine-rules.md. Move its learned rules to "Golden rules".</summary>
        private static void MigrateOldFile()
        {
            try
            {
                if (!File.Exists(OldSingleFile)) return;
                string old = File.ReadAllText(OldSingleFile);
                int h = old.IndexOf("## Learned rules", StringComparison.Ordinal);
                if (h >= 0)
                {
                    int nl = old.IndexOf('\n', h);
                    string learned = nl < 0 ? "" : old.Substring(nl + 1).Trim();
                    if (learned.Length > 0)
                    {
                        Directory.CreateDirectory(CategoryFolder(GoldenCategory));
                        string lf = FileFor(GoldenCategory);
                        if (!File.Exists(lf)) File.WriteAllText(lf, LearnedHeader + "\n");
                        File.AppendAllText(lf, learned + "\n");
                    }
                }
                File.Move(OldSingleFile, OldSingleFile + ".old", true);
            }
            catch { /* not important */ }
        }

        /// <summary>The two kinds of index files: one for all categories, one per category for its topics (only rewritten when they change).</summary>
        private static void WriteIndexes()
        {
            var top = new System.Text.StringBuilder("# CRYENGINE guide - categories (made by the app; edit the _about.md / topic files instead)\n\n");
            foreach (var cat in Categories(false))
            {
                var (about, keys) = ReadAbout(cat);
                var topics = TopicsOf(cat);
                top.Append("- **").Append(cat).Append("**: ").Append(about);
                if (keys.Length > 0) top.Append("  _(").Append(string.Join(", ", keys)).Append(")_");
                top.Append("\n  topics: ").Append(string.Join(", ", topics.Select(t => t.Title))).Append('\n');

                var ci = new System.Text.StringBuilder("# " + cat + " - topics (made by the app)\n\n");
                foreach (var t in topics)
                    ci.Append("- **").Append(t.Title).Append("**").Append(t.Always ? " (always)" : "").Append(": ").Append(t.About)
                      .Append(t.Keys.Length > 0 ? "  _(" + string.Join(", ", t.Keys) + ")_" : "").Append("  [").Append(t.File).Append("]\n");
                WriteIfChanged(Path.Combine(CategoryFolder(cat), IndexFile), ci.ToString());
            }
            WriteIfChanged(Path.Combine(Folder, IndexFile), top.ToString());
        }

        private static void WriteIfChanged(string path, string text)
        {
            try { if (!File.Exists(path) || File.ReadAllText(path) != text) File.WriteAllText(path, text); } catch { }
        }

        private static (string about, string[] keys) ReadAbout(string category)
        {
            string about = category;
            var keys = new List<string>();
            try
            {
                string f = Path.Combine(CategoryFolder(category), AboutFile);
                if (File.Exists(f))
                    foreach (var line in File.ReadAllLines(f))
                    {
                        if (line.StartsWith("about:", StringComparison.OrdinalIgnoreCase)) about = line.Substring(6).Trim();
                        else if (line.StartsWith("keywords:", StringComparison.OrdinalIgnoreCase)) keys.AddRange(SplitKeys(line.Substring(9)));
                    }
            }
            catch { }
            if (Keywords.TryGetValue(category, out var builtIn)) keys.AddRange(builtIn);
            return (about, keys.Distinct().ToArray());
        }

        /// <summary>The topic files of a category, in order (learned.md, _about.md and index.md are not topics).</summary>
        public static List<Topic> TopicsOf(string category)
        {
            var list = new List<Topic>();
            try
            {
                string dir = CategoryFolder(category);
                if (!Directory.Exists(dir)) return list;
                foreach (var f in Directory.GetFiles(dir, "*.md"))
                {
                    string n = Path.GetFileName(f);
                    if (n.Equals(LearnedFile, StringComparison.OrdinalIgnoreCase) || n.Equals(AboutFile, StringComparison.OrdinalIgnoreCase) ||
                        n.Equals(IndexFile, StringComparison.OrdinalIgnoreCase)) continue;
                    try { list.Add(ReadTopic(category, f)); } catch { }
                }
            }
            catch { }
            return list.OrderBy(t => t.Order).ThenBy(t => t.Title, StringComparer.OrdinalIgnoreCase).ToList();
        }

        public static List<string> Categories() => Categories(true);

        private static List<string> Categories(bool ensure)
        {
            try
            {
                if (ensure) EnsureFolder();
                var list = Directory.GetDirectories(Folder).Select(Path.GetFileName)
                                    .Where(d => !d.EndsWith(".bak", StringComparison.OrdinalIgnoreCase)).ToList();
                list.Sort(StringComparer.OrdinalIgnoreCase);
                if (list.Remove(GoldenCategory)) list.Insert(0, GoldenCategory);
                return list;
            }
            catch
            {
                return new List<string> { GoldenCategory };
            }
        }

        // =========================================================
        //  Building the guide for one question
        // =========================================================
        /// <summary>
        /// Fixed step order the guide is sent in. Small models (Qwen 7B) follow the guide much better
        /// when it always comes in the same build order. Categories not listed here go just before CMake.
        /// </summary>
        public static readonly string[] StepOrder =
        {
            GoldenCategory, FlowGraphCategory, "Components", "svfire API", "Schematyc types", "Entity events", "Built-in components", "Lights", "Physics", "Finding entities",
            "Transform and math", "Time", "Characters and animation", "Audio", "Debug draw", "Strings and containers", "Editor plugins", "Materials", "CMake",
        };

        private static int StepIndex(string cat)
        {
            int i = Array.FindIndex(StepOrder, o => string.Equals(o, cat, StringComparison.OrdinalIgnoreCase));
            if (i >= 0) return i;
            return StepOrder.Length - 1;   // unknown (user-made) categories: before CMake (ties sorted by name)
        }

        /// <summary>Categories that always go (when CRYENGINE mode is on). For a Sandbox editor plugin question that is the
        /// Editor plugins part instead of Components: the component template is no use for a plugin, and with it the
        /// plugin part (about 10K) never fit, so the AI answered "I couldn't find this".</summary>
        private static bool IsCore(string cat, bool editorPlugin, bool flowGraph = false) =>
            cat == GoldenCategory || cat == (flowGraph ? FlowGraphCategory : editorPlugin ? "Editor plugins" : "Components");

        /// <summary>
        /// True when the question is about a Flow Graph node (FlowNode, flow graph, ports, CFlowBaseNode ...). Then the Flow Graph
        /// part goes instead of Components: with the component template the AI answered Flow Graph questions with Schematyc types.
        /// Decided on the typed question, or on code that is plainly a flow node (CFlowBaseNode / REGISTER_FLOW_NODE / GetPortString).
        /// </summary>
        public static bool IsFlowGraphQuestion(string question, string code = null)
        {
            string q = question ?? "";
            if (System.Text.RegularExpressions.Regex.IsMatch(q,
                    @"\bflow\s*(graph|nodes?)\b|\bflownodes?\b|\bfg\s+nodes?\b|\bCFlowBaseNode\b|\bREGISTER_FLOW_NODE\b|\bGetPort(String|Int|Float|Bool|Vec3|EntityId)\b|\bActivateOutput\b|\b(Input|Output)PortConfig\w*|\bSActivationInfo\b|\beFE_\w+",
                    System.Text.RegularExpressions.RegexOptions.IgnoreCase))
                return true;
            return code != null && System.Text.RegularExpressions.Regex.IsMatch(code, @"\bCFlowBaseNode\s*<|\bREGISTER_FLOW_NODE\s*\(|\bGetPortString\s*\(");
        }

        /// <summary>
        /// True when the question is about a Sandbox editor plugin (a Tools menu tool, "engine plugin"), not game code.
        /// A bare "plugin" counts only when the question doesn't also talk about components, nodes or entities.
        /// </summary>
        public static bool IsEditorPluginQuestion(string question)
        {
            string q = (question ?? "").ToLowerInvariant();
            if (System.Text.RegularExpressions.Regex.IsMatch(q,
                    @"\b(editor|sandbox|engine|tool|tools)\s+plugins?\b|\bsandbox\b|\btools menu\b|\b(dockable|view)\s*pane\b|\beditorsimple\w*"))
                return true;
            return System.Text.RegularExpressions.Regex.IsMatch(q, @"\bplugins?\b")
                && !System.Text.RegularExpressions.Regex.IsMatch(q, @"\b(components?|schematyc|nodes?|entity|entities|game\s*plugin|gametoken\w*)\b");
        }

        /// <summary>A category or topic is sent when it scores at least this (one keyword = 6, a word of its name = 10).</summary>
        public const int MinScore = 6;

        private static int Score(string name, string about, string[] keys, string body, HashSet<string> words)
        {
            if (words.Count == 0) return 0;
            string n = name.ToLowerInvariant(), a = (about ?? "").ToLowerInvariant(), b = (body ?? "").ToLowerInvariant();
            int score = 0;
            foreach (var w in words)
            {
                if (n.Contains(w)) score += 10;
                if (keys.Any(k => k == w || Stem(k) == Stem(w))) score += 6;
                if (a.Contains(w)) score += 2;
                if (b.Length > 0 && b.Contains(w)) score += 1;
            }
            return score;
        }

        /// <summary>"pushes" / "pushed" / "pushing" -> "push", so keywords match other forms of the word (but "players" is not "play").</summary>
        private static string Stem(string x)
        {
            foreach (var suf in new[] { "ing", "ed", "es", "s" })
                if (x.Length > suf.Length + 2 && x.EndsWith(suf, StringComparison.Ordinal)) return x.Substring(0, x.Length - suf.Length);
            return x;
        }

        /// <summary>What was picked for the last question (shown by "Show what the AI reads").</summary>
        public static string LastPickNote { get; private set; } = "";

        /// <summary>
        /// The guide as sent to the AI: Golden rules + Components always; other categories when the question is about them;
        /// inside each category only the topics that fit (plus the ones marked always). Sent in StepOrder.
        /// </summary>
        /// <param name="onlyCategory">set (e.g. "CMake"): send ONLY that category, with its matching topics and learned rules,
        /// and nothing else (no Golden rules / Components: a CMakeLists question isn't C++). Room: CMakeMaxChars.</param>
        public static string Load(string question, string onlyCategory = null, string shownQuestion = null)
        {
            EnsureFolder();
            var words = Words(question);
            // decided on the typed question only: attached code is full of "component" words
            // typed question only: "Send all open tabs" puts every open file in the prompt, and one open flow node file
            // must not turn every question into a Flow Graph one (Golden rule 9 covers code-only cases)
            bool flowGraph = onlyCategory == null && IsFlowGraphQuestion(shownQuestion ?? question);
            bool editorPlugin = onlyCategory == null && !flowGraph && IsEditorPluginQuestion(shownQuestion ?? question);
            // a Flow Graph question gets the Components part only when it really talks about a component too
            bool fgWantsComponents = flowGraph && System.Text.RegularExpressions.Regex.IsMatch(shownQuestion ?? question ?? "", @"\bcomponents?\b",
                                                                                             System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            var picked = new List<(string cat, string text)>();
            var notSent = new List<string>();
            var pickNote = new System.Text.StringBuilder();

            // 1) categories, best first
            var cats = Categories(false).Where(c => onlyCategory == null || c.Equals(onlyCategory, StringComparison.OrdinalIgnoreCase)).Select(c =>
            {
                var (about, keys) = ReadAbout(c);
                var topics = TopicsOf(c);
                var allKeys = keys.Concat(topics.SelectMany(t => t.Keys)).Distinct().ToArray();
                int score = onlyCategory != null || IsCore(c, editorPlugin, flowGraph) ? int.MaxValue
                          : flowGraph && c == "Components" && !fgWantsComponents ? 0
                          : !flowGraph && c == FlowGraphCategory ? 0       // only for Flow Graph questions
                          : Score(c, about, allKeys, "", words);
                return (cat: c, topics, score);
            }).OrderByDescending(x => x.score).ToList();

            const string title = "# CRYENGINE 5.7 GUIDE (follow these steps in order)\n\n";
            int used = title.Length + 200;
            foreach (var (cat, topics, score) in cats)
            {
                if (score < MinScore) { notSent.Add(cat); continue; }

                // 2) topics inside the category
                var chosen = topics.Where(t => t.Always || Score(t.Title, t.About, t.Keys, t.Body, words) >= MinScore).ToList();
                if (chosen.Count == 0 && topics.Count > 0)
                    chosen.Add(topics.OrderByDescending(t => Score(t.Title, t.About, t.Keys, t.Body, words)).First());
                var left = topics.Except(chosen).Select(t => t.Title).ToList();

                string learned = "";
                try { if (File.Exists(FileFor(cat))) learned = File.ReadAllText(FileFor(cat)).Replace("\r\n", "\n"); } catch { }
                var body = new System.Text.StringBuilder();
                foreach (var t in chosen.OrderBy(t => t.Order)) body.Append(t.Body.TrimEnd()).Append("\n\n");
                if (left.Count > 0) body.Append("(Other ").Append(cat).Append(" topics, not needed here: ").Append(string.Join(", ", left)).Append(")\n");
                int lh = learned.IndexOf(LearnedHeader, StringComparison.Ordinal);
                if (lh >= 0 && SplitEntries(learned.Substring(lh + LearnedHeader.Length)).Count > 0) body.Append(learned.Substring(lh));

                string text = Fit(body.ToString(), (onlyCategory != null ? CMakeMaxChars : MaxChars) - used - 40);
                if (text == null) { notSent.Add(cat + " (no room)"); continue; }
                picked.Add((cat, text));
                used += text.Length + cat.Length + 40;
                pickNote.Append(cat).Append(": ").Append(string.Join(", ", chosen.Select(t => t.Title))).Append('\n');
            }
            LastPickNote = pickNote.ToString();

            // 3) send: always in the fixed step order
            var sb = new System.Text.StringBuilder(title);
            int n = 0;
            foreach (var f in picked.OrderBy(c => c.cat == "CMake" ? int.MaxValue : StepIndex(c.cat)).ThenBy(c => c.cat, StringComparer.OrdinalIgnoreCase))
                sb.Append("# Part ").Append(n++).Append(": ").Append(f.cat).Append("\n").Append(f.text.TrimEnd()).Append("\n\n");
            if (notSent.Count > 0)
                sb.Append("(Other guide categories, not sent for this question: ").Append(string.Join(", ", notSent)).Append(")\n");
            return sb.ToString();
        }

        /// <summary>The step list for a question about CMakeLists.txt (instead of the C++ one).</summary>
        public static string CMakeChecklist(bool checkerFoundNothing) =>
            "Before you answer, follow these steps in order:\n" +
            "1. This question is about CMakeLists.txt, NOT C++ code. Use only the CMake part of the guide.\n" +
            "2. First check if the file is damaged (topic \"Fixing a broken CMakeLists\"): does it end with #BEGIN-CUSTOM ... #END-CUSTOM?\n" +
            "   Is the Opus list complete (ends with mlp_data.c)? Are target_compile_definitions(svopus ... USE_ALLOCA ...) and the\n" +
            "   celt / silk / silk/float include folders there? Is any file listed twice?\n" +
            "3. Only report a mistake you can QUOTE from the file, with its line number. Never change the setup lines at the top or the engine path.\n" +
            "4. Damaged ending (cut off, made up, wrong svopus settings): fix it with ONE end edit. FROM = the file's line\n" +
            "   \"# Opus 1.5.2 ...\" (copied from my file), then the REAL ENDING from the guide, copied exactly, down to #END-CUSTOM:\n" +
            "   EDIT FILE: CMakeLists.txt\n" +
            "   ```cmake\n" +
            "   <<<<<<< FROM\n" +
            "   # Opus 1.5.2 (voice codec for Simple Voice), a static library built here with\n" +
            "   =======\n" +
            "   (the real ending from the guide, every line, down to #END-CUSTOM)\n" +
            "   >>>>>>> TO END\n" +
            "   ```\n" +
            "   The app replaces everything from that line to the end, but only if your ending is exactly the real one.\n" +
            "   Adding/removing file lines in add_sources: normal SEARCH/REPLACE edits.\n" +
            (checkerFoundNothing
                ? "5. The app's own checker found NO syntax mistakes in this file. If steps 2-3 find nothing either, say the file looks fine and ask me for the first red CMake Error / Visual Studio error line. Don't invent changes.\n"
                : "5. Fix the mistakes the app's checker found (listed below) first.\n");

        /// <summary>
        /// A short step list put right AFTER the question (small models follow what is closest to the end best).
        /// Only adds the component steps when the question looks like it wants new code.
        /// </summary>
        /// <param name="existing">true when the user's EXISTING files were sent: changes go as EDIT FILE edits, not whole files.</param>
        public static string Checklist(string question, bool existing = false)
        {
            string q = (question ?? "").ToLowerInvariant();
            // whole words only ("cmakelist" is not "make")
            bool flowGraph = IsFlowGraphQuestion(question);
            bool editorPlugin = !flowGraph && IsEditorPluginQuestion(question);
            // an editor plugin / a flow node is not a component: their own steps come below
            bool wantsCode = !editorPlugin && !flowGraph && System.Text.RegularExpressions.Regex.IsMatch(q, @"\b(components?|class|create|make|write|build|add|new|light|schematyc|nodes?)\b");

            var sb = new System.Text.StringBuilder("Before you answer, follow these steps in order:\n");
            int n = 1;
            sb.Append(n++).Append(". Which system is this: Flow Graph node, Schematyc component, or plain C++? (Golden rule 9.) A Flow Graph question gets NO Schematyc types (CSharedString, BindInput) and not the component template.\n");
            sb.Append(n++).Append(". Use only CRYENGINE 5.7 types and functions from the guide or the REAL CRYENGINE CODE part.\n");
            sb.Append(n++).Append(". Do not guess or make up a function. ONLY when nothing in the guide or the real code covers the question, answer with just: \"I couldn't find this in the 5.7 code.\" If you DID find it, never write that sentence.\n");
            if (wantsCode && existing)
            {
                sb.Append(n++).Append(". My files are EXISTING: change them with EDIT FILE edits (SEARCH/REPLACE, lines copied exactly from my file), never as whole files.\n");
                sb.Append(n++).Append(". Keep every GUID, name and line you don't need to change. {NEW-GUID} only for a new node or class, or a node whose parameters or return type you change.\n");
                sb.Append(n++).Append(". There is no Update(). Ask for Cry::Entity::EEvent::Update only if it must run every frame; Set nodes need Reset to put values back (STEP 4c).\n");
                sb.Append(n++).Append(". A NEW setting you add gets an AddMember property AND a Set node (guide STEP 4c). Do NOT add an Enabled property or Set nodes " +
                                      "to settings that are already in my file unless I ask: my existing properties stay exactly as they are.\n");
            }
            else if (wantsCode)
            {
                sb.Append(n++).Append(". Write the .h code block first (starts with // Name.h).\n");
                sb.Append(n++).Append(". There is no Update(). Ask for Cry::Entity::EEvent::Update only if it must run every frame; Set nodes need Reset to put values back (STEP 4c).\n");
                sb.Append(n++).Append(". Then write the .cpp code block (starts with // Name.cpp and #include \"StdAfx.h\").\n");
                sb.Append(n++).Append(". The .cpp ends with CRY_STATIC_AUTO_REGISTER_FUNCTION(&RegisterName);\n");
                sb.Append(n++).Append(". Write {NEW-GUID} for every GUID.\n");
                sb.Append(n++).Append(". Every setting is an AddMember property AND has a Set<Name> node (starting with m_tuning.Remember(m_name);) registered in the .cpp with BindInput(1, ...) (guide STEP 4c).\n");
                sb.Append(n++).Append(". Every component has bool m_bEnabled = true (first property, \"Enabled\") + a SetEnabled(bool) node; the update code returns early when it is false.\n");
            }
            if (flowGraph)
            {
                sb.Append(n++).Append(". This is a Flow Graph node: use the Flow Graph nodes part only (CFlowBaseNode, ports, GetPort..., ActivateOutput, REGISTER_FLOW_NODE). No Schematyc types.\n");
                sb.Append(n++).Append(". Text from a port: const string s = GetPortString(pActInfo, port); (a copy). Never keep a const char* from .c_str(), never compare a const char* with \"\".\n");
                sb.Append(n++).Append(". Member variables only in an eNCT_Instanced node (with Clone); port enums in the same order as the port arrays, starting at 0.\n");
                if (existing)
                    sb.Append(n++).Append(". My files are EXISTING: change them with EDIT FILE edits (SEARCH/REPLACE, lines copied exactly from my file), never as whole files.\n");
            }
            if (q.Contains("plugin") || q.Contains("folder") || q.Contains("save"))
                sb.Append(n++).Append(". If you write files for a plugin or a folder, the FIRST line of your answer (before any code) is FOLDER: <name>." +
                    " New editor plugin: FOLDER: EditorSimpleName (the same name goes in CMakeLists.txt and in Name_EXPORTS)." +
                    " Game code: FOLDER: game/Components. Every code block starts with // FileName.ext (CMakeLists.txt starts with # CMakeLists.txt)\n");
            if (editorPlugin || q.Contains("editor") || q.Contains("pane"))
            {
                sb.Append(n++).Append(". Editor plugin: write all 7 files from the File definitions in the Editor plugins part (CMakeLists.txt, StdAfx.h, StdAfx.cpp, Plugin.h, Plugin.cpp, the pane .h and .cpp).\n");
                sb.Append(n++).Append(". Use the Standard tool pane layout for anything the question doesn't say. Don't ask, just build it.\n");
                sb.Append(n++).Append(". Everything the buttons share is a member of the pane class (m_...), never a local variable in the constructor. Lambdas capture [this] only.\n");
                sb.Append(n++).Append(". No Q_OBJECT, no slots. Copy the pane .h and the OnConvert / StartNext / OnProcessFinished queue from the guide, then fill in the tool's own work. Log with appendPlainText; on failure log readAll().\n");
            }
            sb.Append(n++).Append(". Check your answer against the Golden rules, then answer short and simple.");
            return sb.ToString();
        }

        /// <summary>Words that make a built-in part relevant (besides its name and text).</summary>
        public static readonly Dictionary<string, string[]> Keywords = new(StringComparer.OrdinalIgnoreCase)
        {
            ["Physics"] = new[] { "physics", "physical", "impulse", "force", "push", "pull", "velocity", "speed", "gravity", "lift", "launch", "jump",
                                  "throw", "mass", "rigid", "rigidbody", "bounce", "knock", "fly", "float", "damping", "wind", "explosion" },
            ["Finding entities"] = new[] { "find", "nearby", "near", "around", "radius", "area", "zone", "inside", "trigger", "proximity", "box",
                                           "closest", "nearest", "detect", "enemies", "players", "player", "query", "lift", "range" },
            ["Transform and math"] = new[] { "position", "rotate", "rotation", "move", "moving", "direction", "forward", "angle", "distance", "follow",
                                             "spin", "orbit", "matrix", "quat", "vector", "vec3", "lerp", "offset", "look", "turn", "up" },
            ["Entity events"] = new[] { "event", "events", "update", "frame", "collision", "collide", "hit", "reset", "gameplay", "start", "enter", "leave", "processevent" },
            ["Characters and animation"] = new[] { "animation", "animate", "character", "skeleton", "joint", "bone", "attachment", "mannequin", "anim", "play", "walk", "run" },
            ["Audio"] = new[] { "audio", "sound", "sounds", "music", "play", "trigger", "volume", "noise" },
            ["Debug draw"] = new[] { "debug", "draw", "show", "visualize", "gizmo", "line", "sphere", "label", "helper" },
            ["Time"] = new[] { "time", "timer", "delay", "seconds", "every", "after", "wait", "cooldown", "duration", "countdown" },
            ["Schematyc types"] = new[] { "property", "properties", "pin", "pins", "schematyc", "setting", "settings", "dropdown", "enum", "member" },
            ["Lights"] = new[] { "light", "lights", "lamp", "glow", "bulb", "flashlight" },
            ["Built-in components"] = new[] { "mesh", "model", "camera", "input", "key", "mouse", "particle", "rigid", "controller", "component" },
            ["CMake"] = new[] { "cmake", "cmakelists", "build", "solution", "uber" },
            ["Editor plugins"] = new[] { "plugin", "sandbox", "tool", "pane", "editor" },
            ["Materials"] = new[] { "mtl", "material", "materials", "submaterial", "submaterials", "bumpmap", "diffuse", "illum", "surfacetype" },
            [FlowGraphCategory] = new[] { "flow", "flownode", "flowgraph", "port", "ports", "fg", "activateoutput", "getportstring", "cflowbasenode" },
            ["Strings and containers"] = new[] { "string", "strings", "text", "vector", "list", "array", "map", "container" },
            ["svfire API"] = new[] { "global", "module", "group", "globalnodes", "door", "doors", "token", "tokens", "gametoken",
                                       "controller", "gamepad", "keyboard", "team", "teams", "mission", "missions", "skill", "skills", "ability",
                                       "abilities", "vehicle", "vehicles", "voice", "standalone" },
        };


        /// <summary>The whole file if it fits; otherwise the top part plus the newest learned rules that fit; null if not even the top fits.</summary>
        private static string Fit(string text, int room)
        {
            if (room <= 200) return null;
            if (text.Length <= room) return text;

            int h = text.IndexOf(LearnedHeader, StringComparison.Ordinal);
            string top = h < 0 ? text : text.Substring(0, h);
            if (top.Length > room) return null;
            if (h < 0) return top;

            var entries = SplitEntries(text.Substring(h + LearnedHeader.Length));
            var kept = new List<string>();
            int left = room - top.Length - LearnedHeader.Length - 80;
            for (int i = entries.Count - 1; i >= 0 && left > 0; i--)
            {
                if (entries[i].Length > left) break;
                kept.Insert(0, entries[i]);
                left -= entries[i].Length;
            }
            int dropped = entries.Count - kept.Count;
            return top + LearnedHeader + "\n" +
                   (dropped > 0 ? $"(…{dropped} older learned rules left out)\n" : "") +
                   string.Join("", kept);
        }

        /// <summary>Learned entries: each starts with "- [date]" and may run over several lines.</summary>
        private static List<string> SplitEntries(string text)
        {
            var list = new List<string>();
            var sb = new System.Text.StringBuilder();
            foreach (var line in text.Replace("\r\n", "\n").Split('\n'))
            {
                if (line.StartsWith("- [") && sb.Length > 0) { list.Add(sb.ToString()); sb.Clear(); }
                if (line.Length > 0 || sb.Length > 0) sb.Append(line).Append('\n');
            }
            if (sb.ToString().Trim().Length > 0) list.Add(sb.ToString());
            return list;
        }


        private static readonly HashSet<string> StopWords = new(StringComparer.OrdinalIgnoreCase)
        { "this","that","with","what","does","have","from","your","into","make","need","code","here","there","then","when","want","they","them","will","would","should","could","about","just","like","how","why" };

        private static HashSet<string> Words(string text)
        {
            var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (System.Text.RegularExpressions.Match m in System.Text.RegularExpressions.Regex.Matches(text ?? "", @"[A-Za-z_][A-Za-z0-9_]{3,}"))
                if (!StopWords.Contains(m.Value)) set.Add(m.Value.ToLowerInvariant());
            return set;
        }

        // =========================================================
        //  Teaching
        // =========================================================
        /// <summary>Adds a rule to a category's learned.md (makes the category folder if it's new).</summary>
        public static void AddLearned(string category, string rule)
        {
            rule = (rule ?? "").Trim();
            if (rule.Length == 0) return;
            EnsureFolder();

            string dir = CategoryFolder(category);
            bool isNew = !Directory.Exists(dir);
            Directory.CreateDirectory(dir);
            if (isNew && !File.Exists(Path.Combine(dir, AboutFile)))
                File.WriteAllText(Path.Combine(dir, AboutFile), "about: " + category.Trim() + "\nkeywords: " + string.Join(", ", Words(category)) + "\n");
            string f = FileFor(category);
            if (!File.Exists(f)) File.WriteAllText(f, LearnedHeader + "\n");
            string all = File.ReadAllText(f);

            var sb = new System.Text.StringBuilder();
            if (!all.EndsWith("\n")) sb.Append('\n');
            var lines = rule.Replace("\r\n", "\n").Split('\n');
            sb.Append("- [").Append(DateTime.Now.ToString("yyyy-MM-dd")).Append("] ").Append(lines[0].Trim()).Append('\n');
            for (int i = 1; i < lines.Length; i++)
                sb.Append("  ").Append(lines[i].TrimEnd()).Append('\n');
            File.AppendAllText(f, sb.ToString());
            _ensured = false;   // index files show it next time
        }

        public static int LearnedCount()
        {
            int n = 0;
            foreach (var cat in Categories())
            {
                try
                {
                    string all = File.ReadAllText(FileFor(cat));
                    int h = all.IndexOf(LearnedHeader, StringComparison.Ordinal);
                    if (h >= 0) n += SplitEntries(all.Substring(h + LearnedHeader.Length)).Count;
                }
                catch { }
            }
            return n;
        }

        /// <summary>Deletes the whole guide folder and writes the defaults again.</summary>
        public static void ResetToDefault()
        {
            if (Directory.Exists(Folder)) Directory.Delete(Folder, true);
            _ensured = false;
            EnsureFolder();
        }

        public static readonly Dictionary<string, string> Defaults = new()
        {
            [GoldenCategory] = @"## Golden rules (STEP 0 — always true, check these last before answering)
1. Only use classes, functions and headers that really exist in CRYENGINE 5.7. NEVER invent engine types or functions.
2. If ONE function or type you need is not in the guide or the real code, do not make it up: name it, say ""I couldn't find this in the 5.7 code."" for it, and still write the rest.
3. Every .cpp file starts with: #include ""StdAfx.h""
4. Float numbers always end in f: 1.0f, 0.5f.
5. Math types: Vec3, Vec2, Quat, Ang3, Matrix34, ColorF.
6. Logging: CryLog(""...""), CryLogAlways(""...""), CryWarning(VALIDATOR_MODULE_GAME, VALIDATOR_WARNING, ""..."").
7. Global systems: gEnv->pEntitySystem, gEnv->pTimer, gEnv->pRenderer, gEnv->p3DEngine, gEnv->pPhysicalWorld, gEnv->pConsole.
8. Naming: member m_name, pointer m_pName, bool m_bName, class CName, struct SName, interface IName, enum EName.
9. FIRST work out which system the question is about, and use ONLY that system's types:
   - Flow Graph node (words: FlowNode, flow node, flow graph, port, CFlowBaseNode, GetPortString, ActivateOutput): text ports are CRYENGINE string, read with GetPortString(pActInfo, port). NO Schematyc types here (no CSharedString, no BindInput, no SCHEMATYC_MAKE_ENV_FUNCTION) and NOT the component template.
   - Schematyc component (words: component, Schematyc, pin, node in a graph, IEntityComponent): the Components part applies.
   - Plain C++ (files, .ini, std::, no engine words): normal C++ rules.
   If you can't tell which one, say so in one line and answer for the most likely one.
",

            [FlowGraphCategory] = @"## Flow Graph nodes (verified from CryFlowGraph/IFlowBaseNode.h, IFlowSystem.h and svfire's SimpleAudioFlowNodes.cpp, flow v1)
A Flow Graph node is NOT a Schematyc component: no IEntityComponent, no ReflectType, no CSharedString, no BindInput, no SCHEMATYC_MAKE_ENV_FUNCTION.
Includes: #include ""StdAfx.h"" first, then <CryFlowGraph/IFlowBaseNode.h> (plus <CryEntitySystem/IEntity.h> for entity nodes).
svfire defines _HELP once at the top of the file: #ifndef _HELP / #define _HELP(x) x / #endif

### STEP 1 — the node class
1. class CFlowNode_Name final : public CFlowBaseNode<eNCT_Singleton>   (no member variables)
   or  class CFlowNode_Name final : public CFlowBaseNode<eNCT_Instanced> (has member variables).
2. eNCT_Singleton = ONE object shared by every copy of the node in every graph: NEVER give it member variables. Clone() is final there (writing one = compile error).
3. eNCT_Instanced = one object per node in a graph. It MUST have: virtual IFlowNodePtr Clone(SActivationInfo* pActInfo) override { return new CFlowNode_Name(pActInfo); }
4. Constructor: CFlowNode_Name(SActivationInfo*) {}
5. Port numbers as enums, starting at 0, in the SAME order as the port arrays: enum EInputs { eIn_Play = 0, eIn_Sound }; enum EOutputs { eOut_Done = 0 };
6. Also: virtual void GetMemoryUsage(ICrySizer* s) const override { s->Add(*this); }

### STEP 2 — ports (GetConfiguration)
```cpp
virtual void GetConfiguration(SFlowNodeConfig& config) override
{
	static const SInputPortConfig inputs[] =
	{
		InputPortConfig_Void(""Play"", _HELP(""Plays the sound"")),
		InputPortConfig<string>(""Sound"", _HELP(""Name of the sound"")),
		InputPortConfig<int>(""Port"", 40400, _HELP(""With a default value"")),
		{ 0 }
	};
	static const SOutputPortConfig outputs[] =
	{
		OutputPortConfig<bool>(""Done"", _HELP(""True if it worked"")),
		OutputPortConfig_Void(""Finished"", _HELP(""Just fires"")),
		{ 0 }
	};
	config.pInputPorts = inputs;
	config.pOutputPorts = outputs;
	config.sDescription = _HELP(""What the node does"");
	config.SetCategory(EFLN_APPROVED);
}
```
1. Port types: void (trigger), bool, int, float, Vec3, string, EntityId. Both arrays end with { 0 }.
2. Port number = position in the array (0, 1, 2 ...). Nothing is added in front: the first port you list is 0.

### STEP 3 — ProcessEvent and reading ports
```cpp
virtual void ProcessEvent(EFlowEvent event, SActivationInfo* pActInfo) override
{
	if (event == eFE_Activate && IsPortActive(pActInfo, eIn_Play))
	{
		const string sound = GetPortString(pActInfo, eIn_Sound);   // a COPY you own
		ActivateOutput(pActInfo, eOut_Done, PlaySound2D(sound.c_str()));
	}
}
```
1. Events: eFE_Initialize (level start, NOT on load-game), eFE_Activate (an input fired: check which with IsPortActive), eFE_Update (every frame, only when switched on, STEP 4).
2. Read: GetPortBool, GetPortInt, GetPortFloat, GetPortVec3, GetPortEntityId, GetPortString(pActInfo, port).
3. GetPortString returns a string BY VALUE (a temporary copy, converted from the port's value). Keep it in a string variable: const string s = GetPortString(...);
   NEVER: const char* p = GetPortString(...).c_str();  the copy dies at the end of that line, p points at freed memory and later shows random text.
4. Write: ActivateOutput(pActInfo, eOut_X, value); for a void output: ActivateOutput(pActInfo, eOut_X, true);
5. Reading a port of another type converts it (int 5 -> ""5""); a value that can't convert gives the empty / zero value, never random memory.

### STEP 4 — keeping values and every-frame nodes
about: Instanced nodes with member variables, remembering values between activations, updating every frame
keywords: member, members, remember, keep, store, stored, save, between, state, instanced, clone, update, frame, every, tick, timer, later, variable
1. Values kept between activations = members of an eNCT_Instanced node (with Clone). Text members are string (CRYENGINE string), never const char*: m_text = GetPortString(pActInfo, eIn_Text);  then m_text.c_str() only at the line that uses it.
2. Every frame: pActInfo->pGraph->SetRegularlyUpdated(pActInfo->myID, true) to start, false to stop; then handle eFE_Update. Switch it off in eFE_Initialize.
3. Reset members in eFE_Initialize (a new level / game start).

### Entity nodes
about: Node that works on an entity (the node's target entity)
keywords: entity, entities, target, pentity, component, components, assign, graph entity
1. In GetConfiguration: config.nFlags |= EFLN_TARGET_ENTITY;  the node gets an entity input.
2. The entity: pActInfo->pEntity (can be null: check it). Its component: pActInfo->pEntity->GetComponent<CMyComponent>() (can be null: warn and stop).

### STEP 5 — registering the node
1. Bottom of the .cpp, one line per node: REGISTER_FLOW_NODE(""Category:Name"", CFlowNode_Name)
2. The game plugin hands them to the Flow System: in CGamePlugin::OnSystemEvent, case ESYSTEM_EVENT_REGISTER_FLOWNODES: CryRegisterFlowNodes(); break;  (svfire already does this: do not add it again).
3. A NEW .cpp file must be added to CMakeLists.txt add_sources (CMake run). Adding the node to an existing flow node .cpp (SimpleUIFlowNodes.cpp, SimpleAudioFlowNodes.cpp) needs no CMake.

### Common Flow Graph mistakes
1. const char* kept from GetPortString(...).c_str(): dangles (STEP 3.3). Use string.
2. const char* compared with """" (p != """"): compares ADDRESSES, not text. Use a string and !s.empty().
3. Member variables in an eNCT_Singleton node: shared by every node in every graph. Use eNCT_Instanced + Clone.
4. Port enum not in the same order as the port array: the node reads the wrong port.
",

            ["Components"] = @"## Components (template v4) — build a component in this exact order

### STEP 1 — the class (goes in the .h file)
1. First line of the code block: // Name.h
2. Then: #pragma once and the includes from the template below.
3. The class derives from IEntityComponent. NOT IComponent. NOT ICVarListener.
4. Add static void ReflectType(Schematyc::CTypeDesc<T>& desc) with desc.SetGUID(""{NEW-GUID}""_cry_guid).
5. Add Initialize() override.
6. Add your own functions and members. Plain members are fine — do not new/delete them.
7. The owning entity is m_pEntity (already exists, do not declare it).
8. Other components: m_pEntity->GetOrCreateComponent<T>() or m_pEntity->GetComponent<T>().

### STEP 2 — per-frame code (SKIP this step unless the component must run every frame)
about: Only when the component must do something every frame
keywords: update, frame, every, each, tick, continuous, continuously, move, moving, rotate, spin, follow, physics, timer, time, push, lift, check, while
1. There is NO Update() function. Do not write one.
2. Add Cry::Entity::EEvent::Update to GetEventMask() (next to Reset from STEP 4c).
3. In ProcessEvent() check event.event == Cry::Entity::EEvent::Update.
4. Frame time = event.fParam[0].
5. Other events you can ask for: GameplayStarted, Reset, EditorPropertyChanged, Initialize.

### STEP 3 — the .cpp file (a SEPARATE code block)
1. First line of the code block: // Name.cpp
2. Then: #include ""StdAfx.h"" and #include ""Name.h""
3. Write a static RegisterName(Schematyc::IEnvRegistrar& registrar) function.
4. Inside it register the component with SCHEMATYC_MAKE_ENV_COMPONENT.
5. Each function shown in Schematyc gets SCHEMATYC_MAKE_ENV_FUNCTION with its own ""{NEW-GUID}""_cry_guid.
6. LAST line of the file: CRY_STATIC_AUTO_REGISTER_FUNCTION(&RegisterName);
   Without it the component never appears in the editor.
7. The Register function and CRY_STATIC_AUTO_REGISTER_FUNCTION NEVER go in the .h file.

### STEP 4 — GUIDs
1. Write {NEW-GUID} everywhere a GUID goes. The editor replaces each one with a unique GUID.
2. Never write a real-looking GUID. Never copy a GUID from an example.
3. Do not add comments about GUIDs.

### STEP 4b — rules from svfire (built and working; the code library has full examples)
1. Schematyc pin numbers: 0 = the return value, parameters start at 1, even for void functions.
   bool Open() -> BindOutput(0, ...). void SetLocked(bool) -> BindInput(1, ...). Second parameter -> BindInput(2, ...).
   More outputs = non-const reference parameters, bound with BindOutput at their parameter number:
   bool PlacePieceAt(const Vec3& position, Schematyc::ExplicitEntityId& outEntity) -> BindInput(1, ...), BindOutput(0, ...), BindOutput(2, ...).
   A default pin value: BindInput(1, 'plyr', ""Player"", ""1 or 2"", 1).
   The letters in quotes ('plyr') are only the pin's own ID, NOT a type: any 1 to 4 letters, different for each pin of the same node. The pin's
   type comes from the C++ parameter: void SetCount(int32 count) with BindInput(1, 'cnt', ""Count"") is an int pin. Never look for a type code.
2. Changing a registered function's parameters or return type needs a NEW GUID (old nodes crash otherwise).
3. Properties (AddMember) must be members of THIS class (a member of a base or another class gives C2248). Public is simplest;
   inside the class's own static ReflectType protected/private work too. Text = Schematyc::CSharedString, model = Schematyc::GeomFileName,
   particle = Schematyc::ParticleEffectName (path in .value). Dropdown = enum class + free ReflectType with AddConstant.
4. A new property does not fill in on entities already placed: the user types it in once after building.
5. Initialize() also runs every time a property is edited: no double-adding listeners, keep it safe to run twice.
6. Update events come in the EDITOR too: gameplay code checks gEnv->IsGameOrSimulation() first.
7. Reset event: event.nParam[0] == 0 = leaving game mode. Put back values that Set nodes changed (STEP 4c), remove spawned things.
8. Signals: struct with ReflectType (NEW GUID), register with SCHEMATYC_MAKE_ENV_SIGNAL, send with
   m_pEntity->GetSchematycObject()->ProcessSignal(SMySignal(), GetGUID()); (check GetSchematycObject() for null).
9. Spawned helper entities: keep the EntityId (not IEntity*), remove them on Reset and in OnShutDown(), never in the destructor.
10. GetIRenderAuxGeom() can be null. In the editor, debug-draw at most once per rendered frame (otherwise Sandbox runs out of memory).
11. Console variables: write with SetFromString (Set(float)/Set(int) assert on the wrong type).
12. Warnings: CryWarning(VALIDATOR_MODULE_GAME, VALIDATOR_WARNING, ...) ONCE (keep a bool), never every frame.
13. Files compiled in an uber file (Components_uber.cpp): helper functions go in a NAMED namespace (MyComponentDetail), not
    an anonymous one and not plain static, or two components' helpers with the same name collide.
14. The game launcher (the .exe) sends NO Reset event; only Sandbox does. Code that starts things when the game starts asks for
    Reset AND GameplayStarted, and both call one Begin() that returns at once if it already ran (bool m_started).
    Reset with nParam[0] == 0 calls End(), which undoes it and sets m_started = false (svfire's Door, Time of Day, Skill Points).
    On the ENTERING Reset only call Begin(), never set m_started = false first: in Sandbox the graph's Start signal can come before that
    Reset, and what its node just started (Go To Floor, Open, Play) would be lost. A node that starts something calls Begin() first too.

### STEP 4c — every setting is a property AND a node
1. Every value the user might want to tune (force, speed, size, height, delay, on/off...) is an AddMember property,
   AND gets a Schematyc node to change it while the game runs: void SetName(type value) registered in the .cpp.
2. EVERY component has an on/off: bool m_bEnabled = true; as the FIRST AddMember property (""Enabled"", default true) + a SetEnabled(bool) node.
   Everything the component does (update code, its other nodes) returns early when m_bEnabled is false.
3. Two values that belong together (width + height) may share one node: SetSize(float width, float height).
4. Set nodes undo themselves when game mode ends (svfire's Components/TuningRestore.h, as in the template): #include ""TuningRestore.h"",
   a member CTuningRestore m_tuning;, every Set function starts with m_tuning.Remember(m_member);, GetEventMask has Reset, and
   ProcessEvent: if (event.event == Cry::Entity::EEvent::Reset && event.nParam[0] == 0) m_tuning.Restore();
   Remember takes float, int, bool, enum only. Text or Vec3: keep your own copy (m_authoredX + bool m_xChanged), put it back there.
   Shape of one setting (.h):
     desc.AddMember(&CMyComponent::m_force, 'forc', ""Force"", ""Force"", ""Push strength"", 10.0f);   // in ReflectType
     void SetForce(float force) { m_tuning.Remember(m_force); m_force = force; }                    // public
     float m_force = 10.0f;                                                                         // the property
   and its node (.cpp, inside the component scope):
     {
         auto pFunction = SCHEMATYC_MAKE_ENV_FUNCTION(&CMyComponent::SetForce, ""{NEW-GUID}""_cry_guid, ""Set Force"");
         pFunction->SetDescription(""Changes the push strength"");
         pFunction->BindInput(1, 'forc', ""Force"");
         componentScope.Register(pFunction);
     }
5. Names: property m_force -> function SetForce, shown in the graph as ""Set Force"" (svfire node names have spaces);
   m_bEnabled -> SetEnabled / ""Set Enabled""; m_halfWidth + m_height -> SetSize / ""Set Size"".

### STEP 5 — answer format
1. A NEW component: exactly TWO ```cpp code blocks: first the .h, then the .cpp.
   Changing my EXISTING component: only EDIT FILE edits (SEARCH/REPLACE), never the whole files.
2. Delete anything from the template the user did not ask for.

### Template — copy this shape
```cpp
// MyComponent.h
#pragma once
#include <CryEntitySystem/IEntityComponent.h>
#include <CrySchematyc/Reflection/TypeDesc.h>
#include <CrySchematyc/Env/IEnvRegistrar.h>
#include <CrySchematyc/Env/Elements/EnvComponent.h>
#include <CrySchematyc/Env/Elements/EnvFunction.h>
#include <CryCore/StaticInstanceList.h>
#include ""TuningRestore.h""

class CMyComponent final : public IEntityComponent
{
public:
    CMyComponent() = default;
    virtual ~CMyComponent() = default;

    static void ReflectType(Schematyc::CTypeDesc<CMyComponent>& desc)
    {
        desc.SetGUID(""{NEW-GUID}""_cry_guid);
        desc.SetEditorCategory(""Game"");
        desc.SetLabel(""My Component"");
        desc.SetDescription(""What it does"");
        desc.SetComponentFlags({ IEntityComponent::EFlags::Transform, IEntityComponent::EFlags::Socket, IEntityComponent::EFlags::Attach });
        desc.AddMember(&CMyComponent::m_bEnabled, 'enab', ""Enabled"", ""Enabled"", ""Turns the component on or off"", true);
        desc.AddMember(&CMyComponent::m_value, 'valu', ""Value"", ""Value"", ""An editable property"", 1.0f);
    }

    virtual void Initialize() override {}

    // Reset: leaving game mode puts back what Set nodes changed (STEP 4c). Add Update only if it must run every frame (STEP 2).
    virtual Cry::Entity::EventFlags GetEventMask() const override { return Cry::Entity::EEvent::Reset; }
    virtual void ProcessEvent(const SEntityEvent& event) override
    {
        if (event.event == Cry::Entity::EEvent::Reset && event.nParam[0] == 0)
            m_tuning.Restore();
    }

    // nodes: one per setting (STEP 4c)
    void SetEnabled(bool bEnabled) { m_tuning.Remember(m_bEnabled); m_bEnabled = bEnabled; }
    void SetValue(float value)     { m_tuning.Remember(m_value); m_value = value; }
    void DoSomething() { if (!m_bEnabled) return; CryLog(""DoSomething called""); }

public:   // properties (public is simplest; ReflectType is inside the class, so protected/private work too)
    bool  m_bEnabled = true;
    float m_value = 1.0f;

private:
    CTuningRestore m_tuning;
};
```

```cpp
// MyComponent.cpp
#include ""StdAfx.h""
#include ""MyComponent.h""

static void RegisterMyComponent(Schematyc::IEnvRegistrar& registrar)
{
    Schematyc::CEnvRegistrationScope scope = registrar.Scope(IEntity::GetEntityScopeGUID());
    {
        Schematyc::CEnvRegistrationScope componentScope = scope.Register(SCHEMATYC_MAKE_ENV_COMPONENT(CMyComponent));

        {
            auto pFunction = SCHEMATYC_MAKE_ENV_FUNCTION(&CMyComponent::SetEnabled, ""{NEW-GUID}""_cry_guid, ""Set Enabled"");
            pFunction->SetDescription(""Turns the component on or off"");
            pFunction->BindInput(1, 'enab', ""Enabled"");
            componentScope.Register(pFunction);
        }
        {
            auto pFunction = SCHEMATYC_MAKE_ENV_FUNCTION(&CMyComponent::SetValue, ""{NEW-GUID}""_cry_guid, ""Set Value"");
            pFunction->SetDescription(""Changes the value"");
            pFunction->BindInput(1, 'valu', ""Value"");
            componentScope.Register(pFunction);
        }
        {
            auto pFunction = SCHEMATYC_MAKE_ENV_FUNCTION(&CMyComponent::DoSomething, ""{NEW-GUID}""_cry_guid, ""Do Something"");
            pFunction->SetDescription(""Logs a message"");
            componentScope.Register(pFunction);
        }
    }
}
CRY_STATIC_AUTO_REGISTER_FUNCTION(&RegisterMyComponent);
```

### Per-frame shape (only for STEP 2)
about: Only when the component must do something every frame
keywords: update, frame, every, each, tick, continuous, continuously, move, moving, rotate, spin, follow, physics, timer, time, push, lift, check, while
```cpp
virtual Cry::Entity::EventFlags GetEventMask() const override { return Cry::Entity::EEvent::Update | Cry::Entity::EEvent::Reset; }
virtual void ProcessEvent(const SEntityEvent& event) override
{
    if (event.event == Cry::Entity::EEvent::Reset && event.nParam[0] == 0)
    {
        m_tuning.Restore();   // leaving game mode (STEP 4c)
        return;
    }
    if (event.event == Cry::Entity::EEvent::Update)
    {
        if (!m_bEnabled || !gEnv->IsGameOrSimulation()) return;   // off, or in the editor
        const float frameTime = event.fParam[0];
    }
}
```
",

            ["Lights"] = @"## Lights (verified from ILightComponent.h, lights v2) — do these steps in order
1. There is NO CLight class. Use the built-in point light component.
2. Include: #include <DefaultComponents/Lights/PointLightComponent.h>
3. Get it:  Cry::DefaultComponents::CPointLightComponent* pLight = m_pEntity->GetOrCreateComponent<Cry::DefaultComponents::CPointLightComponent>();
4. Turn on:  pLight->Enable(true);
5. Turn off: pLight->Enable(false);
6. Check:    pLight->IsEnabled()
7. There is NO SetEnabled, NO TurnOn, NO SetActive. Only Enable(bool).
8. Settings: GetColorParameters() (m_color, m_diffuseMultiplier, m_specularMultiplier), GetOptions(),
   GetShadowParameters(), GetAnimationParameters(), GetShapeParameters(), GetOpticParameters().
9. CPointLightComponent and CProjectorLightComponent both derive from Cry::DefaultComponents::ILightComponent.
10. A light on/off component needs NO Update event: just Initialize(), the on/off functions and STEP 4c's Reset restore.
11. Changing a setting from code: change it through GetColorParameters() / GetOptions() / ..., then call pLight->Enable(pLight->IsEnabled());
    Enable() re-runs the light setup, so the new values take effect. Example: pLight->GetColorParameters().m_color = ColorF(1.0f, 0.5f, 0.2f);
12. CPointLightComponent has NO SetRadius() (its radius is a protected property set in the editor). Only CProjectorLightComponent has SetRadius(float).
",

            ["Built-in components"] = @"## Built-in components (namespace Cry::DefaultComponents) — use these, do not write your own
1. Include the header, then get it with m_pEntity->GetOrCreateComponent<Cry::DefaultComponents::CName>().
2. Static mesh: CStaticMeshComponent — <DefaultComponents/Geometry/StaticMeshComponent.h>
3. Rigid body: CRigidBodyComponent — <DefaultComponents/Physics/RigidBodyComponent.h>
4. Character controller: CCharacterControllerComponent — <DefaultComponents/Physics/CharacterControllerComponent.h>
5. Input: CInputComponent — <DefaultComponents/Input/InputComponent.h>. First RegisterAction(...), then BindAction(...).
6. Camera: CCameraComponent — <DefaultComponents/Cameras/CameraComponent.h>
7. Lights: see the Lights category.
",

            ["CMake"] = @"## CMake (this project's ONE CMakeLists.txt, in the Code folder; Components has none) — LAST step, after the .h and .cpp exist
The file's shape (from the real svfire file), top to bottom:
  cmake_minimum_required / set(CRYENGINE_DIR ...) / include(...) / add_subdirectory(...)  -> engine setup: never touch
  start_sources()
  sources_platform(ALL)
  add_sources(...) blocks                   -> the ONLY place source files are added or removed
     add_sources(""Code_uber.cpp"" ... SOURCE_GROUP ""Root"")  GamePlugin / StdAfx           -> never add components here
     add_sources(""Components_uber.cpp"" ... ""Components"")   normal components             -> rule 3
     add_sources(""NoUberFile"" ... ""Components"")            one component, with a # comment -> rule 4
     add_sources(""GameTokenSchematyc_uber.cpp"" ...)          GameTokenSchematyc            -> never add components here
     if(EXISTS ...CVarOverrides.h / EngineDefineOverrides.h) blocks                        -> never touch
     add_sources(""NoUberFile"" ... ""Simple Nodes"")          Nodes/ folder                 -> rule 5
  end_sources()
  CryGameModule(Game FORCE_SHARED PCH ""StdAfx.cpp"" SOLUTION_FOLDER ""Project"")   -> correct as it is: never change it
  target_include_directories / add_library(svopus ...) / compiler warning options / launcher targets -> never touch
  #BEGIN-CUSTOM ... #END-CUSTOM             -> the user's own settings
1. Source files go inside add_sources(...) blocks, between start_sources() and end_sources(). Never after end_sources().
2. One file per line, two tabs in front, in quotes, forward slashes, relative to the Code folder: ""Components/MyThing.cpp""
3. Normal component: add it to the add_sources(""Components_uber.cpp"" PROJECTS Game SOURCE_GROUP ""Components"" ...) block.
   The .cpp line goes with the other .cpp lines (above), the .h line with the other .h lines (below).
4. Component that includes the whole GameTokenSchematyc.h: its OWN block, with a comment line above saying why:
    # MyThing: its own translation unit because it includes the whole GameTokenSchematyc.h
    add_sources(""NoUberFile""
        PROJECTS Game
        SOURCE_GROUP ""Components""
            ""Components/MyThing.cpp""
            ""Components/MyThing.h""
    )
5. Simple Nodes (Nodes/ folder) go in the add_sources(""NoUberFile"" ... SOURCE_GROUP ""Simple Nodes"") block.
6. Change CMakeLists.txt ONLY with EDIT FILE edits that add or remove file lines. Never write the whole file, never rewrite a
   block, never change or remove start_sources(), end_sources(), CryGameModule(...), set(...), include(...), add_library(...).
   ONE exception: a broken ending is replaced with the real ending by a <<<<<<< FROM ... >>>>>>> TO END edit (topic
   ""Fixing a broken CMakeLists""); the app only accepts it when the new ending is exactly the real one.
7. NEVER write a file name you haven't seen exists (in my message, in my code or in the file itself). Don't complete a
   list from memory (like the Opus library files): if the file looks cut off, SAY SO and stop; don't fill in the end.
8. A file listed twice, or a .cpp without its .h, is a mistake: remove the extra line / add the missing partner.
9. After changing CMakeLists.txt just Build in Visual Studio: ZERO_CHECK runs CMake again. NEVER right-click Game.cryproject >
   Generate Solution: it rebuilds CMakeLists.txt from the template and throws away everything outside #BEGIN-CUSTOM.
10. In this editor: File > Add files to CMakeLists.txt (or ADD TO CMAKE) adds the lines for you, with a backup.
",

            ["Editor plugins"] = @"## Editor plugins (plugins v10) — Sandbox tools in the Tools menu. Short question = build everything below.
The user only gives the tool NAME and WHAT IT DOES. You fill in all the rest from this part. Name = the tool name with no spaces (DdsToTiff).
No name given: name it after what it does (DdsToTiff, DiffuseSpecular). Never Engine, Plugin, Editor or Tool: those say what KIND of thing it is.
Names, all made from the tool name: folder EditorSimple<Name> (it MUST start with EditorSimple), classes C<Name>Plugin and C<Name>Pane,
export macro <NAME>_PLUGIN_API tested with EditorSimple<Name>_EXPORTS, CryEditorPlugin(EditorSimple<Name> ...). Example: DdsToTiff ->
EditorSimpleDdsToTiff, CDdsToTiffPlugin, CDdsToTiffPane, DDS_TO_TIFF_PLUGIN_API, EditorSimpleDdsToTiff_EXPORTS.

### File definitions (always these 7 files, full contents, each code block starts with its file name)
First line of the answer: FOLDER: EditorSimpleName   (folder name MUST start with EditorSimple; it goes in Code/Sandbox/Plugins/)
1. CMakeLists.txt — first line # CMakeLists.txt (CMake comments use #, NEVER //):
    start_sources()
    sources_platform(ALL)
    add_sources(""NoUberFile""
        SOURCE_GROUP ""Plugin""
            ""StdAfx.cpp""
            ""StdAfx.h""
            ""Plugin.cpp""
            ""Plugin.h""
            ""NamePane.cpp""
            ""NamePane.h""
    )
    end_sources()
    CryEditorPlugin(EditorSimpleName PCH ""StdAfx.cpp"" SOLUTION_FOLDER ""Sandbox/Plugins"")
2. StdAfx.h — #pragma once, #include <CryCore/Platform/platform.h>, (#ifdef CRY_PLATFORM_WINDOWS #include <CryCore/Platform/CryWindows.h> #endif), #include ""EditorCommon.h""
3. StdAfx.cpp — ONE line: #include ""StdAfx.h"". Never leave this file out.
4. Plugin.h — exactly this shape (do NOT #define eCryModule or include CryModuleDefs.h, the build sets those):
    #pragma once
    #include ""IPlugin.h""
    #if defined(EditorSimpleName_EXPORTS)
        #define NAME_PLUGIN_API DLL_EXPORT
    #else
        #define NAME_PLUGIN_API DLL_IMPORT
    #endif
    class NAME_PLUGIN_API CNamePlugin : public IPlugin
    {
    public:
        int32       GetPluginVersion() override     { return 1; }
        const char* GetPluginName() override        { return ""Simple Name""; }
        const char* GetPluginDescription() override { return ""What it does""; }
    };
5. Plugin.cpp — #include ""StdAfx.h"", #include ""Plugin.h"", #include <CryCore/Platform/platform_impl.inl>, REGISTER_PLUGIN(CNamePlugin);
6. NamePane.h — COPY this and only add what the tool needs (NO Q_OBJECT, NO slots):
    #pragma once
    #include <QtViewPane.h>
    #include <QProcess>
    #include <QStringList>
    class QPlainTextEdit;
    class QCheckBox;
    class QPushButton;

    class CNamePane : public CDockableWidget
    {
    public:
        CNamePane();
        virtual const char*                       GetPaneTitle() const override        { return ""Simple Name""; }
        virtual IViewPaneClass::EDockingDirection GetDockingDirection() const override { return IViewPaneClass::DOCK_FLOAT; }
        virtual QRect                             GetPaneRect() override               { return QRect(0, 0, 800, 600); }
    private:
        void OnPickFolder();
        void OnPickFiles();
        void OnClearList();
        void OnConvert();
        void StartNext();
        void OnProcessFinished(int exitCode, QProcess::ExitStatus status);
        void SetBusy(bool busy);
        QString OutputFor(const QString& input) const;   // where the result file for this input goes

        QPlainTextEdit* m_pLog = nullptr;
        QCheckBox*      m_pOverwrite = nullptr;
        QPushButton*    m_pPickFolder = nullptr;
        QPushButton*    m_pPickFiles = nullptr;
        QPushButton*    m_pClear = nullptr;
        QPushButton*    m_pConvert = nullptr;
        QProcess*       m_pProcess = nullptr;
        QStringList     m_files;     // the picked files (kept after a run)
        QStringList     m_queue;     // files still to do in this run
        QString         m_current;   // file being worked on now
        QString         m_exePath;   // the outside program, worked out ONCE in the constructor (rule 23)
        int             m_ok = 0, m_skipped = 0, m_failed = 0;
    };
   (Every Qt type used in the .h must be #included or declared with class QName; at the top.)
7. NamePane.cpp — #include ""StdAfx.h"", the pane .h, then EVERY Qt class it uses gets its own #include. For the standard tool pane that is:
    #include <QVBoxLayout>
    #include <QHBoxLayout>
    #include <QPushButton>
    #include <QCheckBox>
    #include <QPlainTextEdit>
    #include <QFileDialog>
    #include <QDirIterator>
    #include <QDir>
    #include <QFileInfo>
    #include <QFile>
    #include <QCoreApplication>
    #include <PathUtils.h>
   REGISTER_VIEWPANE_FACTORY(CNamePane, ""Simple Name"", ""Tools"", true); constructor builds the UI; one function per job.

### Standard tool pane (use this layout unless the user asks for something else)
8. Row 1: ""Pick folder"" (includes sub folders), ""Pick files"", ""Clear list"". Both dialogs start in PathUtil::GetGameProjectAssetsPath().
9. Row 2: options as checkboxes (always ""Overwrite existing"" when the tool writes files, UNTICKED at start), then the action button (Convert / Run / Generate).
10. Below: read-only QPlainTextEdit log. First log line says what to do. Write to it with m_pLog->appendPlainText(text) (QPlainTextEdit has NO append()).
11. Picking really ADDS to m_files (no duplicates) and logs ""Added N file(s). M in the list."" (N = files added this time, M = m_files.size()).
    Cancel in the dialog (empty folder string / empty list): return at once, log nothing.
12. The action works on a copy of the list (m_queue), one file at a time, never freezing the editor.
13. Output goes next to the input file. Skip when the output exists and Overwrite is not ticked.
14. Log every file as OK / SKIPPED (why) / FAILED (why), then ""--- Done: X OK, Y skipped, Z failed ---"".
15. Disable all buttons and checkboxes while it runs, enable them again at the end.
16. An outside program (.exe) that is missing: checked in StartNext (code below): log the full path where to put it ONCE, count this
    entry and the rest of the queue as failed (one queue entry = one count), clear m_queue and break. Not one error per file.

### Keeping data (the most common mistake)
17. Anything the buttons share is a MEMBER. NEVER a local variable in the constructor: it is gone when the constructor ends.
18. NEVER write Q_OBJECT, ""slots"" or ""signals"" (this plugin has no moc step). Connect with lambdas that capture only [this]:
    connect(button, &QPushButton::clicked, [this]() { OnConvert(); });

### Running a program (QProcess)
19. ONE QProcess made in the constructor: m_pProcess = new QProcess(this); setProcessChannelMode(QProcess::MergedChannels).
20. finished has two versions in Qt 5, connect it like this:
    connect(m_pProcess, static_cast<void (QProcess::*)(int, QProcess::ExitStatus)>(&QProcess::finished),
            [this](int code, QProcess::ExitStatus status) { OnProcessFinished(code, status); });
21. COPY this queue (the .cpp). m_queue is a MEMBER, never a local; m_files is never cleared by Convert:
    QString CNamePane::OutputFor(const QString& input) const
    {
        QFileInfo info(input);
        return QDir(info.absolutePath()).filePath(info.completeBaseName() + "".tif"");   // the tool's output extension
    }
    void CNamePane::OnConvert()
    {
        if (m_files.isEmpty()) { m_pLog->appendPlainText(""No files. Use Pick folder or Pick files first.""); return; }
        m_queue = m_files;
        m_ok = m_skipped = m_failed = 0;
        SetBusy(true);
        StartNext();
    }
    void CNamePane::StartNext()
    {
        while (!m_queue.isEmpty())
        {
            m_current = m_queue.takeFirst();
            // skip checks here: ++m_skipped; log SKIPPED; continue;
            if (!QFile::exists(m_exePath))   // rule 16
            {
                m_pLog->appendPlainText(""FAILED: "" + QFileInfo(m_exePath).fileName() + "" not found. Put it here: "" + m_exePath);
                m_failed += m_queue.size() + 1;   // this entry + the rest
                m_queue.clear();
                break;
            }
            m_pProcess->start(m_exePath, args);
            return;                       // OnProcessFinished continues
        }
        m_pLog->appendPlainText(QString(""--- Done: %1 OK, %2 skipped, %3 failed ---"").arg(m_ok).arg(m_skipped).arg(m_failed));
        SetBusy(false);
    }
    void CNamePane::OnProcessFinished(int exitCode, QProcess::ExitStatus status)
    {
        if (status == QProcess::NormalExit && exitCode == 0 && QFile::exists(OutputFor(m_current)))
        {
            ++m_ok;
            m_pLog->appendPlainText(""OK: "" + m_current);
        }
        else
        {
            ++m_failed;
            QString error = QString::fromLocal8Bit(m_pProcess->readAll()).trimmed();   // NOT readAllStandardError (always empty with MergedChannels)
            m_pLog->appendPlainText(QString(""FAILED (exit code %1): %2\n    %3"").arg(exitCode).arg(m_current).arg(error));
        }
        StartNext();
    }
    Never waitForFinished in a loop. Never work out the current file from list positions: use m_current.
22. Success = exit code 0 AND the output file exists. On failure log m_pProcess->readAll() (with MergedChannels, readAllStandardError() is always empty).

### Paths
23. Engine root — cdUp() returns bool, so NEVER chain it (QDir(x).cdUp().cdUp() does not compile). Copy into the CONSTRUCTOR:
    QDir engineRoot(QCoreApplication::applicationDirPath());   // <engine>/bin/win_x64
    engineRoot.cdUp();
    engineRoot.cdUp();                                         // <engine>
    m_exePath = engineRoot.filePath(""Tools/texconv/texconv.exe"");   // member: StartNext uses it
24. Name without the last extension: QFileInfo::completeBaseName() (baseName() cuts at the FIRST dot).
25. Sub folders: QDirIterator(folder, QStringList() << ""*.ext"", QDir::Files, QDirIterator::Subdirectories).
26. Join Qt paths with QDir: QDir(folder).filePath(""name.tif""). PathUtil::Make is for CRYENGINE strings, not QString.
27. PathUtil::GetGameProjectAssetsPath() returns a CRYENGINE string: pass QString(PathUtil::GetGameProjectAssetsPath().c_str()) to Qt.
    It uses '/' and has NO trailing '/' (EditorCommon/PathUtils.h).
    Picked file -> Assets-relative path (what File= in .mtl/.cdf wants, ""textures/foo.tif""): use the engine's own
    PathUtil::ToGamePath(file) (QString in, QString out; turns '\' into '/', strips the project folder and Assets/). Don't hand-roll it.

### Textures (.dds)
28. Never decode DDS yourself. Use texconv.exe (<engine>/Tools/texconv/): texconv.exe -ft tif -y -o ""<folder>"" ""<file.dds>""  (-ft png / -ft tga for other formats)
29. name.dds.1, .dds.2 ... = CRYENGINE split mips (most textures have them). Do NOT skip these: still convert, only log a WARNING:
    if (QFile::exists(m_current + "".1"")) m_pLog->appendPlainText(""WARNING split mips, TIFF will be low resolution: "" + m_current);

### Diffuse + specular from one .dds (texconv -swizzle)
about: Splitting a texture into a colour (diffuse) .dds and a specular .dds made from its alpha
keywords: diffuse, specular, spec, alpha, channel, channels, split, swizzle, gloss
30. Two texconv runs per file. Queue each file twice with the pass after a |, so the normal queue still works:
      m_queue.clear(); for (const QString& f : m_files) m_queue << f + ""|diff"" << f + ""|spec"";   // in OnConvert, instead of m_queue = m_files
      const QString entry = m_queue.takeFirst();                                          // in StartNext
      m_current = entry.section('|', 0, 0);  m_pass = entry.section('|', 1, 1);           // QString m_pass is a MEMBER
    Arguments (no -f: the output keeps the source's format and its sRGB):
      diff = colour, alpha made solid:  -nologo -swizzle rgb1 -sx _diff -y -o <folder> <file.dds>
      spec = the alpha as grey:         -nologo -swizzle aaa1 -sx _spec -y -o <folder> <file.dds>
      QStringList args; args << ""-nologo"" << ""-swizzle"" << (m_pass == ""diff"" ? ""rgb1"" : ""aaa1"") << ""-sx"" << (""_"" + m_pass)
           << ""-y"" << ""-o"" << QFileInfo(m_current).absolutePath() << m_current;
31. OutputFor = the same folder, completeBaseName() + ""_"" + m_pass + "".dds"" (rock.dds -> rock_diff.dds, rock_spec.dds).
    Skip input files whose completeBaseName() already ends with _diff or _spec (the tool's own output from an earlier run):
    in StartNext like the other skips (++m_skipped, log SKIPPED, continue).
32. -swizzle needs a texconv from 2021 or newer. In OnProcessFinished's FAILED branch, right after the FAILED line, log
    ""texconv too old for -swizzle? Put a new texconv.exe in Tools/texconv"" (every failure, no extra flag).
    A texture with no alpha gives a plain white _spec (nothing to log). Log the split-mips WARNING (rule 29) only on the diff pass, so once per file.

### Build it (where the folder goes and how Sandbox finds it)
1. The plugin folder goes in the ENGINE's Code/Sandbox/Plugins (CinderCode's editor plugins save place), never in a game project.
2. Sandbox builds only the plugins that the engine's Tools/CMake/BuildSandbox.cmake adds. Look in that file before you answer:
   a) It already adds every EditorSimple* folder by itself (a file(GLOB ...) loop over EditorSimple*): there is no line to add.
   b) Otherwise add ONE line next to the other plugin lines, written the same way they are, e.g.
      add_subdirectory(""Code/Sandbox/Plugins/EditorSimpleName"")
3. Then CMake has to run again before the build:
   a) With the GLOB: a new folder is NOT noticed by a normal build (ZERO_CHECK only watches files that changed).
      Make CMake run again, one of these two ways, then build the ENGINE solution:
      - Easiest, inside Visual Studio: open Tools/CMake/BuildSandbox.cmake, add an empty line at the end and save it.
        The next build's ZERO_CHECK sees the changed file, runs CMake again, and the GLOB finds the new folder.
      - Or in CMake (cmake-gui) on the engine's build folder: Configure, then Generate.
      Visual Studio has NO Configure / Generate menu for this solution: never tell the user to right-click the solution for that.
   b) After ADDING A LINE: BuildSandbox.cmake changed, so building the ENGINE solution runs CMake again by itself (ZERO_CHECK).
   Always the ENGINE solution (the one with Sandbox in it), never the game project.
4. Never right-click Game.cryproject > Generate Solution for an editor plugin: plugins are not part of the game.
5. Start Sandbox after the build: the pane is in the Tools menu under the name in REGISTER_VIEWPANE_FACTORY.

### Short question example
""Editor plugin DdsToTiff: converts .dds textures to .tif with texconv."" = all 7 files above, the standard tool pane, the QProcess queue and the DDS rules.
",

            ["Materials"] = @"## Materials (.mtl) (materials v1 — checked against real .mtl files from the user's blocky project)
Before writing .mtl files, read one or two real ones from the project's Assets (find_files *.mtl in the assets folder) and copy their shape.

### File shape
1. An .mtl is XML. Two shapes, both from real files:
   ONE material (MtlFlags 524288, Shader and Textures on the top element):
```xml
<Material MtlFlags=""524288"" Shader=""Illum"" GenMask=""0"" StringGenMask="""" SurfaceType=""mat_wood"" MatTemplate="""" Diffuse=""1,1,1"" Specular=""0.02,0.02,0.02"" Emissive=""0,0,0"" Opacity=""1"" Shininess=""10"" vertModifType=""0"" LayerAct=""1"">
 <Textures>
  <Texture Map=""Diffuse"" File=""textures/generic/wood/plank_diff.tif""/>
  <Texture Map=""Bumpmap"" File=""textures/generic/wood/plank_ddna.tif""/>
 </Textures>
</Material>
```
   MULTI material (top element MtlFlags 524544 with SubMaterials; each sub MtlFlags 524416 and its own Name):
```xml
<Material MtlFlags=""524544"" vertModifType=""0"">
 <SubMaterials>
  <Material Name=""paint"" MtlFlags=""524416"" Shader=""Illum"" GenMask=""0"" StringGenMask="""" SurfaceType=""mat_metal"" MatTemplate="""" Diffuse=""1,1,1"" Specular=""0.04,0.04,0.04"" Opacity=""1"" Shininess=""10"" vertModifType=""0"" LayerAct=""1"">
   <Textures>
    <Texture Map=""Diffuse"" File=""objects/props/textures/paint_diff.tif""/>
   </Textures>
  </Material>
  <Material Name=""glass"" MtlFlags=""524416"" Shader=""Illum"" GenMask=""0"" StringGenMask="""" SurfaceType="""" MatTemplate="""" Diffuse=""1,1,1"" Specular=""0.04,0.04,0.04"" Opacity=""1"" Shininess=""10"" vertModifType=""0"" LayerAct=""1"">
   <Textures>
    <Texture Map=""Diffuse"" File=""objects/props/textures/glass_diff.tif""/>
   </Textures>
  </Material>
 </SubMaterials>
</Material>
```
2. A mesh with several material slots uses the sub-materials in order (first sub-material = slot 0). A ""multi texture material"" is a MULTI material: one sub-material per set of textures.
3. Names are case-sensitive: Material, SubMaterials, Textures, Texture, Map, File, TexMod. There is NO <layer>, <diffuseMap>, texture=""..."" or tilingU in an .mtl.
4. Map names seen in real files: Diffuse, Bumpmap (the normal map, _ddn / _ddna), Heightmap. For any other map (specular, emissive, detail...) find a real .mtl that uses it and copy its Map name exactly: never guess one.
5. File paths: relative to the game's Assets folder with forward slashes (objects/props/textures/paint_diff.tif), or %ENGINE%/EngineAssets/... for engine textures.
6. Tiling is a TexMod inside that Texture (from a real file):
   <Texture Map=""Diffuse"" File=""...""><TexMod TexMod_RotateType=""0"" TexMod_TexGenType=""0"" TexMod_bTexGenProjected=""0"" TileU=""2"" TileV=""2""/></Texture>
7. Numbers use a dot (1.5): in Qt write them with QString::number(v, 'g', 6), which ignores the PC's language settings. Colours are ""r,g,b"" (Diffuse=""1,1,1"").
8. SurfaceType must be one the project has (mat_rock, mat_wood, mat_metal... appear in real files); empty is allowed.
9. Escape &, <, >, "" in names and paths (Name=""&lt;unassigned&gt;"" is in a real file).
",

            ["Physics"] = @"## Physics (verified from physinterface.h, RigidBodyComponent.h and svfire code, physics v2)
1. Any physical entity: IPhysicalEntity* pPhys = pEntity->GetPhysics(); ALWAYS check it for nullptr. Re-get it each frame, don't keep it.

### Rigid body component
about: The built-in rigid body component and its real methods
keywords: rigid, rigidbody, body, impulse, velocity, physics, physical, mass, enable
1. m_pEntity->GetOrCreateComponent<Cry::DefaultComponents::CRigidBodyComponent>()  (#include <DefaultComponents/Physics/RigidBodyComponent.h>)
2. Real methods: ApplyImpulse(const Vec3& force, const Vec3& point = Vec3(ZERO)), ApplyAngularImpulse(const Vec3&),
   SetVelocity(const Vec3&), GetVelocity(), SetAngularVelocity(const Vec3&), GetAngularVelocity(), Enable(bool), IsEnabled().

### Impulse and velocity
about: Push any physical entity (also the player) or set its speed
keywords: push, pull, impulse, force, velocity, speed, lift, launch, knock, jump, throw, fly, wind, explosion, boost, gravity
1. Push (impulse = mass * velocity change; as a steady force use force * frameTime every frame):
     pe_action_impulse push;  push.impulse = Vec3(0, 0, 10.0f);  pPhys->Action(&push);
   Leave push.point UNSET: then it pushes at the centre of mass. point is a WORLD position; Vec3(ZERO) means the world origin
   and makes things spin. Only set it to a real world point (e.g. where a bullet hit). push.angImpulse = torque is optional.
2. Lifts / jump pads / wind push everything the same way no matter how heavy: scale by mass, so the setting is an acceleration (m/s2):
     pe_status_dynamics dyn; const float mass = pPhys->GetStatus(&dyn) ? dyn.mass : 1.0f;
     push.impulse = Vec3(0, 0, m_liftAccel * mass * frameTime);   // 9.81 = floats, more = rises
   Lift area: a box from the entity UP (min = pos - Vec3(w, w, 0), max = pos + Vec3(w, w, height)), not a cube around it.
3. Set the speed directly: pe_action_set_velocity v; v.v = Vec3(...); v.w = angularVelocity; pPhys->Action(&v);
4. The player is a living entity (PE_LIVING): pe_action_impulse and pe_action_set_velocity work on it too.
   Its CCharacterControllerComponent also has AddVelocity(const Vec3&), SetVelocity(const Vec3&), IsOnGround(), and
   ChangeVelocity(const Vec3&, CCharacterControllerComponent::EChangeVelocityMode::SetAsTarget / Jump / Add).

### Reading speed and mass
about: Current velocity, mass and acceleration of a physical entity
keywords: speed, velocity, mass, weight, moving, status, heavy, fast
1. pe_status_dynamics dyn; if (pPhys->GetStatus(&dyn)) { dyn.v (velocity), dyn.w (angular), dyn.a (acceleration), dyn.mass }

### Gravity and damping
about: Change gravity or air resistance for one entity
keywords: gravity, damping, float, floating, zero, antigravity, lift, drag, air, slow
1. pe_simulation_params sim; sim.gravity = Vec3(0, 0, -9.81f); sim.damping = 0.1f; pPhys->SetParams(&sim);
2. Living entities in the air use gravityFreefall / dampingFreefall.

### Making things physical
about: Physicalize an entity yourself and the entity type flags for queries
keywords: physicalize, physical, static, rigid, living, collide, collision, mass, type, ent_
1. SEntityPhysicalizeParams params; params.type = PE_RIGID (or PE_STATIC, PE_LIVING); params.mass = 10.0f; m_pEntity->Physicalize(params);
2. Types for queries: ent_static, ent_rigid, ent_sleeping_rigid, ent_living, ent_independent, ent_terrain (combine with |).
",

            ["Finding entities"] = @"## Finding entities (verified from IEntitySystem.h, physinterface.h and svfire's ProximityTrigger, entities v2)
1. Keep EntityId (not IEntity*) between frames: the entity may be gone, GetEntity then returns nullptr.

### Everything in a box
about: All physical entities inside a box around a point (fast) - svfire's ProximityTrigger way
keywords: box, area, zone, inside, nearby, near, around, radius, trigger, proximity, lift, detect, range, enemies, players, volume
1. const Vec3 c = m_pEntity->GetWorldPos();
   const AABB box(c - Vec3(halfSize), c + Vec3(halfSize));
   IPhysicalEntity** pList = nullptr;
   const int count = gEnv->pPhysicalWorld->GetEntitiesInBox(box.min, box.max, pList, ent_living | ent_rigid | ent_sleeping_rigid);
   for (int i = 0; i < count && pList != nullptr; ++i)
       if (IEntity* pOther = gEnv->pEntitySystem->GetEntityFromPhysics(pList[i]))
           if (pOther != m_pEntity) { ... }
2. Do NOT free pList (the physics system owns it).
3. A box that turns with the entity: test points in local space: m_pEntity->GetWorldTM().GetInverted().TransformPoint(p), then AABB::IsContainPoint.
4. Entities without physics too: SEntityProximityQuery q; q.box = box; gEnv->pEntitySystem->QueryProximity(q); then q.pEntities[i] for i < q.nCount.

### By id, name or class
about: Get one entity by id, by name, by class, or walk all of them
keywords: find, name, named, id, entityid, class, all, every, iterate, player, target, closest, nearest
1. By id: gEnv->pEntitySystem->GetEntity(EntityId).  By name: gEnv->pEntitySystem->FindEntityByName(""Name"").
2. All: IEntityItPtr it = gEnv->pEntitySystem->GetEntityIterator(); it->MoveFirst(); while (IEntity* p = it->Next()) { ... }  (slow: not every frame)
3. By class: gEnv->pEntitySystem->GetClassRegistry()->FindClass(""Name"") gives IEntityClass*; compare with pEntity->GetClass().
4. The local player in svfire: CLocalPlayerComponent::GetLocalPlayerId() (INVALID_ENTITYID when there is none).
",

            ["Transform and math"] = @"## Transform and math (verified from IEntity.h and CryMath, transform v2)
1. Up is +Z in CRYENGINE. Forward is +Y. Gravity is -Z.

### Position and rotation
about: Read and set an entity's position, rotation and whole transform
keywords: position, pos, move, moving, teleport, rotate, rotation, transform, place, location, worldpos, setpos
1. Position: m_pEntity->GetWorldPos() (world), GetPos() (relative to the parent). Move: SetPos(const Vec3&).
2. Rotation: GetWorldRotation() / GetRotation() return Quat; SetRotation(const Quat&). Angles: GetWorldAngles() returns Ang3 (radians).
3. Whole transform: const Matrix34& GetWorldTM(); SetWorldTM(const Matrix34&); GetLocalTM() / SetLocalTM().
4. Facing: GetForwardDir(). Up = GetWorldTM().GetColumn2(), right = GetColumn0().

### Local and world space
about: Convert points and directions between the entity's space and the world
keywords: local, world, space, offset, relative, inside, point, direction
1. Local point to world: GetWorldTM().TransformPoint(local). World to local: GetWorldTM().GetInverted().TransformPoint(world).
2. Directions only: TransformVector(v).

### Vectors, rotations and helpers
about: Vec3 / Quat / Matrix34 helpers, angles, clamp and lerp
keywords: vector, vec3, quat, matrix, angle, degrees, radians, distance, length, normalize, dot, cross, lerp, clamp, look, turn, spin, orbit, follow
1. Rotations: Quat::CreateRotationZ(yawRadians), Quat::CreateRotationVDir(dir) (looks along dir), Quat(Ang3(x, y, z)).
   Matrix: Matrix34::Create(Vec3(1.0f) /*scale*/, rot, pos). Degrees <-> radians: DEG2RAD(deg), RAD2DEG(rad).
2. Vec3: v.GetLength(), v.GetNormalizedSafe(), a.Dot(b), a.Cross(b), a.GetDistance(b), Vec3::CreateLerp(a, b, t). Clamp: crymath::clamp(x, lo, hi).
3. Boxes: AABB(min, max), box.GetCenter(), box.IsContainPoint(p). Spheres: Sphere(center, radius).
",

            ["Entity events"] = @"## Entity events (verified from IEntityBasicTypes.h, events v2)
1. Ask for several: GetEventMask() const override { return Cry::Entity::EEvent::Update | Cry::Entity::EEvent::Reset | Cry::Entity::EEvent::GameplayStarted; }
2. In ProcessEvent: switch (event.event) { case Cry::Entity::EEvent::Update: ... break; }
3. uint64 GetEventMask() does NOT compile (return type is Cry::Entity::EventFlags). ENTITY_EVENT_* names still compile but are old style.

### Event names
about: The real 5.7 event names and their parameters
keywords: event, events, update, reset, gameplay, start, started, level, loaded, remove, hidden, transformchanged, property
0. The game launcher (.exe) sends NO Reset; only Sandbox does. Start-of-game code also listens to GameplayStarted (Components 4b.14).
1. Update (frame time = event.fParam[0]), Reset (event.nParam[0] == 1 entering game mode, 0 leaving), GameplayStarted, LevelLoaded, LevelStarted,
   Initialize, Remove, TransformChanged, Hidden, Unhidden, EditorPropertyChanged, ChildAttached, AttachedToParent (nParam[0] = parent id),
   TimerExpired (nParam[0] = timer id).

### Collisions
about: React when the entity hits something
keywords: collision, collide, hit, touch, bump, impact, contact, crash
1. case Cry::Entity::EEvent::PhysicsCollision: const EventPhysCollision* pCollision = reinterpret_cast<const EventPhysCollision*>(event.nParam[0]);
   nParam[1] is 0 if we are the source, else 1. Use pCollision->pEntity[0/1], pt, n.
2. The entity needs physics (e.g. a rigid body) for collision events.

### Area events
about: Enter/leave events from an area shape
keywords: area, enter, entered, leave, left, inside, zone, shape
1. EntityEnteredThisArea / EntityLeftThisArea / EntityEnteredNearThisArea / EntityLeftNearThisArea need an area shape entity linked to this one.
2. For a simple box trigger use a physics box query instead (Finding entities).
",

            ["Characters and animation"] = @"## Characters and animation (verified from ICryAnimation.h, IAttachment.h and svfire's AnimationQueue, animation v2)
1. The character: ICharacterInstance* pChar = m_pEntity->GetCharacter(slot); check for nullptr.

### Animation components
about: Built-in animated mesh and Mannequin components
keywords: animated, mesh, character, mannequin, fragment, play, animation, cdf, model
1. CAnimatedMeshComponent (<DefaultComponents/Geometry/AnimatedMeshComponent.h>): SetCharacterFile(path), LoadFromDisk(), ResetObject(),
   PlayAnimation(Schematyc::AnyLowLevelAnimationName, bool bLoop), SetPlaybackSpeed(float).
2. CAdvancedAnimationComponent (Mannequin): ActivateContext, QueueFragment(name), SetTag(name, bool), SetMotionParameter, GetCharacter().

### Playing an animation
about: Start / stop an animation on a character in code (svfire's AnimationQueue way)
keywords: play, animation, animate, anim, start, stop, loop, walk, run, idle, blend, speed
1. const int id = pChar->GetIAnimationSet()->GetAnimIDByName(""run"");   // -1 = not found
   CryCharAnimationParams params; params.m_nLayerID = 0; params.m_fTransTime = 0.2f; params.m_fPlaybackSpeed = 1.0f;
   params.m_nFlags |= CA_LOOP_ANIMATION;   // looping
   pChar->GetISkeletonAnim()->StartAnimationById(id, params);
2. Stop: GetISkeletonAnim()->StopAnimationInLayer(layer, blendOutTime). Don't restart the same animation every frame (it stacks up).
3. Mixamo / imported characters face -Y: rotate 180 degrees (svfire uses a FacingYawOffset).

### Joints and attachments
about: Bone positions and character attachments
keywords: joint, bone, head, hand, skeleton, attachment, attach, socket, weapon, hide
1. int32 j = pChar->GetIDefaultSkeleton().GetJointIDByName(""mixamorig:Head""); QuatT local = pChar->GetISkeletonPose()->GetAbsJointByID(j);
   (svfire's characters are Mixamo rigs: mixamorig:Head, mixamorig:RightHand ... Older CRYENGINE samples use Bip01 names.)
   world = m_pEntity->GetSlotWorldTM(slot) * Matrix34(local).
2. IAttachment* pAtt = pChar->GetIAttachmentManager()->GetInterfaceByName(""weapon""); pAtt->HideAttachment(1); pAtt->ClearBinding().
",

            ["Audio"] = @"## Audio (verified from IEntityComponent.h, IAudioSystem.h, audio v2)
1. Trigger names come from the audio middleware project (ACE). A wrong name plays nothing, no error.

### Playing sounds
about: Play an audio trigger on an entity or globally
keywords: sound, sounds, audio, play, trigger, music, noise, sfx
1. On an entity: IEntityAudioComponent* pAudio = m_pEntity->GetOrCreateComponent<IEntityAudioComponent>();
   pAudio->ExecuteTrigger(CryAudio::StringToId(""trigger_name""));
2. Global: gEnv->pAudioSystem->ExecuteTrigger(CryAudio::StringToId(""trigger_name""));
3. Editor picker property: Schematyc::AudioTriggerName.

### Audio components
about: Built-in audio components
keywords: audio, parameter, switch, environment, listener, preload, volume
1. Namespace Cry::Audio::DefaultComponents (folder DefaultComponents/Audio): CTriggerComponent (Play(), Stop()), CParameterComponent (Set(float)),
   CSwitchStateComponent, CEnvironmentComponent (SetActive(bool)), CListenerComponent, CPreloadComponent (Load/Unload).
",

            ["Debug draw"] = @"## Debug draw (verified from IRenderAuxGeom.h and svfire, debug draw v2)
1. IRenderAuxGeom* pAux = gEnv->pRenderer ? gEnv->pRenderer->GetIRenderAuxGeom() : nullptr; if (!pAux) return;   (can be null)
2. In the EDITOR, updates keep coming when the viewport isn't drawing: draw at most once per rendered frame (keep the last frame id)
   or Sandbox runs out of memory. In game, only when a Debug Draw property is on. svfire's check (ProximityTrigger.cpp), int m_lastDrawFrame = -1:
     if (!gEnv->IsGameOrSimulation()) { const int frame = gEnv->pRenderer->GetFrameID(false); if (frame == m_lastDrawFrame) return; m_lastDrawFrame = frame; }

### Shapes and text
about: Lines, spheres, boxes and on-screen text
keywords: debug, draw, line, sphere, box, aabb, cone, cylinder, text, label, show, visualize, gizmo
1. pAux->DrawLine(a, ColorB(255,0,0), b, ColorB(255,0,0), 2.0f); DrawSphere(pos, radius, ColorB(...), false);
   DrawAABB(box, false, ColorB(...), eBBD_Faceted); DrawCone(pos, dir, radius, height, col); DrawCylinder(pos, dir, radius, height, col).
2. Text: IRenderAuxText::Draw2dLabel(x, y, 1.4f, ColorF(1,1,1,1), false, ""value %.2f"", v);
",

            ["Time"] = @"## Time (verified from ITimer.h and IEntity.h, time v2)
1. In ProcessEvent Update: const float frameTime = event.fParam[0];  (seconds since last frame). Speeds are per second: pos += velocity * frameTime.

### Clocks and timers
about: Game time, frame time, delays and countdowns
keywords: time, timer, delay, seconds, after, wait, cooldown, duration, countdown, every, interval, later
1. Anywhere: gEnv->pTimer->GetFrameTime(); game time: gEnv->pTimer->GetCurrTime(); real time: GetAsyncCurTime().
2. Simple timer: float m_timeLeft; subtract frameTime in Update, act at 0. No Sleep(), no std::thread for game logic.
3. Entity timer: SetTimer(timerId, milliseconds); event Cry::Entity::EEvent::TimerExpired with event.nParam[0] == timerId
   (add TimerExpired to GetEventMask). KillTimer(timerId) cancels.
",

            ["Schematyc types"] = @"## Schematyc types for properties and pins (verified from CrySchematyc headers + svfire, types v2)
1. Text: Schematyc::CSharedString (.c_str() to read). Never const char*, std::string or string on a pin/property.
2. Numbers: float, int, bool, Vec3, ColorF / ColorB.

### Limited numbers and pickers
about: Range limits and file / effect pickers for properties
keywords: range, limit, slider, positive, file, model, mesh, cgf, cdf, material, particle, texture, picker, path, effect
1. Range limited: Schematyc::Range<0, 100> m_value = 10.0f; Positive: Schematyc::PositiveFloat.
2. File pickers: Schematyc::GeomFileName (.cgf), CharacterFileName (.cdf), MaterialFileName, ParticleEffectName, TextureFileName,
   AudioTriggerName, AnyLowLevelAnimationName. Read with .value.

### Entity and dropdown properties
about: Pick another entity in the editor; dropdown (enum) and struct properties
keywords: entity, target, other, link, pick, dropdown, enum, mode, choice, option, struct, settings, group
1. Another entity: Schematyc::ExplicitEntityId (svfire uses it a lot); convert with static_cast<EntityId>(m_target).
2. Dropdown: enum class EMode { A, B }; plus a free ReflectType(Schematyc::CTypeDesc<EMode>& desc) with desc.SetGUID and desc.AddConstant(EMode::A, ""A"", ""A"").
3. Struct property: struct SMySettings with its own ReflectType (SetGUID + AddMember) and operator==.
",

            ["svfire API"] = @"## svfire API: global graph calls from C++ (verified from svfire's Components/GlobalNodes.h and InputNodes.cpp)
1. Look for an EXISTING node before writing new code: every svfire global graph node has a C++ call in Components/GlobalNodes.h,
   Nodes::<Group>::<Node>(...). Include it with #include ""GlobalNodes.h"" (from Components) or ""Components/GlobalNodes.h"".
2. Groups: Animations, Characters, Console, Graphics, Vegetation, DebugLog, Doors, Types, Standard, Level, Maps, Range, Input, Players,
   String, NamedSignals, Abilities, Audio, Voice, Missions, Skills, Vehicles, GameTokens, GameplayTeams, InteractiveObjects,
   UIUtilities, WeaponAttachments, Animals, Mud, WorldSave.
3. Examples: Nodes::Doors::OpenDoor(doorId); Nodes::GameTokens::SetFloat(""Health"", 100.0f); Nodes::Input::IsUsingController();
   Text pins = const char*, entity pins = EntityId, a first output like Found / Success = the bool return, other outputs = reference parameters.
4. A component's own nodes are public functions on it: pEntity->GetComponent<CDoorComponent>()->OpenDoor();

### Your own module
about: New global graph calls grouped in a module, not on a component
keywords: global, module, group, free function, no component, without component, standalone
1. A module GUID constant, the module, then functions in its scope (svfire's InputNodes.cpp does this):
     namespace MyNodes
     {
     constexpr CryGUID g_myModuleGuid = ""{NEW-GUID}""_cry_guid;
     bool DoThing(const Schematyc::CSharedString& name) { ... }
     void Register(Schematyc::IEnvRegistrar& registrar)
     {
         registrar.RootScope().Register(SCHEMATYC_MAKE_ENV_MODULE(g_myModuleGuid, ""My Group""));
         Schematyc::CEnvRegistrationScope scope = registrar.Scope(g_myModuleGuid);
         {
             auto pFunction = SCHEMATYC_MAKE_ENV_FUNCTION(&DoThing, ""{NEW-GUID}""_cry_guid, ""Do Thing"");
             pFunction->SetDescription(""What it does"");
             pFunction->BindOutput(0, 'ok__', ""Success"");
             pFunction->BindInput(1, 'name', ""Name"");
             scope.Register(pFunction);
         }
     }
     }
     CRY_STATIC_AUTO_REGISTER_FUNCTION(&MyNodes::Register);
2. Free functions in a NAMED namespace (uber file, Components 4b.13). Text parameters: const Schematyc::CSharedString&.
3. svfire keeps a C++ call for every global node in GlobalNodes.h (declared there, defined at the end of your .cpp in namespace Nodes::MyGroup).
",

            ["Strings and containers"] = @"## Strings and containers
1. CRYENGINE has its own string type: string (CryString). Use it for engine text.
2. std::vector and std::unordered_map are fine to use.
",
        };
    }
}
