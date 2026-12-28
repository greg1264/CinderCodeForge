// CinderCode Forge - Copyright (C) 2026 Gform
// SPDX-License-Identifier: GPL-3.0-or-later. Additional terms (keep the credit, mark changes): see NOTICE.md

using System.Text;
using System.Text.RegularExpressions;

namespace CppSnippetPad
{
    public enum ProblemKind { Error, Warning, Tip }

    /// <summary>One thing the checker found.</summary>
    public class Problem
    {
        public ProblemKind Kind;
        public int Start;       // character index in the editor text
        public int Length;
        public int Line;        // 0-based
        public string Message;
        public bool Soft;       // hidden on the line you're typing on (it's probably just unfinished)
    }

    /// <summary>
    /// Simple beginner-mistake checker. It is NOT a compiler — it looks for the
    /// common slips (brackets, missing ;, float without f, = vs ==, missing #include).
    /// </summary>
    public static class CodeChecker
    {
        public static List<Problem> Check(string text, int typingLine = -1)
        {
            var problems = new List<Problem>();
            if (string.IsNullOrEmpty(text)) return problems;

            var starts = LineStarts(text);
            string code = Mask(text, problems);                 // comments + string contents blanked out
            var listBlocks = CheckBrackets(code, starts, problems);
            CheckSemicolons(code, starts, listBlocks, problems);
            CheckPatterns(code, problems);
            CheckIncludes(code, text, problems);
            CheckGuids(text, problems);

            foreach (var p in problems) p.Line = LineOf(starts, p.Start);
            problems.RemoveAll(p => p.Soft && p.Line == typingLine);
            problems.Sort((a, b) => a.Start.CompareTo(b.Start));
            return problems;
        }

        // =========================================================
        //  Blank out comments and the inside of strings so the other
        //  checks don't trip over text like "if (x = 1)" in a comment.
        //  The result is the same length, newlines kept.
        // =========================================================
        private static string Mask(string t, List<Problem> problems)
        {
            var sb = new StringBuilder(t);
            int i = 0, n = t.Length;
            while (i < n)
            {
                char c = t[i];
                char next = i + 1 < n ? t[i + 1] : '\0';

                if (c == '/' && next == '/')
                {
                    while (i < n && t[i] != '\n') { sb[i] = ' '; i++; }
                    continue;
                }

                if (c == '/' && next == '*')
                {
                    int start = i;
                    sb[i] = ' '; sb[i + 1] = ' '; i += 2;
                    bool closed = false;
                    while (i < n)
                    {
                        if (t[i] == '*' && i + 1 < n && t[i + 1] == '/') { sb[i] = ' '; sb[i + 1] = ' '; i += 2; closed = true; break; }
                        if (t[i] != '\n') sb[i] = ' ';
                        i++;
                    }
                    if (!closed) problems.Add(Make(ProblemKind.Error, start, 2, "This /* comment is never closed — add */ where it should end"));
                    continue;
                }

                if (c == '"' || c == '\'')
                {
                    // 1'000'000 digit separators are not char literals
                    if (c == '\'' && i > 0 && char.IsLetterOrDigit(t[i - 1]) && char.IsDigit(next)) { i++; continue; }

                    int start = i;
                    i++;
                    bool closed = false;
                    while (i < n && t[i] != '\n')
                    {
                        if (t[i] == '\\' && i + 1 < n && t[i + 1] != '\n') { sb[i] = ' '; sb[i + 1] = ' '; i += 2; continue; }
                        if (t[i] == c) { closed = true; i++; break; }
                        if (t[i] != '\r') sb[i] = ' ';
                        i++;
                    }
                    if (!closed)
                    {
                        var p = Make(ProblemKind.Error, start, 1, c == '"'
                            ? "This \" text is never closed — add a \" before the end of the line"
                            : "This ' character is never closed — add a '");
                        p.Soft = true;
                        problems.Add(p);
                    }
                    continue;
                }

                i++;
            }
            return sb.ToString();
        }

