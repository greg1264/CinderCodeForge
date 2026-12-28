// CinderCode Forge - Copyright (C) 2026 Gform
// SPDX-License-Identifier: GPL-3.0-or-later. Additional terms (keep the credit, mark changes): see NOTICE.md

using System.Text.RegularExpressions;

namespace CppSnippetPad
{
    /// <summary>
    /// The EDIT FILE skill: instead of resending a whole EXISTING file, the model sends only the changed parts:
    ///
    ///   EDIT FILE: GravityLiftComponent.h
    ///   ```cpp
    ///   &lt;&lt;&lt;&lt;&lt;&lt;&lt; SEARCH
    ///       float m_radius = 5.0f;
    ///   =======
    ///       float m_radius = 5.0f;
    ///       bool  m_bEnabled = true;
    ///   &gt;&gt;&gt;&gt;&gt;&gt;&gt; REPLACE
    ///   ```
    ///
    /// The app finds the file (only files that were sent with the question), applies every edit in memory,
    /// and only writes when ALL edits of ALL files matched (no half-done changes).
    /// SEARCH is matched exactly first, then line by line ignoring indentation and trailing spaces.
    /// An empty SEARCH adds the REPLACE lines at the end of the file.
    /// </summary>
    public static class Edits
    {
        public sealed class Edit
        {
            public string File;      // file name as the model wrote it (just the name is used)
            public string Search;    // \n line ends, no last \n
            public string Replace;
            public int Number;       // 1, 2, 3... per file (for messages)
            public bool ToEnd;       // <<<<<<< FROM ... >>>>>>> TO END: from the line in Search to the END of the file becomes Replace
        }

        public sealed class FileResult
        {
            public string Name;
            public string Before, After;   // \n line ends
            public List<string> Failed = new();   // why an edit didn't match
            public int Applied;
        }

        private static readonly Regex SearchRx = new(@"^[ \t]*<{5,9}[ \t]*(SEARCH|FIND|FROM)\b.*$", RegexOptions.IgnoreCase);
        private static readonly Regex MiddleRx = new(@"^[ \t]*={5,9}[ \t]*$");
        private static readonly Regex ReplaceRx = new(@"^[ \t]*>{5,9}[ \t]*(?:(?:REPLACE|TO[ \t]+END)\b.*)?$", RegexOptions.IgnoreCase);
        private static readonly Regex FenceRx = new(@"^[ \t]*```");
        // a line that names a file: "EDIT FILE: X.h", "**X.h**", "// X.h", "`X.h`", "File: X.h", "### X.h"
        private static readonly Regex NameLineRx = new(
            @"^[ \t>*_`#\-]*(?:(?:EDIT[ \t]+)?FILE(?:[ \t]*NAME)?[ \t*_`]*:[ \t*_`]*|//[ \t]*(?:FILE(?:[ \t]*NAME)?[ \t]*:[ \t]*)?|#[ \t]*)?([A-Za-z0-9_][\w\-./\\]*\.(?:h|hpp|hxx|cpp|cxx|cc|c|inl|txt|cmake|csproj|cs|lua|xml|json|hlsl|cfx|cfi|mtl|py|ini|cfg|md|xaml|js|mjs|html|htm|css))[ \t*_`:]*$",
            RegexOptions.IgnoreCase);
        private static readonly Regex EditFileRx = new(@"^[ \t>*_`\-]*EDIT[ \t]+FILE[ \t*_`]*:", RegexOptions.IgnoreCase);

        /// <summary>True if this text (a code block or an answer) holds SEARCH/REPLACE edits.</summary>
        public static bool HasEdits(string text) =>
            !string.IsNullOrEmpty(text) && Regex.IsMatch(text, @"^[ \t]*<{5,9}[ \t]*(?:SEARCH|FIND|FROM)\b", RegexOptions.Multiline | RegexOptions.IgnoreCase);

