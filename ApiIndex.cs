// CinderCode Forge - Copyright (C) 2026 Gform
// SPDX-License-Identifier: GPL-3.0-or-later. Additional terms (keep the credit, mark changes): see NOTICE.md

using System.Text;
using System.Text.RegularExpressions;

namespace CppSnippetPad
{
    /// <summary>
    /// The REAL API, read from your engine and game source headers: every class/struct with its bases,
    /// methods (with signatures) and fields. Not a compiler - a fast header reader (about 1000 engine
    /// headers in a few seconds) that is good enough to say "CPointLightComponent has no TurnOn(); it has Enable(bool)".
    ///  - the checker uses it to find calls to functions / headers that don't exist
    ///  - the AI gets the real methods of the classes a question is about
    /// Engine part: CryCommon + CryDefaultEntities (+ plugin Interface folders), read once per run.
    /// Game part: your game Code folder's .h files, re-read when one of them changes.
    /// </summary>
    public sealed class ApiClass
    {
        public string Full = "", Name = "", File = "";
        public bool FromGame;
        public bool Arrow;                  // has operator-> (smart pointer): members belong to another class
        public List<string> Bases = new();
        public Dictionary<string, List<ApiMethod>> Methods = new(StringComparer.Ordinal);
        public Dictionary<string, ApiField> Fields = new(StringComparer.Ordinal);
    }

    public sealed class ApiMethod
    {
        public string Sig = "", Ret = "", Access = "public";
        public bool Static;
    }

    public sealed class ApiField
    {
        public string Type = "", Access = "public";
    }

    public sealed class ApiIndex
    {
        public readonly Dictionary<string, ApiClass> Classes = new(StringComparer.Ordinal);
        public readonly Dictionary<string, List<ApiClass>> BySimpleName = new(StringComparer.Ordinal);
        public readonly HashSet<string> Macros = new(StringComparer.Ordinal);
        /// <summary>header file name -> include paths it can be reached by (for "did you mean")</summary>
        public readonly Dictionary<string, List<string>> HeaderNames = new(StringComparer.OrdinalIgnoreCase);
        public readonly List<string> IncludeRoots = new();
        public int HeaderCount;

        // =========================================================
        //  the shared index (engine + game), built in the background
        // =========================================================
        private static ApiIndex _engine, _game, _merged;
        private static string _engineRoot, _gameRoot;
        private static DateTime _gameStamp, _lastGameScan = DateTime.MinValue;
        private static Task _building;
        private static readonly object _lock = new();
        public static string Status { get; private set; } = "not built";
        /// <summary>Raised (on a background thread) when a new index is ready.</summary>
        public static event Action Ready;