        // =========================================================
        //  ( ) [ ] { } matching, plus "struct/class/enum needs }; "
        //  Returns the ranges of { } blocks that are LISTS (enum values,
        //  = { 1, 2, 3 }) so the ; check can skip them.
        // =========================================================
        private static readonly Regex TypeRx = new(@"\b(struct|class|enum|union)\b");

        private static List<(int open, int close)> CheckBrackets(string code, int[] starts, List<Problem> problems)
        {
            var lists = new List<(int, int)>();
            var stack = new Stack<(char ch, int pos, bool isType, bool isList, string typeWord)>();
            int lastBoundary = -1;   // last ; { or }

            for (int i = 0; i < code.Length; i++)
            {
                char c = code[i];
                switch (c)
                {
                    case '(':
                    case '[':
                        stack.Push((c, i, false, false, null));
                        break;

                    case '{':
                    {
                        string header = Header(code, lastBoundary + 1, i);
                        string hTrim = header.TrimEnd();
                        var tm = TypeRx.Match(header);
                        bool isType = tm.Success && !header.Contains('(') && !header.Contains('=');
                        bool insideList = stack.Count > 0 && (stack.Peek().isList || stack.Peek().ch != '{');
                        bool isList = (tm.Success && tm.Value == "enum")
                                      || hTrim.EndsWith("=") || hTrim.EndsWith("return")
                                      || insideList;
                        stack.Push(('{', i, isType, isList, tm.Success ? tm.Value : null));
                        lastBoundary = i;
                        break;
                    }

                    case ')':
                    case ']':
                    case '}':
                    {
                        char want = c == ')' ? '(' : c == ']' ? '[' : '{';
                        if (stack.Count == 0)
                        {
                            problems.Add(Make(ProblemKind.Error, i, 1, $"Extra '{c}' — there's no '{want}' before it to close"));
                            break;
                        }

                        if (stack.Peek().ch != want)
                        {
                            if (stack.Any(s => s.ch == want))
                            {
                                // something inside was left open — report those, then close properly
                                while (stack.Peek().ch != want)
                                {
                                    var u = stack.Pop();
                                    problems.Add(Make(ProblemKind.Error, u.pos, 1, $"'{u.ch}' is never closed — missing '{Closer(u.ch)}'"));
                                }
                            }
                            else
                            {
                                var top0 = stack.Peek();
                                problems.Add(Make(ProblemKind.Error, i, 1,
                                    $"'{c}' doesn't match the '{top0.ch}' opened on line {LineOf(starts, top0.pos) + 1}"));
                                break;
                            }
                        }

                        var top = stack.Pop();
                        if (c == '}')
                        {
                            if (top.isList) lists.Add((top.pos, i));
                            if (top.isType && !HasSemicolonAfter(code, i))
                                problems.Add(Make(ProblemKind.Error, i, 1, $"A {top.typeWord} must end with }}; — add a ; after this }}"));
                            lastBoundary = i;
                        }
                        break;
                    }

                    case ';':
                        lastBoundary = i;
                        break;
                }
            }

            foreach (var u in stack)
                problems.Add(Make(ProblemKind.Error, u.pos, 1, $"'{u.ch}' is never closed — missing '{Closer(u.ch)}'"));

            return lists;
        }

        private static char Closer(char open) => open == '(' ? ')' : open == '[' ? ']' : '}';

        /// <summary>Text before a '{' (back to the last ; { or }), minus # lines.</summary>
        private static string Header(string code, int from, int to)
        {
            if (to <= from) return "";
            var lines = code.Substring(from, to - from).Split('\n')
                            .Where(l => !l.TrimStart().StartsWith("#"));
            return string.Join("\n", lines);
        }

