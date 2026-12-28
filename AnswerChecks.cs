// CinderCode Forge - Copyright (C) 2026 Gform
// SPDX-License-Identifier: GPL-3.0-or-later. Additional terms (keep the credit, mark changes): see NOTICE.md

using System.Text;
using System.Text.RegularExpressions;

namespace CppSnippetPad
{
    /// <summary>
    /// Checks that look at the whole answer, not one file at a time:
    /// - a file given twice: the LATER copy is the one that counts (it has the fix), unless it is only a piece of the file;
    /// - m_ members a class uses in its .cpp but never declared (in the class, or in a base class found in the real code).
    /// Pure text work: tested in a console harness against the user's real engine and game code.
    /// </summary>
    public static class AnswerChecks
    {
        // =========================================================
        //  a file given twice
        // =========================================================

        /// <summary>
        /// True when the later copy of a file is the whole file (so it replaces the earlier one).
        /// False when it is clearly only a piece: no #include / #pragma once while the earlier copy had them,
        /// or less than half as many lines.
        /// </summary>
        public static bool IsWholeCopy(string later, string earlier)
        {
            later ??= ""; earlier ??= "";
            static int Lines(string s) => s.Split('\n').Count(l => l.Trim().Length > 0);
            static bool Top(string s) => s.Contains("#include") || s.Contains("#pragma once");
            if (Top(earlier) && !Top(later)) return false;
            return Lines(later) * 2 >= Lines(earlier);
        }

        // =========================================================
        //  m_ members that were never declared
        // =========================================================

        /// <summary>A class or struct: its body text (comments blanked) and the names of its bases.</summary>
        public sealed class ClassInfo
        {
            public string Name = "";
            public string Body = "";
            public List<string> Bases = new();
            public List<string> TemplateParams = new();   // template<typename T> class X : public T  -> "T"
            public int File = -1;          // index in the answer's files, -1 = found in the real code
        }

        public sealed class MemberHit
        {
            public int File, Line;         // Line is 0-based
            public string Member = "", Class = "", Message = "";
        }

        /// <summary>
        /// m_ names that a member function of a class from the answer uses, but that the class never declares.
        /// findOutside(name) finds a base class that isn't in the answer (in the real engine / game headers), or null.
        /// A base that can't be found at all means "can't tell": nothing is reported for that class then.
        /// </summary>
        public static List<MemberHit> UndeclaredMembers(IList<(string Name, string Code)> files, Func<string, ClassInfo> findOutside)
        {
            var hits = new List<MemberHit>();
            var masked = files.Select(f => Mask((f.Code ?? "").Replace("\r\n", "\n"))).ToList();

            // every class the answer defines (a class given in two copies: both bodies count)
            var mine = new Dictionary<string, List<ClassInfo>>(StringComparer.Ordinal);
            for (int i = 0; i < files.Count; i++)
                foreach (var c in ClassesIn(masked[i]))
                {
                    c.File = i;
                    if (!mine.TryGetValue(c.Name, out var l)) mine[c.Name] = l = new List<ClassInfo>();
                    l.Add(c);
                }
            if (mine.Count == 0) return hits;

            var outsideCache = new Dictionary<string, ClassInfo>(StringComparer.Ordinal);
            ClassInfo Outside(string name)
            {
                if (outsideCache.TryGetValue(name, out var c)) return c;
                try { c = findOutside?.Invoke(name); } catch { c = null; }
                outsideCache[name] = c;
                return c;
            }

            // all m_ names a class has (its own + its bases'); sure = false when a base couldn't be found
            var known = new Dictionary<string, (HashSet<string> names, bool sure)>(StringComparer.Ordinal);
            (HashSet<string> names, bool sure) Known(string cls, int depth)
            {
                if (known.TryGetValue(cls, out var k)) return k;
                var names = new HashSet<string>(StringComparer.Ordinal);
                bool sure = true;
                List<ClassInfo> defs = mine.TryGetValue(cls, out var m) ? m : null;
                if (defs == null) { var o = Outside(cls); if (o != null) defs = new List<ClassInfo> { o }; }
                if (defs == null || depth > 8) { known[cls] = (names, false); return (names, false); }
                known[cls] = (names, true);   // (a class that is its own base can't loop)
                foreach (var d in defs)
                {
                    foreach (Match x in Regex.Matches(d.Body, @"\bm_\w+")) names.Add(x.Value);
                    foreach (var b in d.Bases)
                    {
                        if (b == cls) continue;
                        // a template argument (CDockableWidgetT<QWidget> : public T) is a Qt widget here; Qt classes declare no
                        // m_ members in their headers (their data is behind a d-pointer): both add nothing and are not "unknown"
                        if (d.TemplateParams.Contains(b)) continue;
                        if (Regex.IsMatch(b, @"^Q[A-Z]\w*$") && !mine.ContainsKey(b) && Outside(b) == null) continue;
                        var kb = Known(b, depth + 1);
                        names.UnionWith(kb.names);
                        sure &= kb.sure;
                    }
                }
                known[cls] = (names, sure);
                return (names, sure);
            }

            var reported = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < files.Count; i++)
            {
                string t = masked[i];
                foreach (Match d in Regex.Matches(t, @"\b(\w+)\s*::\s*(~?\w+)\s*\("))
                {
                    string cls = d.Groups[1].Value;
                    if (!mine.ContainsKey(cls)) continue;
                    int open = d.Index + d.Length - 1;               // the ( of the parameters
                    int close = MatchClose(t, open, '(', ')');
                    if (close < 0) continue;
                    int bodyOpen = BodyAfterParams(t, close + 1);    // the { of the body (after const / override / init list)
                    if (bodyOpen < 0) continue;
                    int bodyClose = MatchClose(t, bodyOpen, '{', '}');
                    if (bodyClose < 0) bodyClose = t.Length - 1;

                    var k = Known(cls, 0);
                    if (!k.sure) continue;                           // a base we couldn't read: can't tell
                    foreach (Match u in Regex.Matches(t.Substring(open, bodyClose - open + 1), @"(?<![\w])m_\w+"))
                    {
                        int at = open + u.Index;
                        if (AfterAccess(t, at)) continue;            // other.m_x / p->m_x / Other::m_x: not this class's
                        if (k.names.Contains(u.Value)) continue;
                        if (!reported.Add(cls + "::" + u.Value)) continue;
                        var def = mine[cls][0];
                        string where = def.File >= 0 && files[def.File].Name != null ? files[def.File].Name : "the class";
                        hits.Add(new MemberHit
                        {
                            File = i,
                            Line = LineOf(t, at),
                            Member = u.Value,
                            Class = cls,
                            Message = u.Value + " is not a member of " + cls + " (not declared in the class" +
                                      (def.Bases.Count > 0 ? " or its bases" : "") + "): declare it in " + where + ", or don't use it",
                        });
                    }
                }
            }
            return hits;
        }

