// CinderCode Forge - Copyright (C) 2026 Gform
// SPDX-License-Identifier: GPL-3.0-or-later. Additional terms (keep the credit, mark changes): see NOTICE.md

using System.Text.RegularExpressions;

namespace CppSnippetPad
{
    /// <summary>
    /// Checks a CMakeLists.txt (made from svfire's real Code\CMakeLists.txt, the shape a CRYENGINE 5.7 game/plugin uses).
    /// Errors: ( ) not matching, text in " " not closed (a cut-off file), start_sources()/end_sources() missing,
    /// no CryGameModule(/CryEditorPlugin(/CryEngineModule( after them, a listed file that isn't on disk
    /// (inside add_sources(...) and add_library(...); ${VAR} from set(VAR "...") lines is filled in).
    /// Warnings: the same file listed twice; X.cpp listed while X.h is on disk but not listed (or the other way round).
    /// </summary>
    public static class CMakeChecker
    {
        public static bool IsCMakeFile(string name) =>
            name != null && (Path.GetFileName(name).Equals("CMakeLists.txt", StringComparison.OrdinalIgnoreCase) ||
                             name.EndsWith(".cmake", StringComparison.OrdinalIgnoreCase));

        /// <param name="folder">the folder the CMakeLists.txt is in (null: listed files aren't looked for on disk)</param>
        public static List<Problem> Check(string text, string folder)
        {
            var problems = new List<Problem>();
            text = (text ?? "").Replace("\r\n", "\n");
            var lines = text.Split('\n');
            var lineStart = new int[lines.Length];
            for (int i = 0, pos = 0; i < lines.Length; i++) { lineStart[i] = pos; pos += lines[i].Length + 1; }

            void Add(ProblemKind kind, int line, string msg)
            {
                line = Math.Max(0, Math.Min(line, lines.Length - 1));
                problems.Add(new Problem { Kind = kind, Line = line, Start = lineStart[line], Length = Math.Max(1, lines[line].Length), Message = msg });
            }

            // 1. ( ) and " " (comments # ... skipped, \" inside text skipped)
            int depth = 0, openLine = -1;
            for (int i = 0; i < lines.Length; i++)
            {
                string l = lines[i];
                bool inText = false;
                for (int c = 0; c < l.Length; c++)
                {
                    char ch = l[c];
                    if (inText)
                    {
                        if (ch == '\\') { c++; continue; }
                        if (ch == '"') inText = false;
                        continue;
                    }
                    if (ch == '#') break;   // comment to the end of the line
                    if (ch == '"') { inText = true; continue; }
                    if (ch == '(') { if (depth == 0) openLine = i; depth++; }
                    else if (ch == ')')
                    {
                        depth--;
                        if (depth < 0) { Add(ProblemKind.Error, i, "')' with no '(' before it"); depth = 0; }
                    }
                }
                if (inText) Add(ProblemKind.Error, i, "text in \" \" is not closed on this line" + (i >= LastLine(lines) ? " (the file looks cut off here)" : ""));
            }
            if (depth > 0) Add(ProblemKind.Error, openLine, "this '(' is never closed" + " (is the end of the file missing?)");

            // 2. the key lines a CRYENGINE CMakeLists.txt has
            bool hasAddSources = Regex.IsMatch(text, @"^\s*add_sources\s*\(", RegexOptions.Multiline);
            bool hasStart = Regex.IsMatch(text, @"^\s*start_sources\s*\(\s*\)", RegexOptions.Multiline);
            bool hasEnd = Regex.IsMatch(text, @"^\s*end_sources\s*\(\s*\)", RegexOptions.Multiline);
            if (hasAddSources && !hasStart) Add(ProblemKind.Error, 0, "start_sources() is missing (it goes before the add_sources blocks)");
            if (hasAddSources && !hasEnd) Add(ProblemKind.Error, LastLine(lines), "end_sources() is missing (it goes after the last add_sources block)");
            if (hasStart && hasEnd && !Regex.IsMatch(text, @"^\s*(CryGameModule|CryEditorPlugin|CryEngineModule|CryEngineStaticModule)\s*\(", RegexOptions.Multiline))
                Add(ProblemKind.Error, LastLine(lines), "no CryGameModule(...) / CryEditorPlugin(...) after end_sources(): the project itself is missing");

            // 3. listed files: on disk? twice? partner left out?
            var vars = new Dictionary<string, string>(StringComparer.Ordinal);
            if (folder != null)
            {
                vars["CMAKE_CURRENT_SOURCE_DIR"] = folder.Replace('\\', '/');
                vars["CMAKE_SOURCE_DIR"] = folder.Replace('\\', '/');
            }
            foreach (Match m in Regex.Matches(text, @"^\s*set\s*\(\s*(\w+)\s+""([^""]*)""", RegexOptions.Multiline))
                vars[m.Groups[1].Value] = m.Groups[2].Value;

            var listed = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);   // full path -> line
            string block = null;   // "add_sources" / "add_library" while inside one
            int blockDepth = 0;
            int ifDepth = 0;       // inside if(...) ... endif(): optional (like if(EXISTS ".../CVarOverrides.h")), not looked for on disk
            for (int i = 0; i < lines.Length; i++)
            {
                string t = lines[i].Trim();
                if (Regex.IsMatch(t, @"^if\s*\(", RegexOptions.IgnoreCase)) ifDepth++;
                else if (Regex.IsMatch(t, @"^endif\s*\(", RegexOptions.IgnoreCase)) ifDepth = Math.Max(0, ifDepth - 1);
                if (block == null)
                {
                    var bm = Regex.Match(t, @"^(add_sources|add_library)\s*\(");
                    if (bm.Success) { block = bm.Groups[1].Value; blockDepth = 0; }
                    else continue;
                }
                foreach (char ch in StripComment(t)) { if (ch == '(') blockDepth++; else if (ch == ')') blockDepth--; }

                var entry = Regex.Match(t, @"^""([^""]+)""\s*$");
                if (entry.Success && Regex.IsMatch(entry.Groups[1].Value, @"\.(c|cc|cpp|cxx|h|hpp|inl)$", RegexOptions.IgnoreCase))
                {
                    string raw = entry.Groups[1].Value;
                    string expanded = Expand(raw, vars);
                    if (expanded != null)
                    {
                        string full = Path.IsPathRooted(expanded) || folder == null ? expanded : Path.Combine(folder, expanded);
                        full = full.Replace('/', Path.DirectorySeparatorChar);
                        if (listed.TryGetValue(full, out int first))
                            Add(ProblemKind.Warning, i, raw + " is listed twice (also line " + (first + 1) + ")");
                        else listed[full] = i;
                        if (folder != null && ifDepth == 0 && Path.IsPathRooted(full) && !File.Exists(full))
                            Add(ProblemKind.Error, i, raw + " is not on disk" + (block == "add_library" ? " (a made-up or misspelled library file?)" : " (misspelled, moved or deleted?)"));
                    }
                }
                if (blockDepth <= 0 && t.Contains(")")) block = null;
            }

