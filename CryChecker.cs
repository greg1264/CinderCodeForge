// CinderCode Forge - Copyright (C) 2026 Gform
// SPDX-License-Identifier: GPL-3.0-or-later. Additional terms (keep the credit, mark changes): see NOTICE.md

using System.Text.RegularExpressions;

namespace CppSnippetPad
{
    /// <summary>
    /// CRYENGINE 5.7 checks (on top of CodeChecker's C++ slips), from the guide and svfire's hard-won rules:
    /// Schematyc pin types and BindInput/BindOutput, ReflectType/SetGUID, registration in the .cpp,
    /// old (pre-5.7) event API, std:: types without their #include, duplicate GUIDs, hard-coded paths.
    /// Works on one file (Problems panel) or on all files of an AI answer together (self-check):
    /// with several files a function declared in the .h is matched with its registration in the .cpp.
    /// Errors = the compiler or the editor will reject it; Warnings = works, but breaks a project rule.
    /// </summary>
    public static class CryChecker
    {
        public sealed class SourceFile
        {
            public string Name;     // "LightComponent.h" (may be null)
            public string Code;
            public bool IsHeader => Name != null ? Regex.IsMatch(Name, @"\.(h|hpp|inl)$", RegexOptions.IgnoreCase)
                                                 : Code.Contains("#pragma once");
            internal string Bare;   // comments blanked out, same length as Code
        }

        public sealed class Finding
        {
            public int File;        // index into the files list
            public Problem Problem;
        }

        private const RegexOptions M = RegexOptions.Multiline;

        /// <summary>
        /// Marks the project rules of guide STEP 4c (Enabled property, a Set node per property). They are not compiler errors:
        /// they are errors for NEW code the AI writes, but only warnings on files that already exist, and a mistake an
        /// existing file already had is never sent back to the AI to "fix" (most working svfire components predate the rule).
        /// </summary>
        public const string ProjectRuleTag = "(guide STEP 4c)";
        /// <summary>A GUID that another file of the game project already uses. In new code the AI must replace it; in an
        /// existing file only you can decide which of the two files keeps it, so it is never sent to the AI to "fix".</summary>
        public const string ProjectGuidTag = "(GUID copied in the project)";
        public static bool IsProjectRule(string message) =>
            message != null && (message.Contains(ProjectRuleTag) || message.Contains(ProjectGuidTag));

        // types a Schematyc pin can't be
        private static readonly Regex BadPinType = new(@"\bchar\s*\*|\bstd::string\b|\bstd::vector\b|\bstd::wstring\b|(?<![\w:])string\b|\bCryStringT\b|\*", RegexOptions.None);

        private static readonly (string use, string header)[] StdHeaders =
        {
            ("std::string", "<string>"), ("std::wstring", "<string>"), ("std::to_string", "<string>"),
            ("std::vector", "<vector>"), ("std::map", "<map>"), ("std::unordered_map", "<unordered_map>"),
            ("std::set", "<set>"), ("std::unordered_set", "<unordered_set>"), ("std::array", "<array>"),
            ("std::ofstream", "<fstream>"), ("std::ifstream", "<fstream>"), ("std::fstream", "<fstream>"),
            ("std::unique_ptr", "<memory>"), ("std::shared_ptr", "<memory>"), ("std::make_unique", "<memory>"), ("std::make_shared", "<memory>"),
            ("std::function", "<functional>"), ("std::thread", "<thread>"), ("std::mutex", "<mutex>"),
            ("std::sort", "<algorithm>"), ("std::find", "<algorithm>"), ("std::min", "<algorithm>"), ("std::max", "<algorithm>"),
            ("std::chrono", "<chrono>"), ("std::stringstream", "<sstream>"), ("std::ostringstream", "<sstream>"),
        };

        private static bool IsQtFile(string file) =>
            file != null && ApiIndex.QtModules.Any(m => file.StartsWith(m + "/", StringComparison.Ordinal));

        /// <summary>Checks the files together. Only meaningful for CRYENGINE code (callers decide when to run it).</summary>
        public static List<Finding> Check(IList<SourceFile> files)
        {
            var found = new List<Finding>();
            foreach (var f in files) f.Bare = BlankComments(f.Code ?? "");

            for (int i = 0; i < files.Count; i++) CheckOneFile(files, i, found);
            CheckFunctions(files, found);
            CheckPropertyNodes(files, found);
            CheckEnabled(files, found);
            CheckDuplicateGuids(files, found);
            for (int i = 0; i < files.Count; i++) CheckUserRules(files, i, found);
            try { CheckApi(files, found); } catch { /* the index is extra: never break checking */ }
            try { CheckIncludes(files, found); } catch { /* reading headers from disk is extra too */ }
            CheckStdIncludes(files, found);
            return found;
        }

        /// <summary>Problems panel: one file (its own text positions).</summary>
        public static List<Problem> CheckFile(string code, string fileName)
        {
            var files = new List<SourceFile> { new SourceFile { Name = fileName, Code = code ?? "" } };
            return Check(files).Select(f => f.Problem).ToList();
        }