        /// <summary>The definition of a class / struct in a header's text (for a base class found in the real code), or null.</summary>
        public static ClassInfo FindClassIn(string code, string name)
        {
            string t = Mask((code ?? "").Replace("\r\n", "\n"));
            return ClassesIn(t).FirstOrDefault(c => c.Name == name);
        }

        // =========================================================
        //  helpers
        // =========================================================

        private static readonly Regex ClassHead = new(
            @"(?<!\benum\s+)\b(?:class|struct)\s+(?:\w+\s+)?(?!final\b)(\w+)\s*(?:final\s*)?(?::\s*(?<bases>[^{;()]*))?\{",
            RegexOptions.Compiled);

        private static List<ClassInfo> ClassesIn(string masked)
        {
            var list = new List<ClassInfo>();
            foreach (Match m in ClassHead.Matches(masked))
            {
                int open = m.Index + m.Length - 1;
                int close = MatchClose(masked, open, '{', '}');
                if (close < 0) close = masked.Length - 1;
                var c = new ClassInfo { Name = m.Groups[1].Value, Body = masked.Substring(open, close - open + 1) };
                if (m.Groups["bases"].Success) c.Bases = BaseNames(m.Groups["bases"].Value);
                // template<typename T, class U> right before the class: its parameter names
                var tp = Regex.Match(masked.Substring(Math.Max(0, m.Index - 300), Math.Min(300, m.Index)), @"template\s*<([^<>]*)>\s*$");
                if (tp.Success)
                    foreach (Match p in Regex.Matches(tp.Groups[1].Value, @"\b(?:typename|class)\s+(\w+)")) c.TemplateParams.Add(p.Groups[1].Value);
                list.Add(c);
            }
            return list;
        }