            // partner: X.cpp listed, X.h on disk but not listed (or the other way round) - only for the game's own files
            if (folder != null)
                foreach (var kv in listed)
                {
                    string ext = Path.GetExtension(kv.Key).ToLowerInvariant();
                    if (ext != ".cpp" && ext != ".h") continue;
                    if (!kv.Key.StartsWith(Path.GetFullPath(folder), StringComparison.OrdinalIgnoreCase)) continue;
                    if (kv.Key.Contains(Path.DirectorySeparatorChar + "ThirdParty" + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)) continue;
                    string other = Path.ChangeExtension(kv.Key, ext == ".cpp" ? ".h" : ".cpp");
                    if (File.Exists(other) && !listed.ContainsKey(other))
                        Add(ProblemKind.Warning, kv.Value, Path.GetFileName(other) + " is on disk but not listed (its partner " + Path.GetFileName(kv.Key) + " is)");
                }

            // 4. the ending against the real one kept in the guide ("### The real ending" in the CMake folder)
            var real = RealEndingLines();
            if (real != null)
            {
                int at = EndingStart(lines, real);
                if (at >= 0)
                {
                    var tail = lines.Skip(at).Select(l => l.TrimEnd()).ToList();
                    while (tail.Count > 0 && tail[^1].Length == 0) tail.RemoveAt(tail.Count - 1);
                    for (int k = 0; k < Math.Max(tail.Count, real.Count); k++)
                    {
                        if (k < tail.Count && k < real.Count && tail[k].Trim() == real[k].Trim()) continue;   // indentation doesn't matter
                        if (k >= tail.Count)
                            Add(ProblemKind.Error, at + tail.Count - 1, "the file stops here: the real ending (in the guide) goes on " + (real.Count - tail.Count) +
                                " more lines, next: " + Short(real[k]));
                        else if (k >= real.Count)
                            Add(ProblemKind.Error, at + k, "extra line after the real ending (#END-CUSTOM): " + Short(tail[k]));
                        else
                            Add(ProblemKind.Error, at + k, "from here the ending differs from the real one (in the guide): expected " + Short(real[k]) + ", found " + Short(tail[k]));
                        break;   // one message: the first place it goes wrong
                    }
                }
            }

