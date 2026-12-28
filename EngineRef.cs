// CinderCode Forge - Copyright (C) 2026 Gform
// SPDX-License-Identifier: GPL-3.0-or-later. Additional terms (keep the credit, mark changes): see NOTICE.md

using System.Text;
using System.Text.RegularExpressions;

namespace CppSnippetPad
{
    /// <summary>
    /// "Engine reference": looks up REAL code in your own copies of the engine / game code folders
    /// (e.g. Ecode and Gcode) and hands the matching declarations to the AI, so it copies real
    /// functions instead of guessing them.
    ///
    /// How it works:
    ///  1. Index (once, saved to disk): scan every .h file in the folders (and .cpp files in folders marked "|cpp"),
    ///     note where each class/struct/enum is declared, where each function is declared, and (in .cpp) written out.
    ///  2. Per question: take the names and words from the question (+ type names from your code),
    ///     find the best matching declarations, and cut out those code pieces (up to MaxChars).
    /// </summary>
    public static class EngineRef
    {
        /// <summary>Most characters of real code sent with one question.</summary>
        public const int MaxChars = 6000;

        // ---------------------------------------------------------
        //  settings
        // ---------------------------------------------------------
        private static string SettingsDir =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "CppSnippetPad");
        private static string FoldersFile => Path.Combine(SettingsDir, "ai-ref-folders.txt");
        private static string IndexFile =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "CppSnippetPad", "engine-ref-index.txt");

        /// <summary>Sub folders that are skipped while scanning (third-party code, editor, build output...).</summary>
        public static readonly string[] SkipFolders =
        {
            "SDKs", "Libs", "Tools", "Sandbox", "CryManaged", "Launcher", "3rdParty", "ThirdParty",
            ".vs", "bin", "obj", "Solutions", "solutions_cmake", "cs",
        };

        /// <summary>
        /// Each entry is a folder path, optionally ending in "|cpp" = also read its .cpp files
        /// (whole function bodies — use this for your own code, e.g. Code\Sandbox\Plugins).
        /// </summary>
        public static List<string> Folders
        {
            get
            {
                try
                {
                    return File.Exists(FoldersFile)
                        ? File.ReadAllLines(FoldersFile).Select(l => l.Trim()).Where(l => l.Length > 0).ToList()
                        : new List<string>();
                }
                catch { return new List<string>(); }
            }
            set
            {
                try { Directory.CreateDirectory(SettingsDir); File.WriteAllLines(FoldersFile, value ?? new List<string>()); }
                catch { /* not important */ }
            }
        }

        public const string CppFlag = "|cpp";
        public static string PathOf(string entry) => entry.EndsWith(CppFlag, StringComparison.OrdinalIgnoreCase) ? entry.Substring(0, entry.Length - CppFlag.Length) : entry;
        public static bool WantsCpp(string entry) => entry.EndsWith(CppFlag, StringComparison.OrdinalIgnoreCase);

        // ---------------------------------------------------------
        //  the index
        // ---------------------------------------------------------
        // Type = class/struct/enum.  Def = a whole function written out in a .cpp.  Func = a declaration line.
        private enum Kind { Type = 0, Def = 1, Func = 2 }

        private sealed class Hit
        {
            public int File;        // index into _files
            public int Line;        // 0-based line number
            public Kind Kind;
            public string Owner;    // class the function is declared in ("" if none)
        }

        private static readonly object _lock = new();
        private static List<string> _files = new();
        private static Dictionary<string, List<Hit>> _names = new(StringComparer.OrdinalIgnoreCase);   // name -> where
        private static Dictionary<string, HashSet<string>> _parts = new(StringComparer.OrdinalIgnoreCase); // "impulse" -> AddImpulse, ...
        private static Dictionary<string, string> _realName = new(StringComparer.OrdinalIgnoreCase);       // lower -> real case
        private static string _indexedFor;   // the folder list the index was made for

        public static bool HasIndex { get { lock (_lock) return _files.Count > 0 && _indexedFor == FolderKey(Folders); } }
        public static string IndexInfo { get { lock (_lock) return _files.Count == 0 ? "no index yet" : $"{_files.Count} header files, {_names.Count} names"; } }

        private static string FolderKey(List<string> folders) => string.Join("|", folders.Select(f => f.TrimEnd('\\', '/').ToLowerInvariant()));

        private static readonly Regex TypeDecl = new(@"^\s*(?:template\s*<[^>]*>\s*)?(class|struct|enum(?:\s+class)?|interface)\s+(?:[A-Z_]+_API\s+)?(?:alignas\([^)]*\)\s+)?([A-Za-z_]\w{2,})\s*(?:final\s*)?(?::|\{|$)", RegexOptions.Compiled);
        private static readonly Regex UsingDecl = new(@"^\s*(?:typedef\s+.+\s+|using\s+)([A-Za-z_]\w{2,})\s*(?:=|;)", RegexOptions.Compiled);
        private static readonly Regex FuncDecl = new(@"(?:^|[\s\*&:>])([A-Za-z_]\w{2,})\s*\(", RegexOptions.Compiled);
        private static readonly Regex Macro = new(@"^\s*#\s*define\s+([A-Za-z_]\w{2,})", RegexOptions.Compiled);

        private static readonly HashSet<string> NotNames = new(StringComparer.OrdinalIgnoreCase)
        {
            "if","for","while","switch","return","sizeof","defined","static_cast","reinterpret_cast","const_cast","dynamic_cast",
            "decltype","alignof","assert","CRY_ASSERT","CRY_ASSERT_MESSAGE","override","const","void","float","int","bool","char",
            "unsigned","signed","double","static","virtual","inline","explicit","operator","template","typename","class","struct",
            "enum","namespace","public","private","protected","true","false","nullptr","this","new","delete","auto","uint8","uint16",
            "uint32","uint64","int8","int16","int32","int64","string","std","include","pragma","once","else","case","default","break",
            "continue","throw","catch","try","noexcept","final","friend","mutable","volatile","extern","typedef","using","union",
            "ILINE","inline","NO_INLINE","CRY_FORCE_INLINE","UNUSED","IF","PREFAST_SUPPRESS_WARNING",
        };

        /// <summary>Builds the index for the current folders and saves it. progress gets a short status text.</summary>
        public static void Rebuild(IProgress<string> progress, CancellationToken ct)
        {
            var files = new List<string>();
            var names = new Dictionary<string, List<Hit>>(StringComparer.OrdinalIgnoreCase);

            foreach (var entry in Folders)
                if (Directory.Exists(PathOf(entry)))
                    CollectHeaders(PathOf(entry), files, ct, WantsCpp(entry));
            files = files.Distinct(StringComparer.OrdinalIgnoreCase).ToList();

            for (int fi = 0; fi < files.Count; fi++)
            {
                ct.ThrowIfCancellationRequested();
                if (fi % 200 == 0) progress?.Report($"Indexing engine code... {fi} of {files.Count} files");
                string[] lines;
                try { lines = File.ReadAllLines(files[fi]); } catch { continue; }
                IndexFileLines(fi, lines, names, files[fi].EndsWith(".cpp", StringComparison.OrdinalIgnoreCase));
            }

            lock (_lock)
            {
                _files = files;
                SetNames(names);
                _indexedFor = FolderKey(Folders);
            }
            Save();
            progress?.Report($"Engine reference ready: {files.Count} header files, {names.Count} names");
        }

        private static void CollectHeaders(string dir, List<string> files, CancellationToken ct, bool cpp)
        {
            ct.ThrowIfCancellationRequested();
            try
            {
                foreach (var f in Directory.EnumerateFiles(dir, "*.h"))
                    files.Add(f);
                if (cpp)
                    foreach (var f in Directory.EnumerateFiles(dir, "*.cpp"))
                        files.Add(f);
                foreach (var sub in Directory.EnumerateDirectories(dir))
                {
                    string name = Path.GetFileName(sub);
                    if (SkipFolders.Any(s => s.Equals(name, StringComparison.OrdinalIgnoreCase))) continue;
                    CollectHeaders(sub, files, ct, cpp);
                }
            }
            catch (UnauthorizedAccessException) { }
            catch (IOException) { }
        }

        private static void IndexFileLines(int fi, string[] lines, Dictionary<string, List<Hit>> names, bool isCpp)
        {
            // loose brace tracking, only to know which class a function line sits in
            var owners = new Stack<(string name, int depth)>();
            string pendingType = null;
            int depth = 0;
            int nsDepth = 0;          // brace depth of the namespace we are in (0 = none)
            bool pendingNs = false;
            bool inBlockComment = false;

            for (int li = 0; li < lines.Length; li++)
            {
                string line = lines[li];

                // strip comments
                if (inBlockComment)
                {
                    int end = line.IndexOf("*/", StringComparison.Ordinal);
                    if (end < 0) continue;
                    line = line.Substring(end + 2);
                    inBlockComment = false;
                }
                int bc = line.IndexOf("/*", StringComparison.Ordinal);
                if (bc >= 0)
                {
                    int end = line.IndexOf("*/", bc + 2, StringComparison.Ordinal);
                    if (end < 0) { line = line.Substring(0, bc); inBlockComment = true; }
                    else line = line.Remove(bc, end + 2 - bc);
                }
                int lc = line.IndexOf("//", StringComparison.Ordinal);
                if (lc >= 0) line = line.Substring(0, lc);
                if (line.Trim().Length == 0) continue;

                var m = Macro.Match(line);
                if (m.Success) { Add(names, m.Groups[1].Value, fi, li, Kind.Func, ""); continue; }

                m = TypeDecl.Match(line);
                bool isTypeLine = false;
                if (m.Success && !line.TrimEnd().EndsWith(";"))
                {
                    string tn = m.Groups[2].Value;
                    if (!NotNames.Contains(tn))
                    {
                        Add(names, tn, fi, li, Kind.Type, "");
                        pendingType = tn;
                        isTypeLine = true;
                    }
                }
                else
                {
                    m = UsingDecl.Match(line);
                    if (m.Success && !NotNames.Contains(m.Groups[1].Value))
                        Add(names, m.Groups[1].Value, fi, li, Kind.Type, "");
                }

                // In a .cpp, a function DEFINITION starts outside any function body: at namespace level or directly in a class.
                bool cppTopLevel = isCpp && (depth == nsDepth || (owners.Count > 0 && depth == owners.Peek().depth));
                if (isCpp && Regex.IsMatch(line, @"^\s*namespace\b") && !line.Contains(';')) pendingNs = true;

                // function names on declaration-looking lines (inside a class, or ending with ; or { or ), or a .cpp definition start)
                string tail = line.TrimEnd();
                bool candidate = isCpp
                    ? cppTopLevel && !tail.EndsWith(";")
                    : owners.Count > 0 || tail.EndsWith(";") || tail.EndsWith("{") || tail.EndsWith(")");
                if (!isTypeLine && candidate)
                {
                    string t = line.TrimStart();
                    // "x = Foo(...)" or "p->Foo(...)" is a call; "Foo(int a = 0)" and "Foo() = 0;" are declarations
                    int par = t.IndexOf('(');
                    int eq = t.IndexOf(" = ", StringComparison.Ordinal);
                    int arrow = t.IndexOf("->", StringComparison.Ordinal);
                    bool looksLikeCall = t.StartsWith("return ") || t.StartsWith("if") || t.StartsWith("for") || t.StartsWith("while") || t.StartsWith("#")
                                         || (eq >= 0 && (par < 0 || eq < par)) || (arrow >= 0 && (par < 0 || arrow < par));
                    if (!looksLikeCall)
                    {
                        var fm = FuncDecl.Match(line);
                        if (fm.Success && !NotNames.Contains(fm.Groups[1].Value))
                        {
                            if (!isCpp)
                                Add(names, fm.Groups[1].Value, fi, li, Kind.Func, owners.Count > 0 ? owners.Peek().name : "");
                            else
                                Add(names, fm.Groups[1].Value, fi, li, Kind.Def, OwnerFromDefinition(line, fm.Groups[1].Value));
                        }
                    }
                }

                // braces
                foreach (char c in line)
                {
                    if (c == '{')
                    {
                        depth++;
                        if (pendingType != null) { owners.Push((pendingType, depth)); pendingType = null; }
                        else if (pendingNs) { nsDepth = depth; pendingNs = false; }
                    }
                    else if (c == '}')
                    {
                        while (owners.Count > 0 && owners.Peek().depth >= depth) owners.Pop();
                        depth = Math.Max(0, depth - 1);
                        if (nsDepth > depth) nsDepth = depth;
                    }
                    else if (c == ';' && pendingType != null && !isTypeLine) pendingType = null;   // forward declaration
                }
            }
        }

        /// <summary>"bool CImageEditor::WriteTiff(" -> "CImageEditor".</summary>
        private static string OwnerFromDefinition(string line, string func)
        {
            var m = Regex.Match(line, @"([A-Za-z_]\w*)\s*::\s*" + Regex.Escape(func) + @"\s*\(");
            return m.Success ? m.Groups[1].Value : "";
        }

        private static void Add(Dictionary<string, List<Hit>> names, string name, int fi, int li, Kind kind, string owner)
        {
            if (!names.TryGetValue(name, out var list)) names[name] = list = new List<Hit>();
            if (list.Count >= 40) return;   // very common names: keep the first 40 places only
            list.Add(new Hit { File = fi, Line = li, Kind = kind, Owner = owner ?? "" });
        }

        private static void SetNames(Dictionary<string, List<Hit>> names)
        {
            _names = names;
            _parts = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);
            _realName = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var name in names.Keys)
            {
                _realName[name] = name;
                foreach (var p in SplitCamel(name))
                {
                    if (p.Length < 3) continue;
                    if (!_parts.TryGetValue(p, out var set)) _parts[p] = set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    set.Add(name);
                }
            }
        }

        /// <summary>"AddImpulse" -> add, impulse.  "IPhysicalEntity" -> physical, entity.  "GetOrCreateComponent" -> get, or, create, component.</summary>
        private static IEnumerable<string> SplitCamel(string name)
        {
            foreach (Match m in Regex.Matches(name, @"[A-Z]?[a-z]+|[0-9]+"))
                yield return m.Value.ToLowerInvariant();
        }

        // ---------------------------------------------------------
        //  save / load the index
        // ---------------------------------------------------------
        private static void Save()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(IndexFile));
                using var w = new StreamWriter(IndexFile, false, Encoding.UTF8);
                lock (_lock)
                {
                    w.WriteLine("V2\t" + _indexedFor);
                    foreach (var f in _files) w.WriteLine("F\t" + f);
                    foreach (var kv in _names)
                        foreach (var h in kv.Value)
                            w.WriteLine("H\t" + kv.Key + "\t" + h.File + "\t" + h.Line + "\t" + (int)h.Kind + "\t" + h.Owner);
                }
            }
            catch { /* not important — it just rebuilds next time */ }
        }

        /// <summary>Loads the saved index if it was made for the current folders. Returns true if usable.</summary>
        public static bool TryLoad()
        {
            if (HasIndex) return true;
            try
            {
                if (!File.Exists(IndexFile)) return false;
                var files = new List<string>();
                var names = new Dictionary<string, List<Hit>>(StringComparer.OrdinalIgnoreCase);
                string key = null;
                foreach (var line in File.ReadLines(IndexFile))
                {
                    var p = line.Split('\t');
                    if (p[0] == "V2") key = p.Length > 1 ? p[1] : "";
                    else if (p[0] == "F" && p.Length > 1) files.Add(p[1]);
                    else if (p[0] == "H" && p.Length >= 5)
                    {
                        if (!names.TryGetValue(p[1], out var list)) names[p[1]] = list = new List<Hit>();
                        list.Add(new Hit { File = int.Parse(p[2]), Line = int.Parse(p[3]), Kind = (Kind)int.Parse(p[4]), Owner = p.Length > 5 ? p[5] : "" });
                    }
                }
                if (key != FolderKey(Folders) || files.Count == 0) return false;
                lock (_lock)
                {
                    _files = files;
                    SetNames(names);
                    _indexedFor = key;
                }
                return true;
            }
            catch { return false; }
        }

        // ---------------------------------------------------------
        //  lookup for one question
        // ---------------------------------------------------------
        private static readonly HashSet<string> StopWords = new(StringComparer.OrdinalIgnoreCase)
        {
            "this","that","with","what","does","have","from","your","into","make","need","code","here","there","then","when",
            "want","they","them","will","would","should","could","about","just","like","how","why","please","explain","write",
            "simple","words","step","show","give","using","used","does","work","something","thing","things","some","only","also",
            "game","cryengine","engine","component","components","function","class","file","files","project","help","fix",
        };

        /// <summary>
        /// The real-code pieces for this question, ready to send (empty if nothing matched or no index).
        /// "question" = what you typed. "code" = the code sent with it (only its type names are used).
        /// </summary>
        public static string Lookup(string question, string code)
        {
            lock (_lock)
            {
                if (_files.Count == 0) return "";

                var scores = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
                void Score(string name, int s) { scores[name] = (scores.TryGetValue(name, out int old) ? old : 0) + s; }

                // 1) exact names written in the question (AddImpulse, IPhysicalEntity, CPointLightComponent...)
                foreach (Match m in Regex.Matches(question ?? "", @"[A-Za-z_]\w{3,}"))
                    if (_names.ContainsKey(m.Value) && !StopWords.Contains(m.Value)) Score(m.Value, 100);

                // 2) type names used in the code you sent (C/I/S/E + Capital, or any Capitalised name the index knows)
                foreach (Match m in Regex.Matches(code ?? "", @"\b[A-Z]\w{3,}\b"))
                    if (_names.TryGetValue(m.Value, out var hits) && hits.Any(h => h.Kind == Kind.Type)) Score(m.Value, 40);

                // 3) plain words -> names made of those words ("add impulse" -> AddImpulse)
                var words = Regex.Matches((question ?? "").ToLowerInvariant(), @"[a-z]{3,}")
                                 .Select(m => m.Value).Where(w => !StopWords.Contains(w)).Distinct().ToList();
                var byWords = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
                foreach (var w in words)
                {
                    string stem = w.EndsWith("s") && w.Length > 4 ? w.Substring(0, w.Length - 1) : w;
                    if (!_parts.TryGetValue(stem, out var set) && !_parts.TryGetValue(w, out set)) continue;
                    if (set.Count > 400) continue;   // word too common to be useful ("get", "set"...)
                    foreach (var n in set) byWords[n] = (byWords.TryGetValue(n, out int c) ? c : 0) + 1;
                }
                var rare = new HashSet<string>(StringComparer.OrdinalIgnoreCase);   // names holding a rare word ("tiff")
                foreach (var w in words)
                    if (_parts.TryGetValue(w, out var set) && set.Count <= 15) rare.UnionWith(set);
                foreach (var kv in byWords)
                {
                    int parts = SplitCamel(kv.Key).Count();
                    if (kv.Value >= 2) Score(kv.Key, 30 * kv.Value + (kv.Value == parts ? 20 : 0));
                    else if (rare.Contains(kv.Key)) Score(kv.Key, 15);
                    else if (words.Count == 1) Score(kv.Key, 5);
                }

                // your own written-out functions are the best examples
                foreach (var name in scores.Keys.ToList())
                    if (_names.TryGetValue(name, out var hs) && hs.Any(h => h.Kind == Kind.Def)) Score(name, 15);

                if (scores.Count == 0) return "";

                // 4) cut out the code, best first, until the space is used
                var sb = new StringBuilder();
                var done = new HashSet<string>();
                foreach (var kv in scores.OrderByDescending(k => k.Value).ThenBy(k => k.Key.Length).Take(40))
                {
                    if (!_names.TryGetValue(kv.Key, out var hits)) continue;
                    // types first, then declarations inside a class
                    foreach (var h in hits.OrderBy(h => h.Kind).ThenBy(h => h.Owner.Length == 0 ? 1 : 0).Take(2))
                    {
                        string id = h.File + ":" + (h.Kind == Kind.Type ? h.Line : -1) + ":" + h.Owner + ":" + kv.Key;
                        if (!done.Add(id)) continue;
                        string piece = Piece(h, kv.Key);
                        if (piece == null) continue;
                        if (sb.Length + piece.Length > MaxChars)
                        {
                            if (sb.Length > MaxChars / 2) return Wrap(sb);
                            continue;
                        }
                        sb.Append(piece);
                    }
                }
                return sb.Length == 0 ? "" : Wrap(sb);
            }
        }

        private static string Wrap(StringBuilder sb) =>
            "# REAL CRYENGINE CODE (copied from your own engine/game folders — these classes and functions really exist)\n" +
            "Only use engine classes and functions that are in this code or in the guide above.\n\n" + sb;

        /// <summary>The code piece for one hit: a whole (shortened) class/struct for a type, the declaration line for a function.</summary>
        private static string Piece(Hit h, string name)
        {
            string path = _files[h.File];
            string[] lines;
            try { lines = File.ReadAllLines(path); } catch { return null; }
            if (h.Line >= lines.Length) return null;

            var sb = new StringBuilder();
            sb.Append("// ").Append(ShortPath(path)).Append(h.Owner.Length > 0 && h.Kind != Kind.Type ? "  (in " + h.Owner + ")" : "").Append('\n');

            if (h.Kind == Kind.Type)
            {
                // from the declaration to its closing brace, without comment-only / empty lines, max 45 lines
                int depth = 0, kept = 0;
                bool opened = false;
                for (int i = h.Line; i < lines.Length && kept < 45; i++)
                {
                    string l = lines[i];
                    string t = l.Trim();
                    if (t.Length == 0 || t.StartsWith("//") || t.StartsWith("*") || t.StartsWith("/*")) continue;
                    sb.Append(l.TrimEnd().Replace("\t", "    ")).Append('\n');
                    kept++;
                    foreach (char c in l)
                    {
                        if (c == '{') { depth++; opened = true; }
                        else if (c == '}') depth--;
                    }
                    if (opened && depth <= 0) break;
                    if (!opened && t.EndsWith(";")) break;
                }
                if (kept >= 45) sb.Append("    // ... (rest of ").Append(name).Append(" left out)\n");
            }
            else if (h.Kind == Kind.Def)
            {
                // a whole function from a .cpp (your own code = a working example), max 60 lines
                int depth = 0, kept = 0;
                bool opened = false;
                for (int i = h.Line; i < lines.Length && kept < 60; i++)
                {
                    string l = lines[i];
                    if (l.Trim().Length == 0) continue;
                    sb.Append(l.TrimEnd().Replace("\t", "    ")).Append('\n');
                    kept++;
                    foreach (char c in l)
                    {
                        if (c == '{') { depth++; opened = true; }
                        else if (c == '}') depth--;
                    }
                    if (opened && depth <= 0) break;
                }
                if (kept >= 60) sb.Append("    // ... (rest of ").Append(name).Append(" left out)\n");
            }
            else
            {
                // the declaration line, plus following lines while the parameter list is still open
                int open = 0;
                for (int i = h.Line; i < lines.Length && i < h.Line + 6; i++)
                {
                    string l = lines[i];
                    sb.Append(l.TrimEnd().Replace("\t", "    ")).Append('\n');
                    foreach (char c in l) { if (c == '(') open++; else if (c == ')') open--; }
                    if (open <= 0) break;
                }
            }
            sb.Append('\n');
            return sb.ToString();
        }

        /// <summary>Path from the "Code" folder down (or from the reference folder), so it reads like an include path.</summary>
        private static string ShortPath(string path)
        {
            foreach (var entry in Folders)
            {
                string root = PathOf(entry);
                if (path.StartsWith(root, StringComparison.OrdinalIgnoreCase))
                {
                    string rel = path.Substring(root.Length).TrimStart('\\', '/');
                    return Path.GetFileName(root.TrimEnd('\\', '/')) + "/" + rel.Replace('\\', '/');
                }
            }
            return path;
        }
    }
}