        /// <summary>After a struct/class/enum's closing }, is there a ; (allowing "} name;" and "} name[] = { ... };")?</summary>
        private static bool HasSemicolonAfter(string code, int closeBrace)
        {
            int j = closeBrace + 1;
            int eol = code.IndexOf('\n', j);
            if (eol < 0) eol = code.Length;
            string rest = code.Substring(j, eol - j).Trim();
            if (rest.Length > 0)
            {
                if (rest.Contains(';')) return true;
                // "} kMaps[] = {" (the { may also start the next line): a variable of the struct with a { ... } list:
                // the ; comes after that list's }
                if (!System.Text.RegularExpressions.Regex.IsMatch(rest, @"^\w+\s*(?:\[[^\]]*\]\s*)*(?:=\s*)?\{?$")) return false;
                int list = code.IndexOf('{', j);
                if (list < 0) return false;
                if (code.Substring(j, list - j).Trim().TrimEnd('{').Trim() != rest.TrimEnd('{').Trim()) return false;   // only spaces between
                int depth = 0, k = list;
                for (; k < code.Length; k++)
                {
                    if (code[k] == '{') depth++;
                    else if (code[k] == '}' && --depth == 0) break;
                }
                if (k >= code.Length) return false;
                k++;
                while (k < code.Length && char.IsWhiteSpace(code[k])) k++;
                return k < code.Length && code[k] == ';';
            }

            // nothing else on that line: the next real character must be ;
            while (j < code.Length && char.IsWhiteSpace(code[j])) j++;
            return j < code.Length && code[j] == ';';
        }

        // =========================================================
        //  "Looks like a missing ;" — line based, deliberately cautious.
        // =========================================================
        private static readonly Regex NoSemicolonNeededRx = new(
            @"^(if|for|while|switch|else|do|case|default|template|public|private|protected|namespace|struct|class|enum|union|try|catch|extern)\b");

        private static readonly string[] ContinuesWith =
            { "{", ":", "?", ".", "->", "<<", ">>", "&&", "||", ")", ",", "=", "+", "*", "/", "|", "&", "%" };

        private static void CheckSemicolons(string code, int[] starts, List<(int open, int close)> lists, List<Problem> problems)
        {
            string[] lines = code.Split('\n');
            for (int li = 0; li < lines.Length; li++)
            {
                string raw = lines[li].TrimEnd('\r', ' ', '\t');
                string t = raw.Trim();
                if (t.Length == 0 || t.StartsWith("#")) continue;

                char last = t[^1];
                if (";{},:([\\".IndexOf(last) >= 0) continue;                 // fine / not finished
                if ("+-*/%=<>&|!^?.~".IndexOf(last) >= 0) continue;           // statement carries on
                if (NoSemicolonNeededRx.IsMatch(t)) continue;
                if (t.Count(ch => ch == '(') > t.Count(ch => ch == ')')) continue;   // call carries on

                int lineStart = starts[li];
                if (lists.Any(b => lineStart > b.open && lineStart < b.close)) continue;  // enum / { 1, 2 } list

                string next = NextNonBlank(lines, li);
                if (next != null && !next.StartsWith("++") && !next.StartsWith("--")
                    && ContinuesWith.Any(s => next.StartsWith(s, StringComparison.Ordinal))) continue;
                if (next != null && next.StartsWith("-") && !next.StartsWith("--")) continue;

                var p = Make(ProblemKind.Warning, lineStart + raw.Length - 1, 1, "Missing ; at the end of this line?");
                p.Soft = true;
                problems.Add(p);
            }
        }

        private static string NextNonBlank(string[] lines, int from)
        {
            for (int k = from + 1; k < lines.Length; k++)
            {
                string t = lines[k].Trim();
                if (t.Length > 0) return t;
            }
            return null;
        }