        // ---------------------------------------------------------
        private static void CheckOneFile(IList<SourceFile> files, int fi, List<Finding> found)
        {
            var f = files[fi];
            string t = f.Bare;
            bool header = f.IsHeader;

            // ---- component class ----
            foreach (Match m in Regex.Matches(t, @"\b(?:class|struct)\s+(\w+)\s*(?:final\s*)?:\s*public\s+(I?\w*Component)\b", M))
            {
                string cls = m.Groups[1].Value, baseName = m.Groups[2].Value;
                if (baseName == "IComponent")
                {
                    Add(found, fi, f, m.Groups[2].Index, baseName.Length, ProblemKind.Error,
                        "CRYENGINE 5.7 components derive from IEntityComponent, not IComponent.");
                    continue;
                }
                if (baseName != "IEntityComponent") continue;
                string body = ClassBody(t, m.Index);
                if (!Regex.IsMatch(body, @"\bReflectType\s*\("))
                    Add(found, fi, f, m.Groups[1].Index, cls.Length, ProblemKind.Error,
                        cls + " has no static ReflectType(Schematyc::CTypeDesc<" + cls + ">& desc): the editor can't create it.");
                else if (!Regex.IsMatch(body, @"\bSetGUID\s*\("))
                    Add(found, fi, f, m.Groups[1].Index, cls.Length, ProblemKind.Error,
                        cls + "'s ReflectType has no desc.SetGUID(\"{NEW-GUID}\"_cry_guid).");
                if (!Regex.IsMatch(cls, @"^C\w+Component$"))
                    Add(found, fi, f, m.Groups[1].Index, cls.Length, ProblemKind.Warning,
                        "Project naming: component classes are CNameComponent (files NameComponent.h / .cpp).");
                // AddMember of another class. (Access is no problem here: ReflectType is a static member of the class,
                // so protected/private members work - the engine's CPointLightComponent reflects a protected m_radius.)
                foreach (Match am in Regex.Matches(body, @"AddMember\s*\(\s*&\s*(\w+)::(\w+)"))
                {
                    if (am.Groups[1].Value != cls)
                        Add(found, fi, f, BodyStart(t, m.Index) + am.Groups[1].Index, am.Groups[1].Length, ProblemKind.Error,
                            "AddMember must point at a member of " + cls + " itself (not " + am.Groups[1].Value + "): gives a confusing C2248 error.");
                }
                // Update() doesn't exist
                var upd = Regex.Match(body, @"\bvirtual\s+void\s+Update\s*\(");
                if (upd.Success)
                    Add(found, fi, f, BodyStart(t, m.Index) + upd.Index, upd.Length, ProblemKind.Error,
                        "IEntityComponent has no Update(). Use GetEventMask() + ProcessEvent() with Cry::Entity::EEvent::Update.");
            }

            // ---- pre-5.7 event API ----
            Rule(found, fi, f, @"\buint64\s+GetEventMask\s*\(", ProblemKind.Error,
                "5.7: virtual Cry::Entity::EventFlags GetEventMask() const override.");
            Rule(found, fi, f, @"\bENTITY_EVENT_\w+", ProblemKind.Warning,
                "Old-style event name (still compiles in 5.7): write Cry::Entity::EEvent::Update, ::Reset, ::GameplayStarted, ...");
            Rule(found, fi, f, @"\bProcessEvent\s*\(\s*SEntityEvent\s*&", ProblemKind.Error,
                "5.7: virtual void ProcessEvent(const SEntityEvent& event) override (the const is required).");

            // ---- registration belongs in the .cpp ----
            if (header)
                Rule(found, fi, f, @"\bCRY_STATIC_AUTO_REGISTER_FUNCTION\b", ProblemKind.Error,
                    "The Register function and CRY_STATIC_AUTO_REGISTER_FUNCTION go in the .cpp, never in the .h.");
            else if (Regex.IsMatch(t, @"SCHEMATYC_MAKE_ENV_COMPONENT") && !Regex.IsMatch(t, @"\bCRY_STATIC_AUTO_REGISTER_FUNCTION\s*\("))
            {
                var mk = Regex.Match(t, @"SCHEMATYC_MAKE_ENV_COMPONENT");
                Add(found, fi, f, mk.Index, mk.Length, ProblemKind.Error,
                    "Missing CRY_STATIC_AUTO_REGISTER_FUNCTION(&RegisterName); at the end of the .cpp: the component never shows up.");
            }

            // ---- .cpp starts with StdAfx.h ----
            if (!header && Regex.IsMatch(t, @"^\s*#\s*include", M))
            {
                var first = Regex.Match(t, @"^\s*#\s*include\s*[""<]([^"">]+)["">]", M);
                if (first.Success && !first.Groups[1].Value.Equals("StdAfx.h", StringComparison.OrdinalIgnoreCase)
                    && (Regex.IsMatch(t, @"SCHEMATYC_|IEntityComponent|gEnv\b")))
                    Add(found, fi, f, first.Index, first.Length, ProblemKind.Error, "The first #include of a .cpp must be \"StdAfx.h\".");
            }

            // ---- std:: types in a .h: checked with the whole answer in CheckStdIncludes (StdAfx.h may bring them in) ----

            // ---- hard-coded drive paths in the code ----
            foreach (Match pm in Regex.Matches(f.Code, @"""[A-Za-z]:(?:\\\\|/)[^""\n]*"""))
            {
                if (IsInComment(t, pm.Index)) continue;
                Add(found, fi, f, pm.Index, pm.Length, ProblemKind.Warning,
                    "A fixed drive path only works on this PC. Use a path relative to the project (gEnv->pCryPak / the game folder) or a property.");
                break;
            }
        }

        // ---------------------------------------------------------
        //  the REAL engine/game API (ApiIndex): calls to things that don't exist, headers that don't exist
        // ---------------------------------------------------------
        private static readonly Regex CompVarRx = new(@"\b(?:auto|[\w:]+)\s*\*?\s*(\w+)\s*=\s*[\w>\-\.]*?(?:GetOrCreateComponent|GetComponent|CreateComponent)\s*<\s*([\w:]+)\s*>");
        private static readonly Regex DeclRx = new(@"(?<![\w:.>])((?:\w+::)*[A-Za-z_]\w*(?:<[^;(){}]*>)?)\s*(\*|&)?\s*(\w+)\s*(?=[=;,)\[{]|:(?!:))");
        // "QFile file(outPath);" / "QString s{...};" at the start of a statement: a variable made with constructor arguments
        private static readonly Regex CtorDeclRx = new(@"(?<=(?:^|[;{}])[ \t]*)(?:(?:static|const|constexpr|thread_local|mutable)[ \t]+)*((?:\w+::)*[A-Za-z_]\w*(?:<[^;(){}]*>)?)[ \t]+(\w+)[ \t]*[({]", RegexOptions.Multiline);
        private static readonly Regex ChainRx = new(@"\b(\w+)((?:\s*(?:->|\.)\s*\w+(?:\s*\((?:[^()]|\((?:[^()]|\([^()]*\))*\))*\))?)+)");
        private static readonly Regex HopRx = new(@"(->|\.)\s*(\w+)(\s*\()?");
        private static readonly HashSet<string> NotTypes = new(StringComparer.Ordinal)
            { "return", "else", "new", "delete", "case", "goto", "const", "auto", "using", "typedef", "throw", "sizeof", "co_return" };