        /// <summary>All edits in the answer, in order. Edits with no file name before them get File = null.</summary>
        public static List<Edit> Parse(string answer)
        {
            var list = new List<Edit>();
            var lines = (answer ?? "").Replace("\r\n", "\n").Split('\n');
            string file = null;
            var counts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            int i = 0;
            while (i < lines.Length)
            {
                string line = lines[i];
                var sm = SearchRx.Match(line);
                if (sm.Success)
                {
                    bool toEnd = sm.Groups[1].Value.Equals("FROM", StringComparison.OrdinalIgnoreCase);
                    var search = new List<string>();
                    var replace = new List<string>();
                    int j = i + 1;
                    while (j < lines.Length && !MiddleRx.IsMatch(lines[j]) && !FenceRx.IsMatch(lines[j])) search.Add(lines[j++]);
                    if (j >= lines.Length || !MiddleRx.IsMatch(lines[j])) { i = j; continue; }   // broken edit: no =======
                    j++;
                    while (j < lines.Length && !ReplaceRx.IsMatch(lines[j]) && !FenceRx.IsMatch(lines[j]) && !SearchRx.IsMatch(lines[j])) replace.Add(lines[j++]);
                    // a missing >>>>>>> REPLACE line is forgiven (the block ended)
                    if (j < lines.Length && ReplaceRx.IsMatch(lines[j])) j++;
                    string key = file ?? "";
                    counts[key] = counts.TryGetValue(key, out int c) ? c + 1 : 1;
                    list.Add(new Edit
                    {
                        File = file,
                        Search = string.Join("\n", search),
                        Replace = string.Join("\n", replace),
                        Number = counts[key],
                        ToEnd = toEnd,
                    });
                    i = j;
                    continue;
                }
                var m = NameLineRx.Match(line);
                if (m.Success && (EditFileRx.IsMatch(line) || line.Trim().Length <= 120))
                    file = Path.GetFileName(m.Groups[1].Value.Trim().Replace('\\', '/'));
                i++;
            }
            return list;
        }

        /// <summary>
        /// Applies the edits of one file to its text (\n line ends). Every edit is tried; Failed lists the ones that didn't match.
        /// </summary>
        public static FileResult Apply(string name, string text, IEnumerable<Edit> edits)
        {
            var r = new FileResult { Name = name, Before = text, After = text };
            string cur = text;
            int from = 0;   // edits usually come top to bottom: look after the last one first
            foreach (var e in edits)
            {
                if (e.ToEnd)
                {
                    // FROM <line> TO END: everything from that line (its first non-blank line, spaces ignored) to the end of the file
                    string anchor = e.Search.Split('\n').Select(l => l.Trim()).FirstOrDefault(l => l.Length > 0) ?? "";
                    var ls = cur.Split('\n');
                    int at = anchor.Length == 0 ? -1 : Array.FindIndex(ls, l => l.Trim() == anchor);
                    if (at < 0)
                    {
                        r.Failed.Add("edit " + e.Number + ": couldn't find the line \"" + (anchor.Length > 70 ? anchor.Substring(0, 70) + "..." : anchor) + "\" to replace from");
                        continue;
                    }
                    cur = string.Join("\n", ls.Take(at)) + (at > 0 ? "\n" : "") + e.Replace.TrimEnd('\n', ' ', '\t') + "\n";
                    from = cur.Length;
                    r.Applied++;
                    continue;
                }
                // SEARCH and REPLACE the same: nothing to do (not counted as a change)
                if (e.Search.TrimEnd() == e.Replace.TrimEnd() && e.Search.Trim().Length > 0) continue;
                if (e.Search.Trim().Length == 0)
                {
                    // empty SEARCH: add at the end of the file
                    string add = e.Replace.TrimEnd('\n');
                    if (add.Length == 0) { r.Applied++; continue; }
                    cur = cur.TrimEnd('\n') + "\n" + add + "\n";
                    from = cur.Length;
                    r.Applied++;
                    continue;
                }
                if (TryExact(cur, e, ref from, out string next) || TryLoose(cur, e, ref from, out next))
                {
                    cur = next;
                    r.Applied++;
                }
                else
                {
                    string first = e.Search.Split('\n').Select(l => l.Trim()).FirstOrDefault(l => l.Length > 0) ?? "";
                    r.Failed.Add("edit " + e.Number + ": couldn't find the lines starting \"" + (first.Length > 70 ? first.Substring(0, 70) + "..." : first) + "\"");
                }
            }
            r.After = cur;
            return r;
        }

        // exact text (first after the last edit, else from the top)
        private static bool TryExact(string cur, Edit e, ref int from, out string next)
        {
            next = null;
            string s = e.Search;
            int idx = from <= cur.Length ? cur.IndexOf(s, from, StringComparison.Ordinal) : -1;
            if (idx < 0) idx = cur.IndexOf(s, StringComparison.Ordinal);
            if (idx < 0) return false;
            // lines found in the middle of a line (the model left out the indentation): the loose match re-indents them
            bool lineStart = idx == 0 || cur[idx - 1] == '\n';
            bool inline1 = !s.Contains('\n') && !e.Replace.Contains('\n');
            if (!lineStart && !inline1) return false;
            int end = idx + s.Length;
            // removing whole lines: take the line end too, so no blank line is left behind
            if (e.Replace.Length == 0 && (idx == 0 || cur[idx - 1] == '\n') && end < cur.Length && cur[end] == '\n') end++;
            next = cur.Substring(0, idx) + e.Replace + cur.Substring(end);
            from = idx + e.Replace.Length;
            return true;
        }