        // =========================================================
        //  Pattern checks
        // =========================================================
        private static readonly Regex FloatNoFRx = new(@"\bfloat\s+[A-Za-z_]\w*\s*=\s*(-?\d+\.\d+)(?![\dfF.])");
        private static readonly Regex CondRx = new(@"\b(if|while)\s*\(");
        private static readonly Regex HeaderSemicolonRx = new(@"^[ \t]*(if|for|while)\s*\(", RegexOptions.Multiline);
        private static readonly Regex NullRx = new(@"\bNULL\b");
        private static readonly Regex CompareStatementRx = new(@"^[ \t]*[A-Za-z_][\w.\[\]]*\s*==\s*[^;\n]*;", RegexOptions.Multiline);
        private static readonly Regex UsingStdRx = new(@"using\s+namespace\s+std\b");
        private static readonly Regex NeedsStdRx = new(@"(?<![\w:.>])\b(cout|cin|endl|vector|unordered_map|unique_ptr|shared_ptr|make_unique|make_shared)\b");

        private static void CheckPatterns(string code, List<Problem> problems)
        {
            // float x = 1.5;   -> needs 1.5f
            foreach (Match m in FloatNoFRx.Matches(code))
            {
                var g = m.Groups[1];
                problems.Add(Make(ProblemKind.Warning, g.Index, g.Length, $"float numbers need an f on the end: {g.Value}f"));
            }

            // if (x = 5)
            foreach (Match m in CondRx.Matches(code))
            {
                int open = m.Index + m.Length - 1;
                int close = MatchParen(code, open);
                if (close < 0) continue;
                for (int j = open + 1; j < close; j++)
                {
                    if (code[j] != '=') continue;
                    char prev = code[j - 1], nxt = code[j + 1];
                    if ("=!<>+-*/%&|^".IndexOf(prev) >= 0 || nxt == '=') { if (nxt == '=') j++; continue; }
                    problems.Add(Make(ProblemKind.Warning, j, 1,
                        $"A single = inside {m.Groups[1].Value}( ) CHANGES the value. To compare, use =="));
                    break;
                }
            }

            // if (x);   for (...);   while (x);
            foreach (Match m in HeaderSemicolonRx.Matches(code))
            {
                int open = m.Index + m.Length - 1;
                int close = MatchParen(code, open);
                if (close < 0) continue;
                int k = close + 1;
                while (k < code.Length && (code[k] == ' ' || code[k] == '\t')) k++;
                if (k < code.Length && code[k] == ';')
                    problems.Add(Make(ProblemKind.Warning, k, 1,
                        $"This ; ends the {m.Groups[1].Value} right here, so the {{ }} block under it isn't part of it. Remove the ;"));
            }

            // x == 5;   (meant x = 5;)
            foreach (Match m in CompareStatementRx.Matches(code))
            {
                int eq = code.IndexOf("==", m.Index, StringComparison.Ordinal);
                problems.Add(Make(ProblemKind.Warning, eq, 2, "== only compares, it doesn't set anything. To set a value use ="));
            }

            foreach (Match m in NullRx.Matches(code))
                problems.Add(Make(ProblemKind.Tip, m.Index, m.Length, "Modern C++ uses nullptr instead of NULL"));

            // cout without std::
            if (!UsingStdRx.IsMatch(code))
            {
                foreach (Match m in NeedsStdRx.Matches(code))
                {
                    if (LineTextAt(code, m.Index).TrimStart().StartsWith("#")) continue;
                    problems.Add(Make(ProblemKind.Warning, m.Index, m.Length,
                        $"{m.Value} lives in the std namespace — write std::{m.Value}"));
                }
            }
        }

        private static int MatchParen(string code, int open)
        {
            int depth = 0;
            for (int j = open; j < code.Length; j++)
            {
                if (code[j] == '(') depth++;
                else if (code[j] == ')') { depth--; if (depth == 0) return j; }
                else if (code[j] == '{' || code[j] == '}') return -1;   // gave up, brackets are broken
            }
            return -1;
        }