        private static readonly Regex AutoDeclRx = new(@"\bauto\s*[*&]*\s+(\w+)\s*(?=[=:({])");
        private static readonly Regex MethodHeadRx = new(@"\b([A-Za-z_]\w*)\s*::\s*~?[A-Za-z_]\w*\s*\((?:[^()]|\([^()]*\))*\)\s*(?:const\b\s*)?(?:noexcept\b\s*)?(?:override\b\s*)?(?:->[^;{}()]*)?(?::[^;{}]*)?$");   // also ctor init lists
        private static readonly Regex ClassBodyHeadRx = new(@"\b(?:class|struct)\s+(?:[A-Z_][A-Z0-9_]*\s+)*([A-Za-z_]\w*)\b(?:\s+final)?\s*(?::[^;{}]*)?$");

        // words that can start "x y(" without being a type
        private static readonly HashSet<string> CtorNotTypes = new(StringComparer.Ordinal)
            { "if", "while", "for", "switch", "catch", "public", "private", "protected", "virtual", "static", "inline", "explicit",
              "friend", "template", "operator", "struct", "class", "enum", "namespace", "unsigned", "signed", "Q_UNUSED", "emit" };

        /// <summary>Every { } pair in the text (strings/comments already blanked).</summary>
        private static List<(int open, int close)> BraceBlocks(string t)
        {
            var list = new List<(int, int)>();
            var stack = new Stack<int>();
            for (int i = 0; i < t.Length; i++)
            {
                if (t[i] == '{') stack.Push(i);
                else if (t[i] == '}' && stack.Count > 0) list.Add((stack.Pop(), i));
            }
            while (stack.Count > 0) list.Add((stack.Pop(), t.Length));   // unclosed: runs to the end
            return list;
        }