        private static List<string> BaseNames(string text)
        {
            var list = new List<string>();
            // template arguments out first (their commas aren't base separators)
            string t = text;
            for (int guard = 0; guard < 10 && t.Contains('<'); guard++) t = Regex.Replace(t, @"<[^<>]*>", "");
            foreach (var part in t.Split(','))
            {
                string p = Regex.Replace(part, @"\b(public|protected|private|virtual)\b", "").Trim();
                if (p.Length == 0) continue;
                int dc = p.LastIndexOf("::", StringComparison.Ordinal);
                if (dc >= 0) p = p.Substring(dc + 2);
                p = p.Trim();
                if (Regex.IsMatch(p, @"^\w+$")) list.Add(p);
            }
            return list;
        }

        /// <summary>From just after the ) of the parameters: the { of the function body, or -1 (a call / declaration).</summary>
        internal static int BodyAfterParams(string t, int i)
        {
            int n = t.Length;
            while (true)
            {
                while (i < n && char.IsWhiteSpace(t[i])) i++;
                var w = Regex.Match(t.Substring(i, Math.Min(20, n - i)), @"^(const|override|noexcept|final|volatile|mutable)\b");
                if (!w.Success) break;
                i += w.Length;
            }
            if (i >= n) return -1;
            if (t[i] == '{') return i;
            if (t[i] != ':' || (i + 1 < n && t[i + 1] == ':')) return -1;
            // constructor init list: name(...) or name{...}, separated by commas, then the body {
            i++;
            while (i < n)
            {
                while (i < n && char.IsWhiteSpace(t[i])) i++;
                var id = Regex.Match(t.Substring(i, Math.Min(200, n - i)), @"^[\w:<>,\s]*?\w\s*(?=[({])");
                if (!id.Success) return -1;
                i += id.Length;
                int close = t[i] == '(' ? MatchClose(t, i, '(', ')') : MatchClose(t, i, '{', '}');
                if (close < 0) return -1;
                i = close + 1;
                while (i < n && char.IsWhiteSpace(t[i])) i++;
                if (i < n && t[i] == ',') { i++; continue; }
                return i < n && t[i] == '{' ? i : -1;
            }
            return -1;
        }

        /// <summary>The m_ name at "at" is reached through another object or class (x.m_a, p->m_a, X::m_a).</summary>
        private static bool AfterAccess(string t, int at)
        {
            int j = at - 1;
            while (j >= 0 && (t[j] == ' ' || t[j] == '\t')) j--;
            if (j < 0) return false;
            if (t[j] == '.') return true;
            if (j >= 1 && t[j] == '>' && t[j - 1] == '-') return true;
            if (j >= 1 && t[j] == ':' && t[j - 1] == ':')
            {
                // this->X::m_a or Other::m_a: only skip when a name stands before the ::
                int k = j - 2;
                while (k >= 0 && t[k] == ' ') k--;
                return k >= 0 && (char.IsLetterOrDigit(t[k]) || t[k] == '_' || t[k] == '>');
            }
            return false;
        }

        internal static int MatchClose(string t, int open, char a, char b)
        {
            int depth = 0;
            for (int i = open; i < t.Length; i++)
            {
                if (t[i] == a) depth++;
                else if (t[i] == b && --depth == 0) return i;
            }
            return -1;
        }

        private static int LineOf(string t, int pos)
        {
            int line = 0;
            for (int i = 0; i < pos && i < t.Length; i++) if (t[i] == '\n') line++;
            return line;
        }

        /// <summary>Comments, strings and char literals blanked out (same length, newlines kept).</summary>
        public static string Mask(string t)
        {
            var sb = new StringBuilder(t);
            int i = 0, n = t.Length;
            while (i < n)
            {
                char c = t[i], next = i + 1 < n ? t[i + 1] : '\0';
                if (c == '/' && next == '/')
                {
                    while (i < n && t[i] != '\n') { sb[i] = ' '; i++; }
                }
                else if (c == '/' && next == '*')
                {
                    sb[i] = ' '; sb[i + 1] = ' '; i += 2;
                    while (i < n && !(t[i] == '*' && i + 1 < n && t[i + 1] == '/')) { if (t[i] != '\n') sb[i] = ' '; i++; }
                    if (i < n) { sb[i] = ' '; if (i + 1 < n) sb[i + 1] = ' '; i += 2; }
                }
                else if (c == '"' || c == '\'')
                {
                    char q = c;
                    i++;
                    while (i < n && t[i] != q && t[i] != '\n')
                    {
                        if (t[i] == '\\' && i + 1 < n) { sb[i] = ' '; i++; if (t[i] != '\n') sb[i] = ' '; i++; continue; }
                        sb[i] = ' '; i++;
                    }
                    i++;
                }
                else i++;
            }
            return sb.ToString();
        }
    }
}