        private static string LineTextAt(string code, int pos)
        {
            int s = code.LastIndexOf('\n', Math.Max(0, pos - 1)) + 1;
            int e = code.IndexOf('\n', pos);
            if (e < 0) e = code.Length;
            return code.Substring(s, e - s);
        }

        // =========================================================
        //  std::vector used but #include <vector> missing
        // =========================================================
        private static readonly Dictionary<string, string> HeaderFor = new()
        {
            ["vector"] = "vector", ["string"] = "string", ["map"] = "map", ["unordered_map"] = "unordered_map",
            ["array"] = "array", ["unique_ptr"] = "memory", ["shared_ptr"] = "memory", ["weak_ptr"] = "memory",
            ["make_unique"] = "memory", ["make_shared"] = "memory", ["cout"] = "iostream", ["cin"] = "iostream",
            ["endl"] = "iostream", ["function"] = "functional", ["optional"] = "optional",
        };

        private static void CheckIncludes(string code, string text, List<Problem> problems)
        {
            bool hasPch = Regex.IsMatch(text, @"#\s*include\s*""StdAfx\.h""", RegexOptions.IgnoreCase);
            var done = new HashSet<string>();

            foreach (Match m in Regex.Matches(code, @"\bstd::(\w+)"))
            {
                string name = m.Groups[1].Value;
                if (!HeaderFor.TryGetValue(name, out var hdr) || !done.Add(hdr)) continue;
                if (Regex.IsMatch(code, @"#\s*include\s*<" + Regex.Escape(hdr) + ">")) continue;

                problems.Add(Make(hasPch ? ProblemKind.Tip : ProblemKind.Warning, m.Index, m.Length,
                    $"std::{name} needs #include <{hdr}> at the top of the file" +
                    (hasPch ? " (unless StdAfx.h already includes it)" : "")));
            }
        }

        // =========================================================
        //  GUIDs: used twice, copied from the template, or a leftover {NEW-GUID}
        // =========================================================
        private static readonly Regex GuidRx = new(@"\{([0-9A-Fa-f]{8}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{12})\}");

        private static void CheckGuids(string text, List<Problem> problems)
        {
            var seen = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            foreach (Match m in GuidRx.Matches(text))
            {
                string g = m.Groups[1].Value;
                if (CryRules.TemplateGuids.Contains(g, StringComparer.OrdinalIgnoreCase))
                    problems.Add(Make(ProblemKind.Error, m.Index, m.Length,
                        "This GUID was copied from the example template — every component/function needs its own new GUID (VS: Tools > Create GUID)"));
                else if (seen.ContainsKey(g))
                    problems.Add(Make(ProblemKind.Error, m.Index, m.Length,
                        $"This GUID is already used on line {LineOfText(text, seen[g]) + 1} — every GUID must be unique"));
                else
                    seen[g] = m.Index;
            }
            foreach (Match m in Regex.Matches(text, @"\{\s*NEW-GUID\s*\}", RegexOptions.IgnoreCase))
                problems.Add(Make(ProblemKind.Warning, m.Index, m.Length,
                    "{NEW-GUID} placeholder left in the code — insert AI code with Apply/Insert to fill it, or make one with Tools > Create GUID"));
        }

        private static int LineOfText(string text, int pos)
        {
            int n = 0;
            for (int i = 0; i < pos && i < text.Length; i++) if (text[i] == '\n') n++;
            return n;
        }

        // =========================================================
        //  helpers
        // =========================================================
        private static Problem Make(ProblemKind kind, int start, int length, string msg) =>
            new() { Kind = kind, Start = start, Length = Math.Max(1, length), Message = msg };

        private static int[] LineStarts(string t)
        {
            var l = new List<int> { 0 };
            for (int i = 0; i < t.Length; i++)
                if (t[i] == '\n') l.Add(i + 1);
            return l.ToArray();
        }

        private static int LineOf(int[] starts, int pos)
        {
            int idx = Array.BinarySearch(starts, pos);
            return idx >= 0 ? idx : ~idx - 1;
        }
    }
}