        private static void CheckApi(IList<SourceFile> files, List<Finding> found)
        {
            var api = ApiIndex.Current;
            if (api == null) return;                   // still being built (or no folders set)
            var extra = new ApiIndex();                // the classes in these files themselves
            foreach (var f in files) extra.AddSource(f.Code ?? "", f.Name ?? "code", true);

            for (int fi = 0; fi < files.Count; fi++)
            {
                var f = files[fi];
                string t = BlankStrings(f.Bare);

                // what type is each name? (the nearest visible declaration before the use wins)
                // C++ scope: a local is only seen inside its own { } block; a parameter (or for/if header variable) only inside
                // the block right after its ( ). Member variables come from the class that owns the function being read,
                // never from another class with a member of the same name (m_pStatus can be a QLabel here and a QStatusBar there).
                var blocks = BraceBlocks(t);
                var blockAt = new Dictionary<int, int>();
                for (int b = 0; b < blocks.Count; b++) blockAt[blocks[b].open] = b;
                int Inner(int pos)
                {
                    int best = -1;
                    for (int b = 0; b < blocks.Count; b++)
                        if (blocks[b].open < pos && pos < blocks[b].close &&
                            (best < 0 || blocks[b].open > blocks[best].open)) best = b;
                    return best;
                }
                int ScopeOf(int pos)
                {
                    // inside ( )? -> the block that follows the closing ) (function body, lambda, for/if body)
                    int depth = 0, open = -1;
                    for (int i = pos - 1; i >= 0; i--)
                    {
                        char ch = t[i];
                        if (ch == ')') depth++;
                        else if (ch == '(') { if (depth == 0) { open = i; break; } depth--; }
                        else if (ch == '{' || ch == '}' || ch == ';') break;
                    }
                    if (open >= 0)
                    {
                        int d = 0, close = -1;
                        for (int i = open; i < t.Length; i++)
                        {
                            if (t[i] == '(') d++;
                            else if (t[i] == ')' && --d == 0) { close = i; break; }
                        }
                        if (close > 0)
                        {
                            int pd = 0;
                            for (int i = close + 1; i < t.Length; i++)
                            {
                                if (t[i] == '(') pd++;
                                else if (t[i] == ')') pd--;
                                else if (t[i] == ';' && pd <= 0)
                                {
                                    // "for (const X& r : list) f(r);" - no { }: r lives only in that one statement
                                    if (open > 0 && Regex.IsMatch(t.Substring(Math.Max(0, open - 12), open - Math.Max(0, open - 12)), @"\b(?:for|if|while|switch)\s*$"))
                                    {
                                        blocks.Add((close, i));
                                        return blocks.Count - 1;
                                    }
                                    break;
                                }
                                else if (t[i] == '{' && pd <= 0) return blockAt.TryGetValue(i, out int fb) ? fb : -1;
                            }
                        }
                    }
                    return Inner(pos);
                }
                var decls = new Dictionary<string, List<(int pos, int scope, string type)>>(StringComparer.Ordinal);
                void AddDecl(string v, int pos, string type)
                {
                    if (!decls.TryGetValue(v, out var l)) decls[v] = l = new List<(int, int, string)>();
                    l.Add((pos, pos < 0 ? -1 : ScopeOf(pos), type));
                }
                AddDecl("gEnv", -1, "SSystemGlobalEnvironment*");
                AddDecl("m_pEntity", -1, "IEntity*");
                foreach (Match m in CompVarRx.Matches(t)) AddDecl(m.Groups[1].Value, m.Index, m.Groups[2].Value + "*");
                foreach (Match m in DeclRx.Matches(t))
                {
                    string typ = m.Groups[1].Value;
                    if (NotTypes.Contains(typ)) continue;
                    AddDecl(m.Groups[3].Value, m.Groups[3].Index, typ + m.Groups[2].Value);
                }
                foreach (Match m in CtorDeclRx.Matches(t))
                {
                    string typ = m.Groups[1].Value;
                    if (NotTypes.Contains(typ) || CtorNotTypes.Contains(typ)) continue;
                    AddDecl(m.Groups[2].Value, m.Groups[2].Index, typ);
                }
                // "auto x = ..." : the type isn't written, so the name is unknown here (and hides members / outer names)
                foreach (Match m in AutoDeclRx.Matches(t)) AddDecl(m.Groups[1].Value, m.Groups[1].Index, "auto");

                // which class owns the code at pos: "Class::Method(...) {" or the body of "class Class {"
                string OwnerOf(int pos)
                {
                    var chain = new List<int>();
                    for (int b = 0; b < blocks.Count; b++)
                        if (blocks[b].open < pos && pos < blocks[b].close) chain.Add(b);
                    chain.Sort((a, c) => blocks[c].open.CompareTo(blocks[a].open));   // innermost first
                    foreach (int b in chain)
                    {
                        int o = blocks[b].open, h = o - 1;
                        while (h >= 0 && t[h] != ';' && t[h] != '}' && t[h] != '{') h--;
                        string head = t.Substring(h + 1, o - h - 1);
                        var mm = MethodHeadRx.Match(head);
                        if (mm.Success) return mm.Groups[1].Value;
                        var cm = ClassBodyHeadRx.Match(head);
                        if (cm.Success) return cm.Groups[1].Value;
                    }
                    return null;
                }
                string FieldType(string className, string name, int depth = 0)
                {
                    if (className == null || depth > 8) return null;
                    var c = api.FindClass(className, extra);
                    if (c == null) return null;
                    if (c.Fields.TryGetValue(name, out var fld)) return fld.Type;
                    foreach (var b in c.Bases) { string ft = FieldType(b, name, depth + 1); if (ft != null) return ft; }
                    return null;
                }
                string TypeOf(string v, int pos)
                {
                    if (decls.TryGetValue(v, out var l))
                    {
                        (int p, string ty) best = (-2, null);
                        foreach (var d in l)
                            if (d.pos >= 0 && d.pos < pos && d.pos >= best.p &&
                                (d.scope < 0 || (blocks[d.scope].open < pos && pos < blocks[d.scope].close)))
                                best = (d.pos, d.type);
                        if (best.ty != null) return best.ty == "auto" ? null : best.ty;
                    }
                    string member = FieldType(OwnerOf(pos), v);
                    if (member != null) return member;
                    if (l != null) foreach (var d in l) if (d.pos < 0) return d.type;   // gEnv, m_pEntity
                    return null;
                }

                foreach (Match m in ChainRx.Matches(t))
                {
                    string type = TypeOf(m.Groups[1].Value, m.Index);
                    if (type == null) continue;
                    foreach (Match hop in HopRx.Matches(m.Groups[2].Value))
                    {
                        string member = hop.Groups[2].Value;
                        bool isCall = hop.Groups[3].Success;
                        var r = api.Lookup(type, member, isCall, extra, out string memberType, out var cls, out var names);
                        if (r == ApiIndex.LookupResult.Unknown) break;
                        if (r == ApiIndex.LookupResult.Missing)
                        {
                            bool engineClass = cls != null && !cls.FromGame && !extra.Classes.ContainsKey(cls.Full);
                            string near = Nearest(member, names, 5);
                            Add(found, fi, f, m.Groups[2].Index + hop.Index, hop.Length,
                                engineClass ? ProblemKind.Error : ProblemKind.Warning,
                                $"{cls?.Full ?? type} has no {member}{(isCall ? "()" : "")}" +
                                (near.Length > 0 ? ". It has: " + near : "") +
                                (!engineClass ? "" : IsQtFile(cls.File) ? " (from your engine's Qt SDK headers)" : " (from your engine headers)"));
                            break;
                        }
                        if (isCall) break;          // return types of calls aren't trusted (overloads, templates)
                        type = memberType;
                    }
                }

                // #include <...> that isn't in the engine
                foreach (Match m in Regex.Matches(f.Bare, @"#\s*include\s*<([^>\n]+)>"))
                {
                    string inc = m.Groups[1].Value.Trim();
                    if (!inc.Contains('/') || api.HeaderExists(inc)) continue;
                    string first = inc.Split('/')[0];
                    bool looksEngine = first.StartsWith("Cry", StringComparison.Ordinal) || first == "DefaultComponents" ||
                                       api.IncludeRoots.Any(r => Directory.Exists(Path.Combine(r, first)));
                    if (!looksEngine) continue;
                    api.HeaderNames.TryGetValue(Path.GetFileName(inc), out var where);
                    Add(found, fi, f, m.Index, m.Length, ProblemKind.Error,
                        $"<{inc}> doesn't exist in your engine" + (where != null && where.Count > 0 ? $". Did you mean <{where[0]}>?" : "."));
                }
            }
        }

        /// <summary>Strings emptied (quotes kept, same length), so code-looking text inside them isn't checked.</summary>
        /// <summary>Qt classes used without an #include that brings their header (followed through the real headers on disk).</summary>
        private static void CheckIncludes(IList<SourceFile> files, List<Finding> found)
        {
            var api = ApiIndex.Current;
            if (api == null || ApiIndex.QtInclude == null) return;
            // strings blanked (a class name in a message doesn't count), but #include "..." lines kept as they are
            var list = files.Select(f =>
            {
                string bare = f.Bare ?? "", blank = BlankStrings(bare);
                var a = bare.Split('\n');
                var b = blank.Split('\n');
                for (int i = 0; i < a.Length && i < b.Length; i++)
                    if (a[i].TrimStart().StartsWith("#")) b[i] = a[i];
                return (f.Name ?? "code", string.Join("\n", b));
            }).ToList();
            foreach (var m in IncludeCheck.Check(list, api))
                Add(found, m.File, files[m.File], m.Pos, m.Len, m.Sure ? ProblemKind.Error : ProblemKind.Warning,
                    $"{m.Cls} is used, but none of this file's #includes brings in its header: add #include <{m.Include}>" +
                    (m.Sure ? "" : " (some #includes couldn't be found, so this may be wrong)"));
        }