        // line by line, ignoring indentation / trailing spaces and blank lines at the ends of SEARCH; the REPLACE lines get the file's indentation
        private static bool TryLoose(string cur, Edit e, ref int from, out string next)
        {
            next = null;
            var want = e.Search.Split('\n').ToList();
            int leadBlank = 0, tailBlank = 0;
            while (want.Count > 0 && want[0].Trim().Length == 0) { want.RemoveAt(0); leadBlank++; }
            while (want.Count > 0 && want[^1].Trim().Length == 0) { want.RemoveAt(want.Count - 1); tailBlank++; }
            if (want.Count == 0) return false;

            var lines = cur.Split('\n');
            // line start offsets
            var starts = new int[lines.Length + 1];
            for (int k = 0, pos = 0; k < lines.Length; k++) { starts[k] = pos; pos += lines[k].Length + 1; }
            starts[lines.Length] = cur.Length + 1;

            int hit = -1;
            int firstLine = 0;
            while (firstLine < lines.Length && starts[firstLine + 1] <= from) firstLine++;
            foreach (int begin in new[] { firstLine, 0 })
            {
                for (int k = begin; k + want.Count <= lines.Length && hit < 0; k++)
                {
                    bool ok = true;
                    for (int w = 0; w < want.Count && ok; w++)
                        ok = lines[k + w].Trim() == want[w].Trim();
                    if (ok) hit = k;
                }
                if (hit >= 0) break;
            }
            if (hit < 0) return false;

            // indentation: the file's first matched line vs the model's first SEARCH line
            string fileIndent = Indent(lines[hit]);
            string modelIndent = Indent(want[0]);
            var rep = e.Replace.Split('\n').ToList();
            // the blank lines cut from the ends of SEARCH are cut from REPLACE too (they weren't part of the match)
            for (int b = 0; b < leadBlank && rep.Count > 0 && rep[0].Trim().Length == 0; b++) rep.RemoveAt(0);
            for (int b = 0; b < tailBlank && rep.Count > 0 && rep[^1].Trim().Length == 0; b++) rep.RemoveAt(rep.Count - 1);
            if (rep.Count == 1 && rep[0].Length == 0) rep.Clear();   // empty REPLACE = remove the lines
            var fixedRep = rep.Select(l => Reindent(l, modelIndent, fileIndent)).ToList();

            var outLines = lines.Take(hit).Concat(fixedRep).Concat(lines.Skip(hit + want.Count)).ToList();
            next = string.Join("\n", outLines);
            int endLine = hit + rep.Count;
            from = 0;
            for (int k = 0; k < endLine && k < outLines.Count; k++) from += outLines[k].Length + 1;
            return true;
        }

        /// <summary>Moves a REPLACE line from the model's indentation to the file's (only when one is a start of the other).</summary>
        private static string Reindent(string l, string modelIndent, string fileIndent)
        {
            if (l.Trim().Length == 0) return "";
            if (modelIndent == fileIndent) return l;
            if (fileIndent.StartsWith(modelIndent, StringComparison.Ordinal))
                return fileIndent.Substring(modelIndent.Length) + l;            // the model indented too little
            if (modelIndent.StartsWith(fileIndent, StringComparison.Ordinal))
            {
                int cut = modelIndent.Length - fileIndent.Length;               // the model indented too much
                int have = Indent(l).Length;
                return l.Substring(Math.Min(cut, have));
            }
            return l;
        }

        private static string Indent(string line)
        {
            int n = 0;
            while (n < line.Length && (line[n] == ' ' || line[n] == '\t')) n++;
            return line.Substring(0, n);
        }

        public const string Guide =
            "EDITING MY EXISTING FILES: don't send them whole. Send only the parts that change, as edits the app applies to my files:\n" +
            "EDIT FILE: Name.h\n" +
            "```cpp\n" +
            "<<<<<<< SEARCH\n" +
            "(2 to 6 lines copied EXACTLY from my file, enough to be found only once)\n" +
            "=======\n" +
            "(the same lines as they should be now)\n" +
            ">>>>>>> REPLACE\n" +
            "```\n" +
            "- One SEARCH/REPLACE per change; several can follow each other in one block. Start a new EDIT FILE: line for another file.\n" +
            "- To ADD lines: SEARCH a nearby line, and in REPLACE write that line again plus the new lines.\n" +
            "- To REMOVE lines: SEARCH them, leave REPLACE empty.\n" +
            "- Keep { } balanced: every { you open in a REPLACE is closed in that same REPLACE.\n" +
            "- Never write the whole file, also not while thinking. New files (not sent by me) still go in full in their own ```cpp block.\n" +
            "- After the edits, one short line saying what was wrong.";
    }
}
