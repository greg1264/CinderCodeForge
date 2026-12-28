// CinderCode Forge - Copyright (C) 2026 Gform
// SPDX-License-Identifier: GPL-3.0-or-later. Additional terms (keep the credit, mark changes): see NOTICE.md
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace CppSnippetPad
{
    /// <summary>
    /// Functions a C++ answer calls that exist nowhere (2.55). On 2026-12-26 the agent wrote GetLMToWold() and GetJointSpecificationByName(): words that are in
    /// no file of the engine or the game, while it said "UNCHECKED: nothing".
    ///  - Called: every function the files call and don't declare themselves (pure text work);
    ///  - InRealCode: is that word in the code of the engine / game (the file index), other than in files the answer replaces?
    /// Only "the word is in no code file at all" counts. A real name used on the wrong class is for the class check and the compiler.
    /// </summary>
    internal static class CalledNames
    {
        public sealed class Call
        {
            public int File, Line;        // Line is 0-based
            public string Name;
            public string Shown;          // as it is in the code: "->GetLMToWold("
        }

        private static readonly HashSet<string> Keywords = new(("if for while switch return sizeof alignof alignas decltype typeid catch new delete throw else do case goto operator static_cast const_cast dynamic_cast " +
            "reinterpret_cast static_assert noexcept explicit using typename template typedef and or not xor co_return co_await co_yield defined requires").Split(' '), StringComparer.Ordinal);
        /// <summary>Words that can stand before a call; any other word before a name declares it ("Vec3 Foo", "auto x").</summary>
        private static readonly HashSet<string> BeforeCall = new("return else new delete throw case do and or not xor co_return co_await co_yield goto in".Split(' '), StringComparer.Ordinal);

        private static readonly Regex CallRx = new(@"(?<![\w#])([A-Za-z_]\w*)\s*(?:<[^<>;(){}]*(?:<[^<>;(){}]*>[^<>;(){}]*)*>)?\s*\(", RegexOptions.Compiled);
        private static readonly Regex DeclRx = new(@"\b([A-Za-z_]\w*)([ \t\r\n]*[*&>]*[ \t\r\n]*)\b([A-Za-z_]\w*)\b", RegexOptions.Compiled);

        /// <summary>The functions these files call but don't declare: each name once, where it is used first.</summary>
        public static List<Call> Called(IReadOnlyList<string> codes)
        {
            var masked = codes.Select(c => AnswerChecks.Mask((c ?? "").Replace("\r\n", "\n"))).ToList();
            var own = new HashSet<string>(StringComparer.Ordinal);
            foreach (var t in masked) Declared(t, own);
            var seen = new HashSet<string>(StringComparer.Ordinal);
            var list = new List<Call>();
            for (int i = 0; i < masked.Count; i++)
            {
                string t = Regex.Replace(masked[i], @"^[ \t]*#[ \t]*include[^\n]*", m => new string(' ', m.Length), RegexOptions.Multiline);
                foreach (Match m in CallRx.Matches(t))
                {
                    string name = m.Groups[1].Value;
                    if (Keywords.Contains(name) || own.Contains(name) || seen.Contains(name) || !Judged(name)) continue;
                    int p = m.Index - 1;
                    while (p >= 0 && char.IsWhiteSpace(t[p])) p--;
                    string how = p >= 0 && t[p] == '.' ? "." : p >= 1 && t[p] == '>' && t[p - 1] == '-' ? "->" : p >= 1 && t[p] == ':' && t[p - 1] == ':' ? "::" : "";
                    if (how == "::" && Regex.IsMatch(t.Substring(Math.Max(0, p - 120), Math.Min(120, p) + 1), @"\b(?:std|boost|fmt)\s*::[\w:\s<>,*&]*$")) continue;
                    // a plain function can be from Windows or the C library, and those headers aren't in the folders: only the engine's own style (CryLog, CRY_ASSERT) is judged
                    if ((how == "" || how == "::" && (p < 2 || !(char.IsLetterOrDigit(t[p - 2]) || t[p - 2] is '_' or '>'))) && !Regex.IsMatch(name, @"^Cry[A-Z]|^[A-Z][A-Z0-9]*_[A-Z0-9_]+$")) continue;
                    seen.Add(name);
                    list.Add(new Call { File = i, Line = t.AsSpan(0, m.Index).Count('\n'), Name = name, Shown = how + name + "(" });
                }
            }
            return list;
        }

        /// <summary>
        /// Names that can be judged: an engine-style name (GetWorldTM, setReadOnly, CRY_ASSERT). All small letters is the C / C++ library's style, and that isn't in the folders;
        /// m_x( and s_x( are the code's own members.
        /// </summary>
        private static bool Judged(string name) =>
            name.Length >= 4 && name.Any(char.IsUpper) && !Regex.IsMatch(name, @"^(?:_|[mgs]_)");

        /// <summary>Every name the code declares: functions, types, macros, variables, parameters, lambdas.</summary>
        private static void Declared(string t, HashSet<string> own)
        {
            foreach (Match m in Regex.Matches(t, @"#\s*define\s+(\w+)|\b(?:class|struct|enum|union|namespace|using|concept)\s+(?:class\s+|struct\s+)?(?:\w+_API\s+)?(\w+)"))
                own.Add(m.Groups[1].Success ? m.Groups[1].Value : m.Groups[2].Value);
            // two names in a row: the second is declared ("Vec3 Foo", "IEntity* Foo", "auto Foo"). "a * Foo(b)" is a sum, "return Foo(b)" a call
            for (var m = DeclRx.Match(t); m.Success; m = DeclRx.Match(t, m.Groups[3].Index))
            {
                string first = m.Groups[1].Value, mid = m.Groups[2].Value;
                if (mid.Length == 0 || BeforeCall.Contains(first)) continue;
                string marks = mid.Trim();
                if (marks.Length > 0 && char.IsWhiteSpace(mid[0]) && char.IsWhiteSpace(mid[^1])) continue;
                own.Add(m.Groups[3].Value);
            }
            // "std::vector<int> Foo(", "TArray<X>& Foo("
            foreach (Match m in Regex.Matches(t, @"[\w)*&>]\s*>\s*[&*]*\s*(\w+)\s*[(;=,){]")) if (!m.Value.Contains("->")) own.Add(m.Groups[1].Value);
            // a function of a class that is defined here: X::Foo(...) {
            foreach (Match m in Regex.Matches(t, @"\b\w+(?:<[^<>;(){}]*>)?\s*::\s*~?(\w+)\s*\("))
            {
                int close = AnswerChecks.MatchClose(t, m.Index + m.Length - 1, '(', ')');
                if (close > 0 && AnswerChecks.BodyAfterParams(t, close + 1) >= 0) own.Add(m.Groups[1].Value);
            }
        }

        // ---------------------------------------------------------
        //  the real code
        // ---------------------------------------------------------
        private static readonly HashSet<string> CodeExts = new(StringComparer.OrdinalIgnoreCase) { ".h", ".hpp", ".hxx", ".inl", ".ipp", ".tpp", ".inc", ".c", ".cc", ".cpp", ".cxx" };
        internal static bool IsCode(string path) => CodeExts.Contains(Path.GetExtension(path));

        /// <summary>
        /// Those of the names that no code file of these folders has. replaced: file names the answer has itself (an older copy of them proves nothing).
        /// Files over 2 MB aren't in the index: they are read, but only when a name is still missing.
        /// </summary>
        public static HashSet<string> NotIn(IEnumerable<string> names, IReadOnlyList<FileIndex> folders, IEnumerable<string> replaced)
        {
            var own = new HashSet<string>(replaced.Where(n => n != null).Select(n => Path.GetFileName(n.Replace('\\', '/'))), StringComparer.OrdinalIgnoreCase);
            bool Counts(string f) => IsCode(f) && !own.Contains(Path.GetFileName(f.Replace('\\', '/')));
            var missing = new HashSet<string>(names, StringComparer.Ordinal);
            missing.RemoveWhere(n => folders.Any(f => f.Candidates(" " + n + " ")?.Any(Counts) != false));
            foreach (var big in folders.SelectMany(f => f.TooBigToIndex()).Where(Counts))
            {
                if (missing.Count == 0) break;
                try
                {
                    if (new FileInfo(big).Length > 40_000_000) continue;
                    string text = File.ReadAllText(big);
                    missing.RemoveWhere(n => text.Contains(n, StringComparison.Ordinal));      // (no regex: these files are long, and there can be many)
                }
                catch { }
            }
            return missing;
        }

        /// <summary>Can the app tell whether a function exists? (The engine is set and its index is ready.)</summary>
        public static bool Ready => Folders() != null;

        /// <summary>The index of every folder with C++ code. Null when the engine isn't set, or an index isn't ready yet: then nothing can be said.</summary>
        public static List<FileIndex> Folders()
        {
            var roots = AgentTools.Roots();
            if (roots.All(r => r.Label != "engine")) return null;
            var list = new List<FileIndex>();
            foreach (var r in roots)
            {
                if (r.Label is "library" or "csharp" or "assets" || AgentTools.OuterOf(r.Path, roots) != null) continue;
                var idx = FileIndexes.Get(r.Label, r.Path);
                if (idx == null) return null;
                list.Add(idx);
            }
            return list;
        }

        /// <summary>
        /// The called functions that exist nowhere, with real names that look like them. openFiles: what is open in the pad (it may not be saved yet).
        /// Empty when all is well, and also when the index isn't there to tell.
        /// </summary>
        public static List<(Call call, string message)> Missing(IReadOnlyList<(string name, string code)> files, IEnumerable<(string name, string text)> openFiles = null)
        {
            var hits = new List<(Call, string)>();
            var cpp = files.Where(f => f.name != null && IsCode(f.name)).ToList();
            if (cpp.Count == 0) return hits;
            var folders = Folders();
            if (folders == null) return hits;
            var calls = Called(cpp.Select(f => f.code).ToList());
            var names = cpp.Select(f => Path.GetFileName(f.name.Replace('\\', '/'))).ToHashSet(StringComparer.OrdinalIgnoreCase);
            var missing = NotIn(calls.Select(c => c.Name), folders, names);
            foreach (var (name, text) in openFiles ?? Array.Empty<(string, string)>())
                if (missing.Count > 0 && text != null && !names.Contains(Path.GetFileName((name ?? "").Replace('\\', '/')))) missing.RemoveWhere(n => Regex.IsMatch(text, @"\b" + n + @"\b"));
            if (missing.Count == 0) return hits;
            var api = ApiIndex.Current;
            string all = string.Join("\n", cpp.Select(f => f.code));
            foreach (var c in calls.Where(c => missing.Contains(c.Name)))
            {
                var like = Similar(c.Name, api, all);
                c.File = files.ToList().FindIndex(f => ReferenceEquals(f.code, cpp[c.File].code));
                hits.Add((c, c.Name + "() doesn't exist: the word is in no code file of your engine or game." + (like.Count > 0 ? " Real ones that look like it: " + string.Join("; ", like) + "." : "")));
            }
            return hits;
        }

        /// <summary>The message that sends an answer back to the agent, or null.</summary>
        public static string Check(IReadOnlyList<(string name, string code)> files, IEnumerable<(string name, string text)> openFiles = null)
        {
            var hits = Missing(files, openFiles);
            if (hits.Count == 0) return null;
            return "These functions in your files don't exist. The app looked each name up in every code file of the engine and the game:\n- " +
                   string.Join("\n- ", hits.Take(20).Select(h => files[h.call.File].name + " line " + (h.call.Line + 1) + ": " + h.message)) +
                   "\nLook up the real function for each one (class_api on the class you call it on, or search_code for how the user's own code does the same thing). Don't guess another name. " +
                   "A real function may take or return something else: change the code around it too. Then send every file that changes again, whole. " +
                   "(If a name is right after all, because a macro makes it or it is in a library outside these folders: answer only NO CHANGE.)";
        }

        // ---------------------------------------------------------
        //  real names that look like it
        // ---------------------------------------------------------
        private static List<string> Parts(string name) =>
            Regex.Matches(name, @"[A-Z]+(?![a-z])|[A-Z]?[a-z]+|\d+").Select(m => m.Value.ToLowerInvariant()).ToList();

        private static bool SamePart(string a, string b) => a == b || a.Length >= 4 && b.Length >= 4 && Math.Abs(a.Length - b.Length) <= 1 && NameMatch.Distance(a, b) <= (Math.Min(a.Length, b.Length) >= 5 ? 1 : 2);

        /// <summary>Up to 3 functions of real classes whose name has the same parts (GetJointSpecificationByName: GetJointNameByID). The classes the code uses come first.</summary>
        public static List<string> Similar(string name, ApiIndex api, string code)
        {
            var found = new List<(double score, string text)>();
            if (api == null) return new List<string>();
            var want = Parts(name);
            var plain = new HashSet<string> { "get", "set", "is", "by", "to", "on", "the", "has", "find", "add" };
            double Weight(string p) => plain.Contains(p) ? 0.4 : 1;
            double total = want.Sum(Weight);
            if (total <= 0) return new List<string>();
            foreach (var c in api.Classes.Values)
            {
                bool used = Regex.IsMatch(c.Name, @"^\w+$") && code.Contains(c.Name, StringComparison.Ordinal);
                foreach (var (m, sigs) in c.Methods)
                {
                    if (m.Length < 4 || sigs.Count == 0 || sigs[0].Access != "public") continue;
                    var have = Parts(m);
                    double same = want.Where(w => have.Any(h => SamePart(w, h))).Sum(Weight);
                    if (same < 1) continue;
                    double score = same / (total + have.Where(h => !want.Any(w => SamePart(w, h))).Sum(Weight)) + (used ? 0.15 : 0);
                    if (score >= 0.5) found.Add((score, c.Name + "::" + m));
                }
            }
            return found.OrderByDescending(f => f.score).ThenBy(f => f.text.Length).Select(f => f.text).Distinct().Take(3).ToList();
        }
    }
}