        /// <summary>
        /// std:: types used in a .h need their header, but the .h doesn't have to include it itself: every .cpp of a plugin
        /// includes StdAfx.h first, so whatever StdAfx.h brings in (followed through the real headers on disk) counts too.
        /// Error only when both chains were followed completely; else a warning.
        /// </summary>
        private static void CheckStdIncludes(IList<SourceFile> files, List<Finding> found)
        {
            int pch = -1;
            for (int i = 0; i < files.Count; i++)
                if (string.Equals(Path.GetFileName((files[i].Name ?? "").Replace('\\', '/')), "StdAfx.h", StringComparison.OrdinalIgnoreCase)) { pch = i; break; }

            List<(string, string)> list = null;
            var cache = new Dictionary<int, (HashSet<string> names, bool sure)>();
            (HashSet<string> names, bool sure) Reach(int i)
            {
                if (cache.TryGetValue(i, out var c)) return c;
                (HashSet<string>, bool)? r = null;
                try
                {
                    list ??= files.Select(f => (f.Name ?? "code", f.Bare ?? f.Code ?? "")).ToList();
                    r = IncludeCheck.IncludeNames(i, list, ApiIndex.Current);
                }
                catch { /* disk reading is extra */ }
                if (r == null)
                {
                    // no engine folder: only the file's own #include lines are known
                    var own = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    foreach (Match m in Regex.Matches(files[i].Bare ?? files[i].Code ?? "", @"^[ \t]*#[ \t]*include[ \t]*[<""]([^>""\r\n]+)[>""]", M))
                        own.Add(m.Groups[1].Value.Trim());
                    r = (own, false);
                }
                return cache[i] = r.Value;
            }

            for (int fi = 0; fi < files.Count; fi++)
            {
                if (!files[fi].IsHeader) continue;
                string t = files[fi].Bare ?? files[fi].Code ?? "";
                var reported = new HashSet<string>();
                foreach (var (use, inc) in StdHeaders)
                {
                    var um = Regex.Match(t, Regex.Escape(use) + @"\b");
                    if (!um.Success || reported.Contains(inc)) continue;
                    if (Regex.IsMatch(t, @"#\s*include\s*" + Regex.Escape(inc))) continue;
                    string bare = inc.Trim('<', '>');
                    var own = Reach(fi);
                    if (own.names.Contains(bare)) continue;
                    bool pchSure = true;
                    if (pch >= 0 && pch != fi)
                    {
                        var p = Reach(pch);
                        if (p.names.Contains(bare)) continue;
                        pchSure = p.sure;
                    }
                    reported.Add(inc);
                    bool sure = pch >= 0 && own.sure && pchSure;
                    Add(found, fi, files[fi], um.Index, use.Length, sure ? ProblemKind.Error : ProblemKind.Warning,
                        use + " needs #include " + inc + " in this file" +
                        (pch >= 0 && pch != fi
                            ? (sure ? " (StdAfx.h doesn't bring it in either)." : " (unless a header StdAfx.h includes brings it in).")
                            : " (unless StdAfx.h, which each .cpp includes first, brings it in)."));
                }
            }
        }

        private static string BlankStrings(string s)
        {
            var c = s.ToCharArray();
            for (int i = 0; i < c.Length; i++)
            {
                if (c[i] != '"' && c[i] != '\'') continue;
                if (c[i] == '\'' && i > 0 && char.IsLetterOrDigit(c[i - 1])) continue;   // digit separator 1'000
                char q = c[i++];
                while (i < c.Length && c[i] != q && c[i] != '\n')
                {
                    if (c[i] == '\\' && i + 1 < c.Length) { c[i] = ' '; i++; }
                    c[i] = ' ';
                    i++;
                }
            }
            return new string(c);
        }

        /// <summary>Up to n names closest to the wanted one (shared start / contained / few letters different).</summary>
        private static string Nearest(string want, HashSet<string> names, int n)
        {
            string w = want.ToLowerInvariant();
            return string.Join(", ", names
                .Where(x => !AllCapsName.IsMatch(x))
                .Select(x => (x, score: Score(w, x.ToLowerInvariant())))
                .Where(p => p.score < 100)
                .OrderBy(p => p.score).ThenBy(p => p.x.Length)
                .Take(n).Select(p => p.x));
        }

        private static readonly Regex AllCapsName = new(@"^[A-Z_][A-Z0-9_]+$");

        private static int Score(string a, string b)
        {
            if (b.Contains(a) || a.Contains(b)) return 1;
            int common = 0;
            while (common < a.Length && common < b.Length && a[common] == b[common]) common++;
            int lev = Levenshtein(a, b);
            int score = lev - common * 2;
            return lev <= Math.Max(3, a.Length / 2) || common >= 3 ? 10 + score : 100;
        }

        private static int Levenshtein(string a, string b)
        {
            var d = new int[a.Length + 1, b.Length + 1];
            for (int i = 0; i <= a.Length; i++) d[i, 0] = i;
            for (int j = 0; j <= b.Length; j++) d[0, j] = j;
            for (int i = 1; i <= a.Length; i++)
                for (int j = 1; j <= b.Length; j++)
                    d[i, j] = Math.Min(Math.Min(d[i - 1, j] + 1, d[i, j - 1] + 1), d[i - 1, j - 1] + (a[i - 1] == b[j - 1] ? 0 : 1));
            return d[a.Length, b.Length];
        }

        /// <summary>public / protected / private for a member declared in this class body (null if not found).</summary>
        private static string AccessOf(string body, string member, bool isStruct)
        {
            var decl = Regex.Match(body, @"[\w:<>\*&]\s+" + Regex.Escape(member) + @"\s*(?:=|;|\{|\[)");
            if (!decl.Success) return null;
            string access = isStruct ? "public" : "private";
            int depth = 0;
            // walk the body up to the declaration, only counting access labels at the class's own level
            for (int i = 0; i < decl.Index; i++)
            {
                char c = body[i];
                if (c == '{') depth++;
                else if (c == '}') depth--;
                else if (depth == 1 && (c == 'p') && (i == 0 || !char.IsLetterOrDigit(body[i - 1]) && body[i - 1] != '_'))
                {
                    var lab = Regex.Match(body.Substring(i, Math.Min(12, body.Length - i)), @"^(public|protected|private)\s*:(?!:)");
                    if (lab.Success) access = lab.Groups[1].Value;
                }
            }
            return access;
        }