            return problems.OrderBy(p => p.Line).ToList();
        }

        private static string Short(string l)
        {
            l = (l ?? "").Trim();
            return "\"" + (l.Length > 70 ? l.Substring(0, 70) + "..." : l) + "\"";
        }

        /// <summary>Where the real ending starts in these lines: its first line ("# Opus 1.5.2 ..."), else its set(SV_OPUS_DIR ...) line. -1 = not found.</summary>
        private static int EndingStart(string[] lines, List<string> real)
        {
            int at = Array.FindIndex(lines, l => l.Trim() == real[0].Trim());
            if (at >= 0) return at;
            int realSet = real.FindIndex(l => l.TrimStart().StartsWith("set(SV_OPUS_DIR", StringComparison.Ordinal));
            if (realSet < 0) return -1;
            int set = Array.FindIndex(lines, l => l.Trim() == real[realSet].Trim());
            return set < 0 ? -1 : Math.Max(0, set - realSet);   // the comment lines above it belong to the ending too
        }

        // the real ending, read from the guide's CMake topics (cached by file time)
        private static string _endingFile;
        private static DateTime _endingTime;
        private static List<string> _ending;

        /// <summary>
        /// The real end of the game's CMakeLists.txt (from "# Opus 1.5.2" to "#END-CUSTOM"), from the first ```cmake block after a
        /// "### The real ending" heading in %AppData%\CppSnippetPad\cryengine-guide\CMake\*.md. Null when there is none.
        /// </summary>
        public static List<string> RealEndingLines()
        {
            try
            {
                string dir = Path.Combine(CryRules.Folder, "CMake");
                if (!Directory.Exists(dir)) return null;
                foreach (var f in Directory.GetFiles(dir, "*.md").OrderBy(x => x, StringComparer.OrdinalIgnoreCase))
                {
                    var t = File.GetLastWriteTimeUtc(f);
                    if (f == _endingFile && t == _endingTime) return _ending;
                    string text = File.ReadAllText(f).Replace("\r\n", "\n");
                    int h = text.IndexOf("### The real ending", StringComparison.Ordinal);
                    if (h < 0) continue;
                    var m = Regex.Match(text.Substring(h), @"```cmake\n(.*?)\n```", RegexOptions.Singleline);
                    if (!m.Success) continue;
                    var ls = m.Groups[1].Value.Split('\n').Select(l => l.TrimEnd()).ToList();
                    while (ls.Count > 0 && ls[^1].Length == 0) ls.RemoveAt(ls.Count - 1);
                    if (ls.Count < 3) continue;
                    _endingFile = f; _endingTime = t; _ending = ls;
                    return ls;
                }
            }
            catch { }
            return null;
        }

        /// <summary>
        /// The edit guard for CMakeLists.txt. If the edited file ends with exactly the real ending (from the guide), that
        /// ending may replace whatever was there (a cut-off or made-up end); the part ABOVE it still follows the
        /// file-lines-only rule. Otherwise the whole file follows it (RemovedTooMuch).
        /// </summary>
        public static List<string> EditProblems(string before, string after, string question)
        {
            var real = RealEndingLines();
            if (real != null)
            {
                var a = (after ?? "").Replace("\r\n", "\n").Split('\n');
                int at = EndingStart(a, real);
                if (at >= 0)
                {
                    var tail = a.Skip(at).Select(l => l.TrimEnd()).ToList();
                    while (tail.Count > 0 && tail[^1].Length == 0) tail.RemoveAt(tail.Count - 1);
                    if (tail.Select(l => l.Trim()).SequenceEqual(real.Select(l => l.Trim())))
                    {
                        var b = (before ?? "").Replace("\r\n", "\n").Split('\n');
                        int bAt = EndingStart(b, real);
                        string beforeTop = string.Join("\n", bAt >= 0 ? b.Take(bAt) : b);
                        string afterTop = string.Join("\n", a.Take(at));
                        return RemovedTooMuch(beforeTop, afterTop, question);
                    }
                }
            }
            return RemovedTooMuch(before, after, question);
        }

