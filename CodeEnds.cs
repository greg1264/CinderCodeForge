// CinderCode Forge - Copyright (C) 2026 Gform
// SPDX-License-Identifier: GPL-3.0-or-later. Additional terms (keep the credit, mark changes): see NOTICE.md
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace CppSnippetPad
{
    /// <summary>
    /// Where the code of a file ends in an AI answer that forgot its ``` lines (2.54). Seen 2026-12-25: a review sent Elevator.cpp with no ``` around it and
    /// "**Could not check:** ..." right after it; all of it was saved as Elevator.cpp -> 12 compiler errors.
    ///  - AddFences: puts the missing ``` lines in (no ``` at all, an opening one that is never closed, one stuck to the last code line);
    ///  - Length: how much of a piece of text is really code.
    /// Careful: only text at the outer level (no open { or comment) that can't be code counts as talk, and only when no code comes after it.
    /// </summary>
    internal static class CodeEnds
    {
        private static readonly Regex NameRx = new(
            @"^[ \t]*(//|#|--|/\*)[ \t]*(?:file[ \t]*(?:name)?[ \t]*:[ \t]*)?([A-Za-z0-9_][\w\-./\\]*\.(?:h|hpp|cpp|c|inl|cxx|cc|cs|lua|js|mjs|css|cmake)|CMakeLists\.txt)[ \t]*(?:\*/)?[ \t]*$", RegexOptions.IgnoreCase);
        private static readonly Regex FenceRx = new(@"^[ \t]*```[ \t]*([^\s`]*)(.*)$");
        private static readonly HashSet<string> Keywords = new("const int float double bool void char long short unsigned auto static virtual override final noexcept class struct template typename public private protected operator".Split(' '));
        private static readonly HashSet<string> Tags = new(StringComparer.OrdinalIgnoreCase)
        {
            "", "cpp", "c++", "c", "h", "hpp", "cs", "c#", "csharp", "lua", "js", "javascript", "ts", "typescript", "html", "css", "xml", "json", "cmake", "txt", "text", "ini", "bash", "sh", "bat",
            "powershell", "python", "py", "glsl", "hlsl", "cfx", "diff", "mermaid", "yaml", "sql", "java", "kotlin", "md", "markdown", "plaintext",
        };

        /// <summary>The answer with a ``` line before and after every file that has none.</summary>
        public static string AddFences(string answer)
        {
            if (string.IsNullOrEmpty(answer) || answer.Contains("<<<<<<< ")) return answer ?? "";      // SEARCH / REPLACE edits have their own shape
            var lines = answer.Replace("\r\n", "\n").Split('\n').ToList();
            var res = new List<string>(lines.Count + 8);
            bool changed = false;
            for (int i = 0; i < lines.Count;)
            {
                var open = FenceRx.Match(lines[i]);
                if (open.Success && Tags.Contains(open.Groups[1].Value))
                {
                    int close = i + 1;
                    while (close < lines.Count && !FenceRx.IsMatch(lines[close]) && !StuckFence(lines[close])) close++;
                    if (close < lines.Count && Closes(lines[close])) { res.AddRange(lines.Skip(i).Take(close - i + 1)); i = close + 1; continue; }
                    string name = Enumerable.Range(i + 1, Math.Max(0, close - i - 1)).Select(k => lines[k]).FirstOrDefault(l => l.Trim().Length > 0);
                    if (close < lines.Count && !(FenceRx.Match(lines[close]) is { Success: true } next && Tags.Contains(next.Groups[1].Value)))
                    {
                        // "...)```" or "```Only Elevator.cpp changed": the end, with something stuck to it
                        res.AddRange(lines.Skip(i).Take(close - i));
                        string l = lines[close];
                        int at = l.IndexOf("```", StringComparison.Ordinal);
                        if (l.Substring(0, at).Trim().Length > 0) res.Add(l.Substring(0, at));
                        res.Add("```");
                        if (l.Substring(at + 3).Trim().Length > 0) { res.Add(""); res.Add(l.Substring(at + 3).Trim()); }
                        i = close + 1;
                        changed = true;
                        continue;
                    }
                    if (name == null || !NameRx.IsMatch(name)) { res.AddRange(lines.Skip(i).Take(close - i)); i = close; continue; }   // not a file: left as it is
                    int stop = Math.Min(close, NextFile(lines, i + 2, close, name));
                    int end = i + 1 + End(lines.GetRange(i + 1, stop - i - 1), name);
                    res.AddRange(lines.Skip(i).Take(end - i));
                    res.Add("```");
                    if (end < lines.Count && lines[end].Trim().Length > 0) res.Add("");
                    i = end;
                    changed = true;
                    continue;
                }
                if (NameRx.IsMatch(lines[i]) && StartsFile(lines, i))
                {
                    int limit = i + 1;
                    while (limit < lines.Count && !FenceRx.IsMatch(lines[limit])) limit++;
                    int stop = NextFile(lines, i + 1, limit, lines[i]);
                    int end = i + End(lines.GetRange(i, stop - i), lines[i]);
                    if (end - i >= 3)
                    {
                        res.Add("```" + CodeLang.Fence(FileOf(lines[i])));
                        res.AddRange(lines.Skip(i).Take(end - i));
                        res.Add("```");
                        // (a lonely closing ``` right after it belongs to this file)
                        int after = end;
                        while (after < lines.Count && lines[after].Trim().Length == 0) after++;
                        if (after < lines.Count && lines[after].Trim() == "```" && !lines.Skip(after + 1).Any(l => l.Trim() == "```")) end = after + 1;
                        else if (end < lines.Count && lines[end].Trim().Length > 0) res.Add("");
                        i = end;
                        changed = true;
                        continue;
                    }
                }
                res.Add(lines[i++]);
            }
            return changed ? string.Join("\n", res) : answer;
        }

        /// <summary>The length of the code at the start of this text; what follows it is talk. The whole text when all of it can be code.</summary>
        public static int Length(string text)
        {
            if (string.IsNullOrEmpty(text)) return 0;
            var lines = text.Split('\n').ToList();
            string name = lines.FirstOrDefault(l => l.Trim().Length > 0);
            if (name == null || !NameRx.IsMatch(name.TrimEnd('\r'))) return text.Length;
            int end = End(lines.Select(l => l.TrimEnd('\r')).ToList(), name.TrimEnd('\r'));
            if (end >= lines.Count || lines.Skip(end).All(l => l.Trim().Length == 0)) return text.Length;
            return Math.Min(text.Length, lines.Take(end).Sum(l => l.Length + 1));
        }

        private static string FileOf(string nameLine) => NameRx.Match(nameLine).Groups[2].Value;

        private static bool Closes(string line) => line.Trim() == "```";

        /// <summary>"CRY_STATIC_AUTO_REGISTER_FUNCTION(&amp;X)```": code with the closing marks stuck to it.</summary>
        private static bool StuckFence(string line) => Regex.IsMatch(line, @"^[^`]*[^`\s""'][ \t]*```[ \t]*$");

        /// <summary>The name line of the next file between from and to, or to. The same name counts when that file starts all over again.</summary>
        private static int NextFile(List<string> lines, int from, int to, string mine)
        {
            string After(int k) => lines.Skip(k + 1).FirstOrDefault(l => l.Trim().Length > 0)?.Trim();
            string first = After(lines.FindIndex(Math.Max(0, from - 2), l => l == mine));
            for (int k = from; k < to; k++)
                if (NameRx.IsMatch(lines[k]) && StartsFile(lines, k) && (!FileOf(lines[k]).Equals(FileOf(mine), StringComparison.OrdinalIgnoreCase) || k > from + 5 && After(k) == first)) return k;
            return to;
        }

        /// <summary>After this name line comes the start of a file, not a sentence about it.</summary>
        private static bool StartsFile(List<string> lines, int at)
        {
            string next = lines.Skip(at + 1).FirstOrDefault(l => l.Trim().Length > 0)?.Trim();
            if (next == null) return false;
            string file = FileOf(lines[at]).ToLowerInvariant();
            if (file.EndsWith(".txt") || file.EndsWith(".cmake")) return Regex.IsMatch(next, @"^#|^\w+\s*\(");
            if (lines[at].TrimStart().StartsWith("#")) return false;                                   // "# Elevator.h" is a heading
            if (file.EndsWith(".lua")) return Regex.IsMatch(next, @"^--|^local\b|^function\b|^[\w.]+\s*=|^return\b|^require\b|^if\b|^for\b");
            if (file.EndsWith(".css")) return Regex.IsMatch(next, @"^/\*|[{,;]$");
            return Regex.IsMatch(next, @"^(#\s*(include|pragma|if|ifndef|ifdef|define)\b|//|/\*|using\b|namespace\b|class\b|struct\b|enum\b|template\b|static\b|import\b|export\b|const\b|let\b|var\b|function\b|\[)|[;{]$");
        }

        /// <summary>How many of these lines are code. Blank lines before the talk don't count.</summary>
        private static int End(List<string> lines, string nameLine)
        {
            string file = FileOf(nameLine).ToLowerInvariant();
            bool hash = file.EndsWith(".txt") || file.EndsWith(".cmake"), lua = file.EndsWith(".lua");
            int depth = 0;
            bool comment = false;
            for (int k = 0; k < lines.Count; k++)
            {
                string l = lines[k];
                if (k > 0 && !comment && depth <= 0 && Talk(l, hash, lua) && !lines.Skip(k).Any(Code))
                {
                    int end = k;
                    while (end > 0 && lines[end - 1].Trim().Length == 0) end--;
                    return end;
                }
                if (!hash && !lua) Count(l, ref depth, ref comment);
            }
            int last = lines.Count;
            while (last > 0 && lines[last - 1].Trim().Length == 0) last--;
            return last;
        }

        /// <summary>A line that is written for a person: "**Could not check:** ...", "- GoToFloor called again ...", "Only Elevator.cpp changed (...):".</summary>
        private static bool Talk(string line, bool hash, bool lua)
        {
            string l = line.TrimEnd();
            if (l.Length == 0 || char.IsWhiteSpace(l[0])) return false;
            if (l.StartsWith("**")) return true;
            if (Regex.IsMatch(l, @"^[-*•][ \t]+[`*""'(\w]") && !l.EndsWith(";") && !l.EndsWith(",")) return true;
            if (Regex.IsMatch(l, @"^\d+[.)][ \t]+\S")) return true;
            if (!hash && Regex.IsMatch(l, @"^#{1,6}[ \t]+[A-Z*`]")) return true;
            if (Regex.IsMatch(l, @"^(>[ \t]|\|.*\|$|-{3,}$|={3,}$|<\w+>$)") && !lua) return true;
            if (l.StartsWith("`")) return true;
            if (l.StartsWith("//") || l.StartsWith("/*") || l.StartsWith("--") || l.StartsWith("#")) return false;
            if (Regex.IsMatch(l, @"^[A-Z][A-Za-z ]{2,40}:$") && !l.Contains("::")) return true;                             // "Notes:", "Per error group:"
            // a sentence: a capital, five words or more with three ordinary ones, an end that no code line has
            return Regex.IsMatch(l, @"^[A-Z][\w'’]*,?(?:\s+\S+){4,}$") && Regex.IsMatch(l, @"[.:!?…)*`]$") && !Regex.IsMatch(l, @"^\S+\s+\S*(::|\()") &&
                   Regex.Matches(l, @"(?<=\s)[a-z]{2,}(?=[\s.,:;!?)])").Select(m => m.Value).Count(w => !Keywords.Contains(w)) >= 3;
        }

        /// <summary>A line that is surely code: then what looked like talk before it was code too.</summary>
        private static bool Code(string line) =>
            Regex.IsMatch(line, @"^\s*(\{|\}[;,)]*|\};?.*)$|^\s*#\s*(include|pragma|endif|define|if|ifdef|ifndef)\b|^(namespace|class|struct|template|using|static|void|bool|int|float|const|extern|function|local|export|import|return|end)\b.*[;{(),]$|^CRY_[A-Z_]+\(|^\w[\w:<>*& ]*\([^)]*\)\s*(const)?\s*$");

        private static void Count(string line, ref int depth, ref bool comment)
        {
            char quote = '\0';
            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i], n = i + 1 < line.Length ? line[i + 1] : '\0';
                if (comment) { if (c == '*' && n == '/') { comment = false; i++; } continue; }
                if (quote != '\0') { if (c == '\\') i++; else if (c == quote) quote = '\0'; continue; }
                if (c == '/' && n == '/') return;
                if (c == '/' && n == '*') { comment = true; i++; }
                else if (c == '"' || c == '\'' && !(i > 0 && char.IsLetterOrDigit(line[i - 1]))) quote = c;      // (not 1'000)
                else if (c == '{') depth++;
                else if (c == '}') depth--;
            }
        }
    }
}