        // ---------------------------------------------------------
        //  your own rules (CheckRules / cryengine-checks.md)
        // ---------------------------------------------------------
        private static void CheckUserRules(IList<SourceFile> files, int fi, List<Finding> found)
        {
            var f = files[fi];
            foreach (var rule in CheckRules.Rules)
            {
                foreach (var (start, len) in Scopes(f, rule.Where))
                {
                    string scope = f.Bare.Substring(start, len);
                    if (rule.When != null && !rule.When.IsMatch(scope)) continue;
                    string msg = rule.Say.Length > 0 ? rule.Say : rule.Title;
                    if (rule.Need != null && !rule.Need.IsMatch(scope))
                        Add(found, fi, f, start, Math.Min(len, 40), rule.Kind, msg);
                    if (rule.Forbid != null)
                        foreach (Match x in rule.Forbid.Matches(scope))
                        {
                            Add(found, fi, f, start + x.Index, x.Length, rule.Kind, msg);
                            break;   // once per place is enough
                        }
                }
            }
        }

        /// <summary>The parts of the file a rule looks at: (start, length) in the file text.</summary>
        private static IEnumerable<(int start, int len)> Scopes(SourceFile f, string where)
        {
            string t = f.Bare;
            switch (where)
            {
                case "header":
                    if (f.IsHeader) yield return (0, t.Length);
                    break;
                case "cpp":
                    if (!f.IsHeader) yield return (0, t.Length);
                    break;
                case "component":
                    foreach (Match m in Regex.Matches(t, @"\b(?:class|struct)\s+\w+\s*(?:final\s*)?:\s*public\s+IEntityComponent\b"))
                    {
                        int open = BodyStart(t, m.Index);
                        yield return (open, ClassBody(t, m.Index).Length);
                    }
                    break;
                case "per-frame":
                    foreach (Match m in Regex.Matches(t, @"\bProcessEvent\s*\([^)]*\)\s*(?:const\s*)?(?:override\s*)?\{"))
                    {
                        int open = m.Index + m.Length - 1;
                        yield return (open, BlockLength(t, open));
                    }
                    break;
                case "register":
                    foreach (Match m in Regex.Matches(t, @"\bvoid\s+Register\w*\s*\(\s*Schematyc::IEnvRegistrar\s*&\s*\w*\s*\)\s*\{"))
                    {
                        int open = m.Index + m.Length - 1;
                        yield return (open, BlockLength(t, open));
                    }
                    break;
                default:
                    yield return (0, t.Length);
                    break;
            }
        }

        /// <summary>Length from an opening { to its matching } (or to the end).</summary>
        private static int BlockLength(string t, int open)
        {
            int depth = 0;
            for (int i = open; i < t.Length; i++)
            {
                if (t[i] == '{') depth++;
                else if (t[i] == '}' && --depth == 0) return i - open + 1;
            }
            return t.Length - open;
        }

        /// <summary>Schematyc functions: pin types and BindInput/BindOutput, matched across the .h and .cpp.</summary>
        private static void CheckFunctions(IList<SourceFile> files, List<Finding> found)
        {
            for (int fi = 0; fi < files.Count; fi++)
            {
                var f = files[fi];
                foreach (Match m in Regex.Matches(f.Bare, @"(?:auto|\w+)\s+(\w+)\s*=\s*SCHEMATYC_MAKE_ENV_FUNCTION\s*\(\s*&\s*(\w+)::(\w+)"))
                {
                    string var = m.Groups[1].Value, cls = m.Groups[2].Value, method = m.Groups[3].Value;
                    var decl = FindDeclaration(files, cls, method);
                    if (decl == null) continue;     // not in these files: can't judge
                    var (retType, pars) = decl.Value;

                    // pin types
                    for (int p = 0; p < pars.Count; p++)
                        if (BadPinType.IsMatch(StripName(pars[p])))
                            Add(found, fi, f, m.Groups[3].Index, method.Length, ProblemKind.Error,
                                $"{method}: parameter \"{pars[p].Trim()}\" can't be a Schematyc pin. Text = Schematyc::CSharedString; also float, int, bool, Vec3, EntityId, an enum.");
                    if (retType != "void" && BadPinType.IsMatch(retType))
                        Add(found, fi, f, m.Groups[3].Index, method.Length, ProblemKind.Error,
                            $"{method}: return type \"{retType}\" can't be a Schematyc pin.");

                    // binds: 0 = return value, parameters from 1 (only up to the next registered function,
                    // since every function usually reuses the name pFunction)
                    int regionEnd = f.Bare.IndexOf("SCHEMATYC_MAKE_ENV_", m.Index + m.Length, StringComparison.Ordinal);
                    if (regionEnd < 0) regionEnd = f.Bare.Length;
                    string region = f.Bare.Substring(m.Index, regionEnd - m.Index);
                    var binds = Regex.Matches(region, @"\b" + Regex.Escape(var) + @"\s*->\s*Bind(Input|Output)\s*\(\s*(\d+)");
                    var bound = new HashSet<int>();
                    foreach (Match b in binds)
                    {
                        int idx = int.Parse(b.Groups[2].Value);
                        bound.Add(idx);
                        if (b.Groups[1].Value == "Input" && idx == 0)
                            Add(found, fi, f, m.Index + b.Index, b.Length, ProblemKind.Error,
                                $"{method}: pin 0 is the return value; the first parameter is BindInput(1, ...).");
                    }
                    for (int p = 0; p < pars.Count; p++)
                        if (!bound.Contains(p + 1))
                        {
                            // a non-const reference parameter is an extra OUTPUT pin (bool PlacePiece(ExplicitEntityId& outEntity))
                            bool isOut = pars[p].Contains('&') && !Regex.IsMatch(pars[p], @"\bconst\b");
                            Add(found, fi, f, m.Groups[3].Index, method.Length, ProblemKind.Error,
                                $"{method}: parameter {p + 1} (\"{pars[p].Trim()}\") is not bound: add {var}->Bind{(isOut ? "Output" : "Input")}({p + 1}, 'abcd', \"Name\");");
                            break;
                        }
                    if (retType != "void" && !bound.Contains(0))
                        Add(found, fi, f, m.Groups[3].Index, method.Length, ProblemKind.Error,
                            $"{method}: returns {retType} but has no {var}->BindOutput(0, 'abcd', \"Name\");");
                }
            }
        }