        /// <summary>
        /// When a CMakeLists.txt ends with the real ending apart from indentation (the AI often turns tabs into spaces),
        /// put the real ending back exactly. Returns the text unchanged otherwise.
        /// </summary>
        public static string SnapEnding(string text)
        {
            var real = RealEndingLines();
            if (real == null || text == null) return text;
            var a = text.Replace("\r\n", "\n").Split('\n');
            int at = EndingStart(a, real);
            if (at < 0) return text;
            var tail = a.Skip(at).Select(l => l.Trim()).ToList();
            while (tail.Count > 0 && tail[^1].Length == 0) tail.RemoveAt(tail.Count - 1);
            if (!tail.SequenceEqual(real.Select(l => l.Trim()))) return text;
            return string.Join("\n", a.Take(at).Concat(real)) + "\n";
        }

        private static int LastLine(string[] lines)
        {
            for (int i = lines.Length - 1; i >= 0; i--) if (lines[i].Trim().Length > 0) return i;
            return 0;
        }

        private static string StripComment(string t)
        {
            bool inText = false;
            for (int c = 0; c < t.Length; c++)
            {
                if (t[c] == '"') inText = !inText;
                else if (t[c] == '#' && !inText) return t.Substring(0, c);
            }
            return t;
        }

        /// <summary>Fills in ${VAR}; null when one isn't known (then the file isn't looked for).</summary>
        private static string Expand(string s, Dictionary<string, string> vars)
        {
            for (int guard = 0; guard < 10 && s.Contains("${"); guard++)
            {
                bool unknown = false;
                s = Regex.Replace(s, @"\$\{(\w+)\}", m =>
                {
                    if (vars.TryGetValue(m.Groups[1].Value, out var v)) return v;
                    unknown = true;
                    return m.Value;
                });
                if (unknown) return null;
            }
            return s.Contains("${") ? null : s;
        }

        /// <summary>
        /// Edit guard: the lines an edit took out of a CMakeLists.txt. Only file lines ("Components/X.cpp") may go;
        /// anything else (start_sources, end_sources, CryGameModule, set(...), the custom block...) = a problem.
        /// More than 3 file lines need the question to say remove/delete.
        /// </summary>
        public static List<string> RemovedTooMuch(string before, string after, string question)
        {
            var problems = new List<string>();
            var afterLines = (after ?? "").Replace("\r\n", "\n").Split('\n').Select(l => l.Trim()).GroupBy(l => l).ToDictionary(g => g.Key, g => g.Count());
            var removedFiles = new List<string>();
            bool inCustom = false;   // #BEGIN-CUSTOM ... #END-CUSTOM is the user's own block: changes there are fine
            foreach (var raw in (before ?? "").Replace("\r\n", "\n").Split('\n'))
            {
                string l = raw.Trim();
                if (l.StartsWith("#BEGIN-CUSTOM")) inCustom = true;
                if (l.StartsWith("#END-CUSTOM")) { inCustom = false; continue; }
                if (l.Length == 0 || inCustom) continue;
                if (afterLines.TryGetValue(l, out int n) && n > 0) { afterLines[l] = n - 1; continue; }
                if (Regex.IsMatch(l, @"^""[^""]+""$")) removedFiles.Add(l);
                else problems.Add("the edit removes the line: " + (l.Length > 80 ? l.Substring(0, 80) + "..." : l));
            }
            bool askedToRemove = Regex.IsMatch(question ?? "", @"\b(remove|delete|take out|drop)\b", RegexOptions.IgnoreCase);
            if (removedFiles.Count > 3 && !askedToRemove)
                problems.Add("the edit removes " + removedFiles.Count + " file lines (" + string.Join(", ", removedFiles.Take(4)) + "...), but the question didn't ask to remove any");
            return problems;
        }
    }
}