        /// <summary>
        /// The engine Code folder (…\CRYENGINE_Source-5.7.1\Code): set in AI > Code index..., or worked out from the
        /// Editor plugins save place (…\Code\Sandbox\Plugins).
        /// </summary>
        public static string EngineCodeFolder
        {
            get
            {
                // the real engine (Project folders) comes first: read only from the real project
                try
                {
                    string real = SaveTargets.RealEngine;
                    if (!string.IsNullOrWhiteSpace(real) && Directory.Exists(Path.Combine(real, "Code", "CryEngine", "CryCommon")))
                        return Path.Combine(real, "Code");
                }
                catch { }
                string f = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "CppSnippetPad", "engine-code.txt");
                try { if (File.Exists(f)) { string v = File.ReadAllText(f).Trim(); if (Directory.Exists(v)) return v; } } catch { }
                string plugins = SaveTargets.EditorPlugins;
                if (!string.IsNullOrEmpty(plugins))
                {
                    var d = new DirectoryInfo(plugins);
                    for (int i = 0; i < 3 && d != null; i++, d = d.Parent)
                        if (Directory.Exists(Path.Combine(d.FullName, "CryEngine", "CryCommon"))) return d.FullName;
                }
                return null;
            }
            set
            {
                try
                {
                    string f = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "CppSnippetPad", "engine-code.txt");
                    Directory.CreateDirectory(Path.GetDirectoryName(f));
                    File.WriteAllText(f, value ?? "");
                }
                catch { }
                lock (_lock) { _engine = null; _merged = null; }
            }
        }

        /// <summary>The current index, or null while it is still being built (then a build is started).</summary>
        public static ApiIndex Current
        {
            get
            {
                lock (_lock)
                {
                    string eng = EngineCodeFolder, game = SaveTargets.ReadGameSource;
                    bool engineStale = _engine == null || _engineRoot != eng;
                    // game headers change while you work: look at their dates at most every 5 seconds
                    bool lookAtGame = (DateTime.UtcNow - _lastGameScan).TotalSeconds >= 5;
                    if (lookAtGame) _lastGameScan = DateTime.UtcNow;
                    bool gameStale = _game == null || _gameRoot != game ||
                                     (lookAtGame && game != null && Directory.Exists(game) && NewestHeader(game) != _gameStamp);
                    if ((engineStale || gameStale) && (_building == null || _building.IsCompleted) && (eng != null || game != null))
                        _building = Task.Run(() => Build(eng, game, engineStale));
                    return _merged;
                }
            }
        }

        /// <summary>AI > Rebuild code index.</summary>
        public static void Rebuild()
        {
            lock (_lock) { _engine = null; _game = null; }
            _ = Current;
        }

        private static void Build(string eng, string game, bool engineToo)
        {
            try
            {
                var sw = System.Diagnostics.Stopwatch.StartNew();
                ApiIndex e = null;
                lock (_lock) e = engineToo ? null : _engine;
                if (e == null)
                {
                    Status = "reading engine headers...";
                    e = new ApiIndex();
                    if (eng != null && Directory.Exists(eng))
                    {
                        string common = Path.Combine(eng, "CryEngine", "CryCommon");
                        string defEnt = Path.Combine(eng, "CryPlugins", "CryDefaultEntities", "Module");
                        string plugins = Path.Combine(eng, "CryPlugins");
                        e.IncludeRoots.AddRange(new[] { common, defEnt, plugins, Path.Combine(eng, "CryEngine"), eng }.Where(Directory.Exists));
                        e.AddFolder(common, common, false);
                        e.AddFolder(defEnt, defEnt, false);
                        if (Directory.Exists(plugins))
                            foreach (var inter in Directory.GetDirectories(plugins, "Interface", SearchOption.AllDirectories))
                                e.AddFolder(inter, plugins, false);

                        // the engine's own Qt SDK (Code/SDKs/Qt/...): editor plugin code is checked against the real Qt
                        string qt = QtIncludeFolder(eng);
                        if (qt != null)
                        {
                            Status = "reading Qt SDK headers...";
                            e.IncludeRoots.Add(qt);
                            QtInclude = qt;
                            foreach (var mod in QtModules)
                            {
                                string mf = Path.Combine(qt, mod);
                                if (Directory.Exists(mf)) e.AddFolder(mf, qt, false, recursive: false);   // not the <version>/private headers
                            }
                        }
                    }
                }
                Status = "reading game headers...";
                var g = new ApiIndex();
                DateTime stamp = DateTime.MinValue;
                if (game != null && Directory.Exists(game))
                {
                    g.IncludeRoots.Add(game);
                    g.AddFolder(game, game, true);
                    stamp = NewestHeader(game);
                }
                var merged = Merge(e, g);
                lock (_lock)
                {
                    _engine = e; _engineRoot = eng;
                    _game = g; _gameRoot = game; _gameStamp = stamp;
                    _merged = merged;
                }
                Status = $"{merged.Classes.Count} classes from {merged.HeaderCount} headers ({sw.Elapsed.TotalSeconds:0.0}s)";
                Ready?.Invoke();
            }
            catch (Exception ex) { Status = "index failed: " + ex.Message; }
        }

        /// <summary>Qt modules read from the SDK (public headers only).</summary>
        public static readonly string[] QtModules = { "QtCore", "QtGui", "QtWidgets" };

        /// <summary>The Qt include folder that was read (null when the engine has no Qt SDK).</summary>
        public static string QtInclude { get; private set; }

        /// <summary>
        /// The engine's Qt include folder: Code/SDKs/Qt/&lt;version&gt;/[Qt/|&lt;compiler&gt;/]include, the one that has QtWidgets/qwidget.h.
        /// (5.7.1 with PySide: SDKs/Qt/5.12.3_pyside2/Qt/include.)
        /// </summary>
        public static string QtIncludeFolder(string engineCode)
        {
            try
            {
                string sdk = Path.Combine(engineCode, "SDKs", "Qt");
                if (!Directory.Exists(sdk)) return null;
                bool Good(string inc) => File.Exists(Path.Combine(inc, "QtWidgets", "qwidget.h"));
                foreach (var ver in Directory.GetDirectories(sdk).OrderByDescending(d => d, StringComparer.OrdinalIgnoreCase))
                {
                    if (Good(Path.Combine(ver, "include"))) return Path.Combine(ver, "include");
                    foreach (var sub in Directory.GetDirectories(ver))
                        if (Good(Path.Combine(sub, "include"))) return Path.Combine(sub, "include");
                }
            }
            catch { }
            return null;
        }

        private static DateTime NewestHeader(string folder)
        {
            try
            {
                return Directory.EnumerateFiles(folder, "*.h", SearchOption.AllDirectories)
                                .Where(f => !f.Contains("ThirdParty", StringComparison.OrdinalIgnoreCase))
                                .Select(File.GetLastWriteTimeUtc).DefaultIfEmpty(DateTime.MinValue).Max();
            }
            catch { return DateTime.MinValue; }
        }

        private static ApiIndex Merge(ApiIndex e, ApiIndex g)
        {
            var m = new ApiIndex();
            foreach (var src in new[] { e, g })
            {
                foreach (var kv in src.Classes) m.Classes[kv.Key] = kv.Value;    // game wins on a clash (your own modified copy)
                m.Macros.UnionWith(src.Macros);
                foreach (var kv in src.HeaderNames)
                {
                    if (!m.HeaderNames.TryGetValue(kv.Key, out var l)) m.HeaderNames[kv.Key] = l = new List<string>();
                    l.AddRange(kv.Value);
                }
                m.IncludeRoots.AddRange(src.IncludeRoots);
                m.HeaderCount += src.HeaderCount;
            }
            foreach (var c in m.Classes.Values)
            {
                if (!m.BySimpleName.TryGetValue(c.Name, out var l)) m.BySimpleName[c.Name] = l = new List<ApiClass>();
                l.Add(c);
            }
            return m;
        }

        // =========================================================
        //  reading headers
        // =========================================================
        public void AddFolder(string folder, string includeRoot, bool fromGame, bool recursive = true)
        {
            foreach (var p in Directory.EnumerateFiles(folder, "*.*", recursive ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly))
            {
                string ext = Path.GetExtension(p).ToLowerInvariant();
                if (ext != ".h" && ext != ".hpp" && ext != ".inl") continue;
                if (p.Contains("ThirdParty", StringComparison.OrdinalIgnoreCase) || p.Contains("3rdParty", StringComparison.OrdinalIgnoreCase)) continue;
                string text;
                try { text = File.ReadAllText(p); } catch { continue; }
                HeaderCount++;
                string rel = Path.GetRelativePath(includeRoot, p).Replace('\\', '/');
                string fn = Path.GetFileName(p);
                if (!HeaderNames.TryGetValue(fn, out var l)) HeaderNames[fn] = l = new List<string>();
                l.Add(rel);
                AddSource(text, rel, fromGame);
            }
        }

        /// <summary>Adds the classes of one source text (also used for the files of an AI answer).</summary>
        public void AddSource(string text, string fileName, bool fromGame)
        {
            foreach (Match m in DefineRx.Matches(text)) Macros.Add(m.Groups[1].Value);
            string t = Preprocess(text);
            try { ParseScope(t, 0, t.Length, new List<string>(), fileName, fromGame, 0); }
            catch { /* one odd header never stops the rest */ }
        }

        private static readonly Regex DefineRx = new(@"^[ \t]*#[ \t]*define[ \t]+(\w+)", RegexOptions.Multiline);
        // also Qt's "public Q_SLOTS:", "public slots:", "Q_SIGNALS:", "signals:" (signals are public)
        private static readonly Regex AccessRx = new(@"^\s*(?:(public|protected|private)(?:\s+(?:Q_SLOTS|slots))?|Q_SIGNALS|signals)\s*:(?!:)");
        // one ALL-CAPS macro (maybe with (args)) at the start: Qt writes QT_BEGIN_NAMESPACE with no ';' before a class
        private static readonly Regex OneMacroRx = new(@"\G\s*[A-Z_][A-Z0-9_]*\b(?:\s*\([^;{}()]*\))?(?=\s)");
        private static readonly Regex DeclKeywordRx = new(@"^\s*(?:template\b|class\b|struct\b|union\b|namespace\b|inline\s+namespace\b|extern\b)");

        /// <summary>"QT_BEGIN_NAMESPACE class QTimer" -> "class QTimer" (only when a class / namespace follows the macros).</summary>
        private static string StripLeadMacros(string h)
        {
            int at = 0;
            for (int n = 0; n < 8; n++)
            {
                var m = OneMacroRx.Match(h, at);
                if (!m.Success) break;
                at = m.Index + m.Length;
                string rest = h.Substring(at);
                if (DeclKeywordRx.IsMatch(rest)) return rest.TrimStart();
            }
            return h;
        }
        private static readonly Regex ClassHeadRx = new(@"^\s*(?:template\s*<.*>\s*)?(class|struct|union)\s+((?:[A-Z_][A-Z0-9_]*\s+)*)(\w+)\s*(?:final\s*)?(?::(.*))?$", RegexOptions.Singleline);
        private static readonly Regex NsHeadRx = new(@"^\s*(?:inline\s+)?namespace\s*([\w:]*)\s*$");
        private static readonly Regex AllCaps = new(@"^[A-Z_][A-Z0-9_]+$");
        private static readonly HashSet<string> SkipWords = new(StringComparer.Ordinal)
        {
            "virtual","static","inline","explicit","constexpr","friend","extern","mutable","volatile","typename",
            "ILINE","NO_INLINE","__forceinline","CRY_FORCE_INLINE",
        };

        /// <summary>Comments and preprocessor lines removed, string contents emptied (newlines kept).</summary>
        public static string Preprocess(string s)
        {
            var o = new StringBuilder(s.Length);
            int i = 0, n = s.Length;
            bool lineStart = true;
            while (i < n)
            {
                char c = s[i];
                if (lineStart)
                {
                    int j = i;
                    while (j < n && (s[j] == ' ' || s[j] == '\t')) j++;
                    if (j < n && s[j] == '#')
                    {
                        int k = j;
                        while (k < n && s[k] != '\n')
                        {
                            if (s[k] == '\\' && k + 1 < n && s[k + 1] == '\n') { k += 2; o.Append('\n'); continue; }
                            if (s[k] == '\\' && k + 2 < n && s[k + 1] == '\r' && s[k + 2] == '\n') { k += 3; o.Append('\n'); continue; }
                            if (s[k] == '/' && k + 1 < n && s[k + 1] == '*')
                            {
                                int e = s.IndexOf("*/", k + 2, StringComparison.Ordinal);
                                if (e < 0) e = n;
                                for (int q = k; q < e; q++) if (s[q] == '\n') o.Append('\n');
                                k = Math.Min(n, e + 2);
                                continue;
                            }
                            k++;
                        }
                        i = k; lineStart = false; continue;
                    }
                }
                if (c == '/' && i + 1 < n && s[i + 1] == '/')
                {
                    while (i < n && s[i] != '\n') i++;
                    continue;
                }
                if (c == '/' && i + 1 < n && s[i + 1] == '*')
                {
                    int e = s.IndexOf("*/", i + 2, StringComparison.Ordinal);
                    if (e < 0) e = n;
                    for (int q = i; q < e; q++) if (s[q] == '\n') o.Append('\n');
                    i = Math.Min(n, e + 2);
                    continue;
                }
                if (c == '"' || c == '\'')
                {
                    char q = c; o.Append(q); i++;
                    while (i < n && s[i] != q && s[i] != '\n') { if (s[i] == '\\') i++; i++; }
                    o.Append(q); i++; lineStart = false; continue;
                }
                if (c == '\r') { i++; continue; }
                o.Append(c);
                lineStart = c == '\n' || (lineStart && (c == ' ' || c == '\t'));
                i++;
            }
            return o.ToString();
        }

        private static int MatchBlock(string t, int open)
        {
            int d = 0;
            for (int i = open; i < t.Length; i++)
            {
                if (t[i] == '{') d++;
                else if (t[i] == '}' && --d == 0) return i;
            }
            return t.Length - 1;
        }

        /// <summary>The declarations between start and end: (text, block start or -1, block end).</summary>
        private static IEnumerable<(string text, int bs, int be)> SplitDecls(string t, int start, int end)
        {
            int i = start, cur = start, dp = 0;
            while (i < end)
            {
                char ch = t[i];
                if (ch == '(' || ch == '[') dp++;
                else if (ch == ')' || ch == ']') dp = Math.Max(0, dp - 1);
                else if (ch == ';' && dp == 0) { yield return (t.Substring(cur, i - cur), -1, -1); cur = i + 1; }
                else if (ch == '{')
                {
                    int e = MatchBlock(t, i);
                    if (dp == 0)
                    {
                        yield return (t.Substring(cur, i - cur), i, e);
                        i = e + 1;
                        int k = i;
                        while (k < end && char.IsWhiteSpace(t[k])) k++;
                        if (k < end && t[k] == ';') i = k + 1;
                        cur = i;
                        continue;
                    }
                    i = e + 1;
                    continue;
                }
                i++;
            }
            if (cur < end && t.Substring(cur, end - cur).Trim().Length > 0) yield return (t.Substring(cur, end - cur), -1, -1);
        }

        private static List<(int a, int b)> TopParenGroups(string s)
        {
            // ( ) inside template arguments don't count: "std::function<void()> onChanged" is a field, not a method
            var g = new List<(int, int)>();
            int d = 0, st = -1, angle = 0;
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if (d == 0 && c == '<' && IsTemplateOpen(s, i)) { angle++; continue; }
                if (d == 0 && c == '>' && angle > 0 && (i == 0 || s[i - 1] != '-')) { angle--; continue; }
                if (angle > 0) continue;
                if (c == '(') { if (d == 0) st = i; d++; }
                else if (c == ')') { d--; if (d == 0) g.Add((st, i)); }
            }
            return g;
        }

        /// <summary>'&lt;' right after a name (not after "operator") opens template arguments.</summary>
        private static bool IsTemplateOpen(string s, int i)
        {
            int j = i - 1;
            while (j >= 0 && char.IsWhiteSpace(s[j])) j--;
            if (j < 0 || !(char.IsLetterOrDigit(s[j]) || s[j] == '_')) return false;
            int k = j;
            while (k >= 0 && (char.IsLetterOrDigit(s[k]) || s[k] == '_')) k--;
            return s.Substring(k + 1, j - k) != "operator";
        }

        private static string Norm(string s) => Regex.Replace(s, @"\s+", " ").Trim();

        private void ParseScope(string t, int start, int end, List<string> ns, string file, bool fromGame, int depth)
        {
            if (depth > 40) return;
            foreach (var (text, bs, be) in SplitDecls(t, start, end))
            {
                string h = StripLeadMacros(text.Trim());
                if (bs < 0) continue;
                var m = NsHeadRx.Match(h);
                if (m.Success)
                {
                    var inner = new List<string>(ns);
                    inner.AddRange(m.Groups[1].Value.Split("::", StringSplitOptions.RemoveEmptyEntries));
                    ParseScope(t, bs + 1, be, inner, file, fromGame, depth + 1);
                    continue;
                }
                if (Regex.IsMatch(h, @"^extern\s*""[^""]*""\s*$")) { ParseScope(t, bs + 1, be, ns, file, fromGame, depth + 1); continue; }
                var cm = ClassHeadRx.Match(h);
                if (cm.Success) ParseClass(t, bs, be, ns, cm.Groups[3].Value, cm.Groups[4].Value, cm.Groups[1].Value, file, fromGame, depth + 1);
            }
        }

        private void ParseClass(string t, int bs, int be, List<string> ns, string name, string bases, string kind, string file, bool fromGame, int depth)
        {
            if (depth > 40) return;
            string full = string.Join("::", ns.Append(name));
            if (!Classes.TryGetValue(full, out var info))
                Classes[full] = info = new ApiClass { Full = full, Name = name };
            info.File = file;
            info.FromGame = fromGame;
            if (!string.IsNullOrWhiteSpace(bases))
            {
                foreach (var p0 in SplitTop(bases, ','))
                {
                    string p = Regex.Replace(p0, @"\b(public|protected|private|virtual)\b", "").Trim();
                    p = Regex.Replace(p, @"<.*>", "", RegexOptions.Singleline).Trim();
                    if (p.Length > 0 && !info.Bases.Contains(Norm(p))) info.Bases.Add(Norm(p));
                }
            }
            string access = kind == "class" ? "private" : "public";
            var inner = new List<string>(ns) { name };
            string afterBlock = null;   // "struct S { } s;" / "struct { } playback;": the type of the names after the }
            string pendingAnon = null;  // an anonymous struct/union not yet followed by a name
            void MergeAnon()
            {
                // no name after it: its members belong to this class (C++ anonymous union / C11 anonymous struct)
                if (pendingAnon != null && Classes.TryGetValue(pendingAnon, out var a))
                {
                    foreach (var kv in a.Fields) info.Fields[kv.Key] = kv.Value;
                    foreach (var kv in a.Methods) info.Methods[kv.Key] = kv.Value;
                    Classes.Remove(pendingAnon);
                }
                pendingAnon = null;
            }
            foreach (var (text, b2, e2) in SplitDecls(t, bs + 1, be))
            {
                string nestedType = afterBlock;
                afterBlock = null;
                bool named = nestedType != null && b2 < 0 && NamesOnlyRx.IsMatch(text);
                if (named) pendingAnon = null; else MergeAnon();
                if (named)
                {
                    foreach (var part in SplitTop(text, ','))
                    {
                        var nm = Regex.Match(Regex.Replace(part.Split('=')[0], @"\[.*?\]", ""), @"([*&]*)\s*(\w+)\s*$");
                        if (nm.Success) info.Fields[nm.Groups[2].Value] = new ApiField { Type = nestedType + nm.Groups[1].Value, Access = access };
                    }
                    continue;
                }
                string h = text;
                while (true)
                {
                    var am = AccessRx.Match(h);
                    if (!am.Success) break;
                    access = am.Groups[1].Success && am.Groups[1].Value.Length > 0 ? am.Groups[1].Value : "public";
                    h = h.Substring(am.Length);
                }
                string hs = h.Trim();
                if (b2 >= 0)
                {
                    hs = StripLeadMacros(hs);
                    var cm = ClassHeadRx.Match(hs);
                    if (cm.Success)
                    {
                        ParseClass(t, b2, e2, inner, cm.Groups[3].Value, cm.Groups[4].Value, cm.Groups[1].Value, file, fromGame, depth + 1);
                        afterBlock = string.Join("::", inner.Append(cm.Groups[3].Value));
                        continue;
                    }
                    var anon = Regex.Match(hs, @"^(struct|union|class)\s*$");
                    if (anon.Success)
                    {
                        // anonymous struct/union: with no name after it, its members belong to this class (C++ / C11);
                        // with a name ("} playback;") that name is a field whose type has no name (never checked)
                        string synth = "(anonymous " + anon.Groups[1].Value + " #" + b2 + ")";
                        ParseClass(t, b2, e2, inner, synth, null, anon.Groups[1].Value, file, fromGame, depth + 1);
                        afterBlock = pendingAnon = string.Join("::", inner.Append(synth));
                        continue;
                    }
                    if (hs.Length == 0 || hs.StartsWith("enum") || hs.StartsWith("union")) continue;
                }
                ParseMember(hs, name, access, info);
            }
            MergeAnon();
        }

        private static readonly Regex NamesOnlyRx = new(@"^\s*[*&]*\s*\w+\s*(?:\[[^\]]*\])*\s*(?:=[^,]*)?(?:,\s*[*&]*\s*\w+\s*(?:\[[^\]]*\])*\s*(?:=[^,]*)?)*\s*$");

        private static List<string> SplitTop(string s, char sep)
        {
            var parts = new List<string>();
            int d = 0;
            var cur = new StringBuilder();
            foreach (char ch in s)
            {
                if (ch == '(' || ch == '<' || ch == '[' || ch == '{') d++;
                else if (ch == ')' || ch == '>' || ch == ']' || ch == '}') d--;
                if (ch == sep && d == 0) { parts.Add(cur.ToString()); cur.Clear(); }
                else cur.Append(ch);
            }
            parts.Add(cur.ToString());
            return parts;
        }

        private static void ParseMember(string text, string cname, string access, ApiClass info)
        {
            string t = text.Trim();
            if (t.Length == 0 || t.StartsWith("using ") || t.StartsWith("typedef ") || t.StartsWith("friend ") ||
                t.StartsWith("static_assert") || t.StartsWith("enum ")) return;
            if (t.StartsWith("template"))
            {
                int d = 0;
                for (int i = 0; i < t.Length; i++)
                {
                    if (t[i] == '<') d++;
                    else if (t[i] == '>' && --d == 0) { t = t.Substring(i + 1).Trim(); break; }
                }
            }
            var groups = TopParenGroups(t);
            if (groups.Count > 0)
            {
                var (a0, b0) = groups[0];
                // constructor initializer list "X(...) : m_a(1)" - cut it
                if (Regex.IsMatch(t.Substring(b0 + 1), @"^\s*(?:const\s*)?(?:noexcept\s*)?:(?!:)"))
                {
                    t = t.Substring(0, b0 + 1);
                    groups = new List<(int, int)> { groups[0] };
                }
            }
            int eq = -1;
            {
                int d = 0;
                for (int i = 0; i < t.Length; i++)
                {
                    char ch = t[i];
                    if (ch == '(' || ch == '<' || ch == '[') d++;
                    else if (ch == ')' || ch == '>' || ch == ']') d--;
                    else if (ch == '=' && d == 0 && (i + 1 >= t.Length || t[i + 1] != '=') && (i == 0 || "=!<>".IndexOf(t[i - 1]) < 0)) { eq = i; break; }
                }
            }
            bool isMethod = groups.Count > 0 && (eq < 0 || groups.Any(g => g.a < eq));
            if (isMethod && groups.Count >= 2)
            {
                // function pointer field: "ma_result (*onInit)(ma_context*);" / "void (CFoo::*pfn)(int);"
                var fp = Regex.Match(t.Substring(groups[0].a, groups[0].b - groups[0].a + 1), @"^\(\s*(?:[\w:]+::)?\*\s*(?:const\s+)?(\w+)\s*(?:\[[^\]]*\])?\s*\)$");
                if (fp.Success) { info.Fields[fp.Groups[1].Value] = new ApiField { Type = "(function pointer)", Access = access }; return; }
            }
            if (isMethod && groups.Count == 1)
            {
                // macro-typed field: "MA_ATOMIC(4, ma_uint32) counter;"
                var (ga, gb) = groups[0];
                var tm = Regex.Match(t.Substring(gb + 1), @"^\s*(\w+)\s*(?:\[[^\]]*\])?\s*$");
                if (tm.Success && Regex.IsMatch(t.Substring(0, ga), @"^\s*[A-Z_][A-Z0-9_]*\s*$") && !AllCaps.IsMatch(tm.Groups[1].Value) &&
                    !Regex.IsMatch(tm.Groups[1].Value, @"^(?:const|override|final|noexcept|volatile|mutable|throw)$"))
                {
                    info.Fields[tm.Groups[1].Value] = new ApiField { Type = "(" + t.Substring(0, gb + 1).Trim() + ")", Access = access };
                    return;
                }
            }
            if (isMethod)
            {
                for (int gi = groups.Count - 1; gi >= 0; gi--)
                {
                    var (a, b) = groups[gi];
                    string before = t.Substring(0, a).TrimEnd();
                    var m = Regex.Match(before, @"(~?\w+|operator\s*\S+)$");
                    if (!m.Success) continue;
                    string name = m.Groups[1].Value;
                    if (AllCaps.IsMatch(name) && gi == groups.Count - 1 && groups.Count > 1) continue;   // trailing macro like CRY_DEPRECATED(...)
                    string retRaw = before.Substring(0, m.Index);
                    string ret = string.Join(" ", Regex.Split(retRaw.Trim(), @"\s+")
                        .Where(w => w.Length > 0 && !SkipWords.Contains(w) && !Regex.IsMatch(w, @"^[A-Z_][A-Z0-9_]+(\(.*\))?$")));
                    if (name.StartsWith("operator"))
                    {
                        if (Regex.IsMatch(name, @"^operator\s*->")) info.Arrow = true;
                        return;
                    }
                    // an ALL_CAPS name with nothing before it is a macro line (CRY_..._INTERFACE(...)); "quint16 U16(...)" is a method
                    if (name == cname || name == "~" + cname || (AllCaps.IsMatch(name) && retRaw.Trim().Length == 0)) return;
                    string tail = Regex.Replace(t.Substring(b + 1), @"\b(override|final|noexcept)\b", "").Split('=')[0];
                    string sig = Norm(ret + " " + name + t.Substring(a, b - a + 1) + " " + tail);
                    if (!info.Methods.TryGetValue(name, out var list)) info.Methods[name] = list = new List<ApiMethod>();
                    list.Add(new ApiMethod { Sig = sig, Ret = Norm(ret), Access = access, Static = Regex.IsMatch(text, @"\bstatic\b") });
                    return;
                }
                return;
            }

            // fields: "float x, y = 0, w;" -> x, y, w
            if (eq >= 0 && groups.Count == 0) { /* plain initializer */ }
            string baseType = null;
            var parts = SplitTop(t, ',');
            for (int k = 0; k < parts.Count; k++)
            {
                string p = parts[k];
                int e = -1, d = 0;
                for (int i = 0; i < p.Length; i++)
                {
                    char ch = p[i];
                    if (ch == '(' || ch == '<' || ch == '[' || ch == '{') d++;
                    else if (ch == ')' || ch == '>' || ch == ']' || ch == '}') d--;
                    else if (ch == '=' && d == 0) { e = i; break; }
                }
                if (e >= 0) p = p.Substring(0, e);
                p = Regex.Replace(p, @"\[.*?\]", "");
                p = Regex.Replace(p, @":\s*\d+\s*$", "");
                var m = Regex.Match(p, @"(\w+)\s*$");
                if (!m.Success) continue;
                string name = m.Groups[1].Value;
                string type;
                if (k == 0)
                {
                    type = string.Join(" ", Norm(p.Substring(0, m.Index)).Split(' ').Where(w => w.Length > 0 && !SkipWords.Contains(w)));
                    if (type.Length == 0 || type == "return" || type == "goto") return;
                    baseType = type.TrimEnd('*', '&', ' ');
                }
                else type = baseType + Norm(p.Substring(0, m.Index));
                info.Fields[name] = new ApiField { Type = type, Access = access };
            }
        }

        // =========================================================
        //  lookups
        // =========================================================
        /// <summary>The class for a type as written in code ("const Cry::DefaultComponents::CPointLightComponent*").
        /// Null for templates, unknown names, or a name that exists in several places.</summary>
        public ApiClass FindClass(string type, ApiIndex extra = null)
        {
            if (string.IsNullOrWhiteSpace(type) || type.Contains('<')) return null;
            string t = Regex.Replace(type, @"\b(const|volatile|struct|class|typename)\b", "").Replace("*", "").Replace("&", "").Trim().TrimStart(':');
            foreach (var src in new[] { extra, this })
            {
                if (src == null) continue;
                if (src.Classes.TryGetValue(t, out var exact)) return exact;
            }
            string simple = t.Contains("::") ? t.Substring(t.LastIndexOf("::", StringComparison.Ordinal) + 2) : t;
            foreach (var src in new[] { extra, this })
            {
                if (src == null) continue;
                var cands = src.Classes.Values.Where(c => c.Name == simple).ToList();
                if (src == this && BySimpleName.TryGetValue(simple, out var byName)) cands = byName;
                if (cands.Count == 1) return cands[0];
                var tail = cands.Where(c => c.Full == t || c.Full.EndsWith("::" + t, StringComparison.Ordinal)).ToList();
                if (tail.Count == 1) return tail[0];
                if (cands.Count > 1) return null;   // same name in several places: can't tell which
            }
            return null;
        }

        public enum LookupResult { Found, Missing, Unknown }

        /// <summary>Is "member" a method/field of the type (or its bases)? "names" = everything the class has, when Missing.</summary>
        public LookupResult Lookup(string type, string member, bool isCall, ApiIndex extra, out string memberType, out ApiClass cls, out HashSet<string> names, int depth = 0)
        {
            memberType = null; names = new HashSet<string>(); cls = FindClass(type, extra);
            if (cls == null || depth > 8 || cls.Arrow) return LookupResult.Unknown;
            if (isCall && cls.Methods.TryGetValue(member, out var ms)) { memberType = ms[0].Ret; return LookupResult.Found; }
            if (cls.Fields.TryGetValue(member, out var f)) { memberType = f.Type; return LookupResult.Found; }
            if (!isCall && cls.Methods.TryGetValue(member, out ms)) { memberType = ms[0].Ret; return LookupResult.Found; }
            names.UnionWith(cls.Methods.Keys);
            names.UnionWith(cls.Fields.Keys);
            foreach (var b in cls.Bases)
            {
                var r = Lookup(b, member, isCall, extra, out memberType, out _, out var bn, depth + 1);
                if (r == LookupResult.Found || r == LookupResult.Unknown) { if (r == LookupResult.Found) cls = FindClass(type, extra); return r; }
                names.UnionWith(bn);
            }
            return LookupResult.Missing;
        }

        /// <summary>A compact list of a class's PUBLIC methods (with its bases', skipping the big common ones) for the AI.</summary>
        public string Describe(ApiClass c, int maxChars)
        {
            var sb = new StringBuilder();
            sb.Append(c.Full);
            if (c.Bases.Count > 0) sb.Append(" : ").Append(string.Join(", ", c.Bases));
            sb.Append("   (").Append(c.File).Append(")\n");
            var seen = new HashSet<string>();
            void AddClass(ApiClass k, int depth)
            {
                if (k == null || depth > 4) return;
                foreach (var kv in k.Methods)
                    foreach (var m in kv.Value)
                        if (m.Access == "public" && seen.Add(m.Sig)) sb.Append("  ").Append(m.Sig).Append('\n');
                foreach (var kv in k.Fields)
                    if (kv.Value.Access == "public" && seen.Add(kv.Key)) sb.Append("  ").Append(kv.Value.Type).Append(' ').Append(kv.Key).Append('\n');
                foreach (var b in k.Bases)
                {
                    string bn = b.Contains("::") ? b.Substring(b.LastIndexOf("::", StringComparison.Ordinal) + 2) : b;
                    if (bn is "IEntityComponent" or "ICryUnknown" or "ISimpleEntityEventListener" or "IEntityComponentPreviewer") continue;
                    AddClass(FindClass(b), depth + 1);
                }
            }
            AddClass(c, 0);
            string s = sb.ToString();
            return s.Length <= maxChars ? s : s.Substring(0, Math.Max(0, maxChars - 20)).TrimEnd() + "\n  ...\n";
        }

        private static readonly HashSet<string> TooCommon = new(StringComparer.Ordinal)
            { "IEntityComponent", "ICryUnknown", "ISimpleEntityEventListener", "IEntityComponentPreviewer", "CTypeDesc", "IEnvRegistrar" };

        /// <summary>
        /// "REAL API" text for the AI: the public methods of the engine/game classes named in the question and code
        /// (most-mentioned first), within a character budget. "" when there are none.
        /// </summary>
        public string ContextFor(string text, int budget)
        {
            if (string.IsNullOrEmpty(text) || budget < 200) return "";
            var score = new Dictionary<ApiClass, int>();
            var definedHere = new HashSet<string>(Regex.Matches(text, @"\b(?:class|struct)\s+(\w+)").Select(m => m.Groups[1].Value));
            void Count(string name, int w)
            {
                var c = FindClass(name);
                if (c == null || TooCommon.Contains(c.Name) || definedHere.Contains(c.Name)) return;
                score[c] = score.GetValueOrDefault(c) + w;
            }
            foreach (Match m in Regex.Matches(text, @"\b((?:\w+::)*[CIS][A-Z]\w{2,})\b")) Count(m.Groups[1].Value, 1);
            foreach (Match m in Regex.Matches(text, @"(?:GetOrCreateComponent|GetComponent|CreateComponent)\s*<\s*([\w:]+)\s*>")) Count(m.Groups[1].Value, 3);
            if (score.Count == 0) return "";

            var sb = new StringBuilder("REAL API (read from your engine and game headers). For these classes use ONLY these methods; " +
                                       "if what you need isn't listed, say so instead of inventing one:\n");
            foreach (var c in score.OrderByDescending(kv => kv.Value).Select(kv => kv.Key).Take(6))
            {
                int left = budget - sb.Length;
                if (left < 250) break;
                sb.Append(Describe(c, Math.Min(left, 1600)));
            }
            return sb.ToString().TrimEnd();
        }

        /// <summary>Does "#include &lt;path&gt;" exist in one of the include folders?</summary>
        public bool HeaderExists(string include)
        {
            foreach (var r in IncludeRoots)
                try { if (File.Exists(Path.Combine(r, include.Replace('/', Path.DirectorySeparatorChar)))) return true; } catch { }
            return false;
        }
    }
}