        /// <summary>
        /// Project rule (guide STEP 4c): every AddMember property also has a Schematyc node that changes it.
        /// Only judged when the files include the .cpp that registers the component (else the nodes could be elsewhere).
        /// A node counts when it is named Set&lt;Name&gt; or its code assigns the member.
        /// </summary>
        private static void CheckPropertyNodes(IList<SourceFile> files, List<Finding> found)
        {
            string all = string.Join("\n", files.Select(f => f.Bare));
            foreach (Match reg in Regex.Matches(all, @"SCHEMATYC_MAKE_ENV_COMPONENT\s*\(\s*(\w+)\s*\)"))
            {
                string cls = reg.Groups[1].Value;
                var registered = Regex.Matches(all, @"SCHEMATYC_MAKE_ENV_FUNCTION\s*\(\s*&\s*" + Regex.Escape(cls) + @"::(\w+)")
                                      .Select(m => m.Groups[1].Value).Distinct().ToList();
                for (int fi = 0; fi < files.Count; fi++)
                {
                    var f = files[fi];
                    foreach (Match am in Regex.Matches(f.Bare, @"AddMember\s*\(\s*&\s*" + Regex.Escape(cls) + @"::(\w+)"))
                    {
                        string member = am.Groups[1].Value;
                        string nice = NiceName(member);
                        bool hasNode = registered.Any(r =>
                            r.Equals("Set" + nice, StringComparison.OrdinalIgnoreCase) ||
                            Regex.IsMatch(MethodBody(files, cls, r), @"\b" + Regex.Escape(member) + @"\b\s*(?:=[^=]|\+=|-=|\*=|/=)"));
                        if (hasNode) continue;
                        Add(found, fi, f, am.Groups[1].Index, member.Length, ProblemKind.Error,
                            $"Property {member} has no node to change it: add a public void Set{nice}(...) that sets it, and register it in the .cpp " +
                            $"with SCHEMATYC_MAKE_ENV_FUNCTION + BindInput(1, ...) " + ProjectRuleTag + ".");
                    }
                }
            }
        }

        /// <summary>
        /// Project rule (guide STEP 4c): every component has a bool m_bEnabled property, and its update code returns when it's off.
        /// (The SetEnabled node is then required by the property-node check.)
        /// </summary>
        private static void CheckEnabled(IList<SourceFile> files, List<Finding> found)
        {
            for (int fi = 0; fi < files.Count; fi++)
            {
                var f = files[fi];
                foreach (Match m in Regex.Matches(f.Bare, @"\b(?:class|struct)\s+(\w+)\s*(?:final\s*)?:\s*public\s+IEntityComponent\b"))
                {
                    string cls = m.Groups[1].Value;
                    string body = ClassBody(f.Bare, m.Index);
                    if (!Regex.IsMatch(body, @"\bReflectType\s*\(")) continue;     // reported elsewhere
                    var enabled = Regex.Match(body, @"AddMember\s*\(\s*&\s*" + Regex.Escape(cls) + @"::(m_bEnabled|m_enabled|m_bActive)\b");
                    if (!enabled.Success)
                    {
                        Add(found, fi, f, m.Groups[1].Index, cls.Length, ProblemKind.Error,
                            $"{cls} has no on/off: add bool m_bEnabled = true; as the first AddMember property (\"Enabled\") and a SetEnabled(bool) node " + ProjectRuleTag + ".");
                        continue;
                    }
                    string member = enabled.Groups[1].Value;
                    string pe = MethodBody(files, cls, "ProcessEvent");
                    if (pe.Length > 0 && Regex.IsMatch(pe, @"EEvent::Update") && !Regex.IsMatch(pe, @"\b" + member + @"\b"))
                        Add(found, fi, f, m.Groups[1].Index, cls.Length, ProblemKind.Error,
                            $"{cls}'s update code doesn't check {member}: start it with if (!{member}) return; so Enabled = off really stops it " + ProjectRuleTag + ".");
                }
            }
        }

        /// <summary>m_liftForce -> LiftForce, m_bEnabled -> Enabled, m_fSpeed -> Speed.</summary>
        private static string NiceName(string member)
        {
            string n = Regex.Replace(member, @"^m_", "");
            n = Regex.Replace(n, @"^(?:b|f|n|i|p|s|v|q|sz)(?=[A-Z])", "");
            return n.Length == 0 ? member : char.ToUpperInvariant(n[0]) + n.Substring(1);
        }

        /// <summary>The code of Class::Method (inline in the class, or Class::Method(...) { ... } in a .cpp); "" if not found.</summary>
        private static string MethodBody(IList<SourceFile> files, string cls, string method)
        {
            foreach (var f in files)
            {
                string t = f.Bare;
                foreach (Match m in Regex.Matches(t, @"\b(?:" + Regex.Escape(cls) + @"::)?" + Regex.Escape(method) + @"\s*\([^)]*\)\s*(?:const\s*)?(?:override\s*)?\{"))
                {
                    int open = m.Index + m.Length - 1;
                    return t.Substring(open, BlockLength(t, open));
                }
            }
            return "";
        }

        /// <summary>Return type + parameter list of Class::Method, from an in-class declaration or a Class::Method definition.</summary>
        private static (string ret, List<string> pars)? FindDeclaration(IList<SourceFile> files, string cls, string method)
        {
            foreach (var f in files)
            {
                string t = f.Bare;
                Match m = null;
                var cm = Regex.Match(t, @"\b(?:class|struct)\s+" + Regex.Escape(cls) + @"\b[^;{]*\{");
                if (cm.Success)
                {
                    string body = ClassBody(t, cm.Index);
                    var dm = Regex.Match(body, @"(?:^|[;{}\n])\s*(?:virtual\s+|static\s+|inline\s+)*([\w:<>]+(?:\s*[\*&])?)\s+" + Regex.Escape(method) + @"\s*\(([^)]*)\)");
                    if (dm.Success) m = dm;
                }
                m ??= Regex.Match(t, @"([\w:<>]+(?:\s*[\*&])?)\s+" + Regex.Escape(cls) + @"::" + Regex.Escape(method) + @"\s*\(([^)]*)\)");
                if (m == null || !m.Success) continue;
                string ret = m.Groups[1].Value.Trim();
                string plist = m.Groups[2].Value.Trim();
                var pars = plist.Length == 0 || plist == "void" ? new List<string>() : SplitParams(plist);
                return (ret, pars);
            }
            return null;
        }

        private static List<string> SplitParams(string s)
        {
            var list = new List<string>();
            int depth = 0, start = 0;
            for (int i = 0; i < s.Length; i++)
            {
                if (s[i] == '<' || s[i] == '(') depth++;
                else if (s[i] == '>' || s[i] == ')') depth--;
                else if (s[i] == ',' && depth == 0) { list.Add(s.Substring(start, i - start)); start = i + 1; }
            }
            list.Add(s.Substring(start));
            return list.Select(p => p.Split('=')[0].Trim()).Where(p => p.Length > 0).ToList();
        }

        /// <summary>"const char* fileName" -> "const char*" (the type only).</summary>
        private static string StripName(string param)
        {
            var m = Regex.Match(param.Trim(), @"^(.*?[\*&\s])(\w+)$");
            return m.Success ? m.Groups[1].Value.Trim() : param.Trim();
        }

        private static void CheckDuplicateGuids(IList<SourceFile> files, List<Finding> found)
        {
            var seen = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            for (int fi = 0; fi < files.Count; fi++)
            {
                foreach (Match g in Regex.Matches(files[fi].Code, @"\{[0-9A-Fa-f]{8}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{12}\}"))
                {
                    if (IsInComment(files[fi].Bare, g.Index)) continue;
                    if (seen.ContainsKey(g.Value))
                        Add(found, fi, files[fi], g.Index, g.Length, ProblemKind.Error,
                            "This GUID is used twice: every component, function and signal needs its own ({NEW-GUID}).");
                    else seen[g.Value] = fi;
                }
            }

            // a GUID that ANOTHER file of the game project already has (copied from another component). Only for files with
            // a name: a file's own GUIDs on disk are not a copy, and an unnamed fragment can't be told apart from its file.
            var names = new HashSet<string>(files.Where(x => x.Name != null).Select(x => Path.GetFileName(x.Name)), StringComparer.OrdinalIgnoreCase);
            for (int fi = 0; fi < files.Count; fi++)
            {
                if (files[fi].Name == null) continue;
                foreach (Match g in Regex.Matches(files[fi].Code, @"""(\{[0-9A-Fa-f]{8}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{12}\})""_cry_guid"))
                {
                    if (IsInComment(files[fi].Bare, g.Index)) continue;
                    var others = GameGuids.FilesWith(g.Groups[1].Value).Where(p => !names.Contains(Path.GetFileName(p))).ToList();
                    if (others.Count > 0)
                        Add(found, fi, files[fi], g.Groups[1].Index, g.Groups[1].Length, ProblemKind.Error,
                            "This GUID is already used in " + string.Join(", ", others.Take(2)) + ": a copied GUID breaks both. " +
                            "New code writes {NEW-GUID} here; in an existing file, give the COPY a new GUID and keep the original's " + ProjectGuidTag + ".");
                }
            }
        }

        // ---------------------------------------------------------
        private static void Rule(List<Finding> found, int fi, SourceFile f, string pattern, ProblemKind kind, string message)
        {
            var m = Regex.Match(f.Bare, pattern);
            if (m.Success) Add(found, fi, f, m.Index, m.Length, kind, message);
        }

        private static void Add(List<Finding> found, int fi, SourceFile f, int start, int length, ProblemKind kind, string message)
        {
            string code = f.Code ?? "";
            start = Math.Clamp(start, 0, code.Length);
            int line = 0;
            for (int i = 0; i < start; i++) if (code[i] == '\n') line++;
            if (found.Any(x => x.File == fi && x.Problem.Line == line && x.Problem.Message == message)) return;
            found.Add(new Finding
            {
                File = fi,
                Problem = new Problem { Kind = kind, Start = start, Length = Math.Max(1, Math.Min(length, code.Length - start)), Line = line, Message = message },
            });
        }

        /// <summary>Text of a class from its opening { to the matching } (or to the end).</summary>
        private static string ClassBody(string t, int classIndex)
        {
            int open = BodyStart(t, classIndex);
            if (open >= t.Length) return "";
            int depth = 0;
            for (int i = open; i < t.Length; i++)
            {
                if (t[i] == '{') depth++;
                else if (t[i] == '}' && --depth == 0) return t.Substring(open, i - open + 1);
            }
            return t.Substring(open);
        }

        private static int BodyStart(string t, int classIndex)
        {
            int open = t.IndexOf('{', classIndex);
            return open < 0 ? t.Length : open;
        }

        /// <summary>Comments replaced by spaces (newlines kept), so positions still match the real text.</summary>
        private static string BlankComments(string s)
        {
            var c = s.ToCharArray();
            int i = 0;
            while (i < c.Length)
            {
                if (c[i] == '"' || c[i] == '\'')
                {
                    char q = c[i++];
                    while (i < c.Length && c[i] != q && c[i] != '\n') { if (c[i] == '\\') i++; i++; }
                    i++;
                }
                else if (c[i] == '/' && i + 1 < c.Length && c[i + 1] == '/')
                {
                    while (i < c.Length && c[i] != '\n') c[i++] = ' ';
                }
                else if (c[i] == '/' && i + 1 < c.Length && c[i + 1] == '*')
                {
                    c[i++] = ' '; c[i++] = ' ';
                    while (i < c.Length && !(c[i] == '*' && i + 1 < c.Length && c[i + 1] == '/')) { if (c[i] != '\n') c[i] = ' '; i++; }
                    if (i < c.Length) { c[i++] = ' '; if (i < c.Length) c[i++] = ' '; }
                }
                else i++;
            }
            return new string(c);
        }

        private static bool IsInComment(string bare, int index) => index < bare.Length && bare[index] == ' ';
    }
}
