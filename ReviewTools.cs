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
    /// Helpers for agent answers (2.15; were in QwenWriter, which is gone with the Qwen2.5 writer):
    ///  - SplitFiles: one ``` block per file, whatever shape the model used;
    ///  - Definitions / LostDefinitions: a fix that drops whole functions is not taken;
    ///  - the "Review twice" prompt: Qwen4 (as the agent) reviews its own files against the task, the guide, the knowledge
    ///    and the checker results, and fixes them itself; for C++ the second time it plays the code through instead.
    /// </summary>
    internal static class ReviewTools
    {
        /// <summary>The "Review twice" box (%AppData%\CppSnippetPad\review-twice.txt).</summary>
        public static bool Enabled
        {
            get
            {
                try { string f = Path.Combine(SettingsDir, "review-twice.txt"); return File.Exists(f) && File.ReadAllText(f).Trim() == "on"; }
                catch { return false; }
            }
            set
            {
                try { Directory.CreateDirectory(SettingsDir); File.WriteAllText(Path.Combine(SettingsDir, "review-twice.txt"), value ? "on" : "off"); }
                catch { }
            }
        }
        private static string SettingsDir =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "CppSnippetPad");

        public const string NoChange = "NO CHANGE";

        /// <summary>The most steps the agent takes for a task, and for each review of it: half of that (2.52, was 10; 7 for a change to existing files).</summary>
        public const int AgentSteps = 32, ReviewSteps = AgentSteps / 2;

        /// <summary>The most look-ups in a C++ review: round 1, and the round that plays the code through (0 = no limit, the other languages).</summary>
        public static int Lookups(int round, Lang lang) => lang != Lang.Cpp ? 0 : PlaysThrough(round, lang) ? 3 : 8;

        /// <summary>The file name on a block's first line, or null.</summary>
        public static string NameOf(string code)
        {
            var m = FileHeaderRx.Match((code ?? "").TrimStart().Split('\n')[0].TrimEnd('\r'));
            return m.Success ? m.Groups[1].Value : null;
        }

        /// <summary>
        /// An answer that was cut off at the length limit: its last ``` block never closed, so that file isn't whole and must not be used.
        /// Returns the answer without it; cut = its name ("a file" when it has none), or null when every block is closed.
        /// </summary>
        public static string DropCutFile(string answer, out string cut)
        {
            cut = null;
            string text = (answer ?? "").Replace("\r\n", "\n");
            int open = -1;
            foreach (Match m in Regex.Matches(text, @"^[ \t]*```.*$", RegexOptions.Multiline))
                open = open < 0 ? m.Index : -1;
            if (open < 0) return answer;
            int nl = text.IndexOf('\n', open);
            cut = (nl < 0 ? null : NameOf(text.Substring(nl + 1))) ?? "a file";
            return text.Substring(0, open).TrimEnd() + "\n";
        }

        /// <summary>
        /// The second review of C++ asks something else than the first (2.51): not "does it follow the rules" but "what does it do when it runs".
        /// Seen 2026-12-25: round 1 called an elevator right because it matched a sample with the same mistake, and four behaviour bugs stayed in.
        /// </summary>
        public static bool PlaysThrough(int round, Lang lang) => round == 2 && lang == Lang.Cpp;

        /// <summary>Round 1 of a new component that is like one the user has: next to his code, function by function.</summary>
        private static string Compare(GameComponents.Example near) =>
            "\nFIRST: COMPARE WITH " + near.Name + ", the user's own component that does a similar job in his game. Its code is below, before yours. Take its functions one by one, next to the ones of yours " +
            "that do the same job, and read both line by line:\n" +
            "- What is what: for every id, pointer and name in yours, which one of " + near.Name + " is it? Two different things there that became one here (or the other way round) is a mistake until " +
            "you can show it isn't.\n" +
            "- Every engine call: the same call, on the same thing, with the same thing passed to it?\n" +
            "- What yours leaves out: a check, a call before or after, something remembered and put back. \"That is only for " + near.Name + "\" needs a reason: what would happen without it in the new one?\n" +
            "- What yours says (descriptions, comments, how to use it): does the code really do that?\n" +
            "Write every difference as one line, not in a code block: what " + near.Name + " does -> what yours does -> RIGHT (why the task needs it) or MISTAKE. A new name for the same thing is no difference. " +
            "His code can have mistakes too: something done better in yours is RIGHT. Every MISTAKE gets fixed. Don't take over what the task doesn't need, and never its GUIDs.\n";

        /// <summary>What the play-through round has to do: signals, math, order of calls, with numbers.</summary>
        private static string PlayThrough(bool component, bool change, bool whole)
        {
            var sb = new StringBuilder();
            sb.Append("\nThis round is DIFFERENT. The rules, names and includes are checked elsewhere (round 1, the compiler): don't do that here. Find out what the code DOES: play it through by hand, " +
                      "with real numbers, and write it down.\n")
              .Append("\"It matches the sample\" or \"the user's other component does it too\" proves nothing here: they can have the same mistake. Only the values count.\n")
              .Append(whole ? "Start with the situations your change is about: WRONG with the old lines (-), right with yours (+). Then all the others below, for the whole component.\n"
                    : change ? "Start with what the user asked for or complained about: play it with the OLD lines (-), where it goes wrong, and with YOUR lines (+), where it must come out right. " +
                               "Then play what your change touches, and what calls it.\n" : "");
            return sb.Append(PlayList(component)).Append("\nLeave out what the code doesn't have (no signals: say so in one line). You rarely need a tool for this: at most 3 look-ups, only when you don't know what an engine ")
                     .Append(component ? "" : "or Qt ").Append("function does. What you can't find quickly goes in one line after COULD NOT CHECK, in your words, never in a file.\n\n").ToString();
        }

        /// <summary>The situations to play through: signals, math, order of calls. For the second review, and for "fix the component" with no symptom.</summary>
        public static string PlayList(bool component)
        {
            var sb = new StringBuilder();
            sb.Append("\nA. SIGNALS (everything the code tells others: ").Append(component ? "Schematyc signals, listeners, callbacks" : "Qt signals, callbacks, listeners").Append(")\n")
              .Append("For each signal, list EVERY place where the thing it reports starts or ends, not only the place that sends it. Then: is it sent exactly once each time, never missing and never twice?\n")
              .Append("- The same call 5 times in a row. A call with the value it has already. A call while it is still busy with the one before.\n")
              .Append("- The same thing happening because a setting changed, with no call at all.\n")
              .Append("\nB. MATH\n")
              .Append("Take the default values and steps of 0.1 seconds. Write the numbers of the first, the second and the last step. Does it end exactly where it should: not past it, not just before it?\n")
              .Append("- Change each setting once halfway, and once when everything has finished and stands still. Do the values stored earlier still mean the same? What does the next call do?\n")
              .Append("- 0, a negative number, the highest and one more than the highest, one very long step (0.5 s). Division by zero, a wrong index, int where float is needed.\n")
              .Append("\nC. ORDER\n");
            if (component)
                sb.Append("Write the members after each step:\n")
                  .Append("- The graph's Start signal calls a node BEFORE the first Update.\n")
                  .Append("- One Update, then that node, one Update, and only then Reset with nParam[0] == 1 (this can happen in Sandbox). Is what the node started still going on?\n")
                  .Append("- The game .exe: that node first, then GameplayStarted, and no Reset at all.\n")
                  .Append("- Leave game mode halfway (Reset 0) and play again, three times. Is everything back exactly as it was placed, every time?\n")
                  .Append("- Turned off halfway with Set Enabled, then on again.\n")
                  .Append("\nD. WHO IS WHO (when more than one entity plays a part)\n")
                  .Append("Give every entity its own number: the one this component sits on = 101, the others 202, 303. Play each way to use the component once, from its node or property to the last engine call, " +
                          "and write the number behind every id and entity pointer: GetEntity(202) -> 202, SetSomething(101).\n")
                  .Append("- Read the sentence that comes out: is it the right one of them that is moved, asked, changed or remembered? Does what this component does really end up at 101 or 202, as the task says?\n")
                  .Append("- Every text a property or node shows the user (\"empty means this entity\"): play exactly that.\n");
            else
                sb.Append("Write the members after each step:\n")
                  .Append("- A function, slot or callback that is called before the thing it uses is made or loaded.\n")
                  .Append("- The same button or call twice, quickly. Closing or destroying it halfway, then opening it again.\n")
                  .Append("- An object deleted by someone else while this code still has its pointer.\n");
            return sb.ToString();
        }

        /// <summary>The prompt for review round n (1 or 2): the agent compares its files with the rules and fixes them itself.</summary>
        public static string ReviewPrompt(int round, string task, IReadOnlyList<string> files, string checker, string guide, string knowledge, Lang lang = Lang.Cpp,
                                          string card = null, string change = null, int rounds = 2, GameComponents.Example near = null, bool namesChecked = false)
        {
            var sb = new StringBuilder();
            bool play = PlaysThrough(round, lang);
            sb.Append("REVIEW ROUND ").Append(round).Append(" of ").Append(rounds).Append(play ? ": PLAY IT THROUGH.\n" : ".\n");
            bool whole = change != null && play && WorkFolder.PlayAll;    // "fix the component", no symptom: the old code counts too
            if (whole)
                sb.Append("The user asked you to fix this component and named no symptom. Review ALL of it as it is now: the code that was there already and your change (the lines with + and - below).\n")
                  .Append("- Every situation that comes out WRONG gets fixed, also when the mistake was there before you. Don't just list it.\n")
                  .Append("- Nothing else: no new features, no clean-ups, no nicer code. What no WRONG line shows stays as it is.\n")
                  .Append("- The whole files are below: don't read them again with the tools.\n");
            else if (change != null)
                sb.Append("The user's files below were there already").Append(WorkFolder.Component != null ? "" : " and they work").Append(". You changed them for the task. Review ONLY YOUR CHANGE (the lines with + and - below):\n")
                  .Append("- Does it do what the task asks, does it compile, and does it break anything around it?\n")
                  .Append("- Do NOT improve the user's other code. No new buttons, functions, checks or clean-ups he didn't ask for, however useful. What you notice in his old code goes in your " +
                          "words, one line each, after ALSO NOTICED: he decides.\n")
                  .Append("- The whole files are below: don't read them again with the tools. If the change is right, answer straight away.\n");
            else sb.Append(round == 1
                ? "These are the files you just wrote. Review them as if someone else wrote them: expect mistakes.\n"
                : play ? "These are the files as they are after round 1.\n"
                : "These are the files after your round-1 fixes. Check them once more, just as carefully.\n");
            sb.Append("The user's task: ").Append((task ?? "").Trim()).Append('\n');
            if (!string.IsNullOrWhiteSpace(card)) sb.Append("How you read it (settled, don't ask again what it means):\n").Append(card.Trim()).Append('\n');
            if (change != null) sb.Append("\n===== YOUR CHANGE =====\n").Append(change.Trim('\n').Length == 0 ? "(no line changed so far)" : change.Trim('\n')).Append("\n===== END OF YOUR CHANGE =====\n");
            if (play) sb.Append(PlayThrough(EngineBuild.IsComponent(files), change != null, whole));
            bool compare = near?.Code != null && change == null && !play && lang == Lang.Cpp && EngineBuild.IsComponent(files);
            if (compare) sb.Append(Compare(near));
            if (!play) sb.Append('\n').Append(change != null ? "Compare your change with:\n" : compare ? "THEN compare the code with:\n" : "Compare the code, line by line, with:\n")
              .Append("1. the task: does it do everything asked, and nothing broken?\n")
              .Append(lang == Lang.Cpp ? "2. the CRYENGINE guide rules below (registration macros, CMake, paths, file formats, Qt rules);\n" : "2. the " + CodeLang.Name(lang) + " rules below;\n")
              .Append("3. the knowledge notes below (lessons from earlier mistakes);\n")
              .Append(lang == Lang.Cpp ? "4. the app's checker results below (from the real engine and Qt headers, but a checker can guess wrong: check it);\n"
                    : lang == Lang.Lua ? "4. the app's checker results below (a real Lua 5.1 syntax check: those errors are certain);\n" : lang == Lang.Web ? "4. the app's checker results below (files that are asked for but missing: certain);\n" : "4. the app's checker results below, if any;\n")
              .Append(lang == Lang.Cpp ? "5. C++ / Qt 5.12 itself: will it compile, and does it do what the task asks when it runs?\n"
                    : lang == Lang.Lua ? "5. Lua 5.1 itself: does every function you call exist, and does it do what the task asks when it runs?\n"
                    : lang == Lang.Web ? "5. the browser itself. Walk through it as it runs, from the first line of the main script: is everything made before it is used (a constructor that calls reset() before it made " +
                                         "this.group crashes)? Does every import have its file and its export, every getElementById its element, every method you call a definition? Then one round of play: start, each key and button, winning, losing, restart.\n"
                    : "5. C# / .NET 10 itself: will dotnet build take it (every type in the files, every using, the .csproj), and does it do what the task asks when it runs?\n")
              .Append(lang == Lang.Cpp ? (namesChecked ? "The names are done: the app looked up every function you call in all the code of the engine and the game, and looked at the includes and pins. What it found is in the checker " +
                                         "results; the compiler does the rest. Don't look up whether something exists.\n" : "") +
                                         "You have " + Lookups(round, lang) + " look-ups for this review, the app counts them. Use them for what an engine function DOES, or for the right function when the checker results say one is wrong " +
                                         "(class_api, the user's similar code). Your time goes into reading the code.\n\n"
                    : "Use your tools to check anything you aren't sure of (code_library, knowledge, search_code, and github_search when those don't tell you).\n\n");
            sb.Append("Then answer:\n")
              .Append(play ? "- First the play-through: one plain line per situation (not in a code block): what happens -> the values -> right, or WRONG. Numbers, never \"looks right\".\n" +
                             "- Then the mistakes, one line each. A mistake needs a WRONG line with its numbers. Don't make one up to have something to fix.\n" +
                             "- After a fix, play that situation again, and the ones next to it: a fix may not break what was right.\n"
                           : compare ? "- First the differences with " + near.Name + " (one line each), then the other mistakes you found (one line each).\n"
                           : "- First a short list of the mistakes you found (one line each).\n")
              .Append("- Then EVERY file that needs a change, complete: " + CodeLang.BlockRule(lang) + ". " +
                      "Files that are fine: don't send them. Keep every function you don't change exactly as it is.\n")
              .Append(change != null && !whole ? "- If your change is right, reply " + NoChange + " and no code (then ALSO NOTICED: lines, if you have any).\n" : play ? "- If every line is right: the play-through lines, then " + NoChange + " on a line of its own, and no code.\n"
                                      : compare ? "- If every difference is RIGHT and nothing else is wrong: the differences, then " + NoChange + " on a line of its own, and no code.\n"
                                      : "- If nothing needs to change, reply with exactly: " + NoChange + "\n");
            if (change != null && WorkFolder.Component != null)
                sb.Append("- The component is built already: GUIDs, class, signal and node names and the short IDs in quotes that were there must be the same as before.\n");
            if (EngineBuild.IsComponent(files))
                sb.Append("- A game component: don't read, check or send the game's CMakeLists.txt. The app adds the component's lines to it itself. {NEW-GUID} is right too: the app fills it in.\n");
            sb.Append("\n===== CHECKER RESULTS =====\n").Append(string.IsNullOrWhiteSpace(checker) ? "(no mistakes found by the checkers)" : checker.Trim()).Append('\n');
            if (!string.IsNullOrWhiteSpace(guide)) sb.Append(lang == Lang.Cpp ? "\n===== CRYENGINE GUIDE RULES =====\n" : "\n===== " + CodeLang.Name(lang) + " RULES =====\n").Append(guide.Trim()).Append('\n');
            if (!string.IsNullOrWhiteSpace(knowledge)) sb.Append("\n===== KNOWLEDGE =====\n").Append(knowledge.Trim()).Append('\n');
            if (compare) sb.Append("\n===== TO COMPARE WITH: ").Append(near.Name).Append(" (the user's, not to be changed) =====\n").Append(near.Code.Trim()).Append('\n');
            sb.Append(compare ? "\n===== YOUR CODE =====\n" : "\n===== THE CODE =====\n");
            foreach (var f in files) sb.Append("\n```").Append(CodeLang.Fence(NameOf(f), lang)).Append('\n').Append(f.TrimEnd()).Append("\n```\n");
            return sb.ToString();
        }

        // a file's name line on its own: // MaterialPane.cpp, # CMakeLists.txt (not #include / #pragma: those have more words)
        private static readonly Regex FileHeaderRx = new(
            @"^[ \t]*(?://|#|--|<!--|/\*)[ \t]*(?:file[ \t]*(?:name)?[ \t]*:[ \t]*)?([A-Za-z0-9_][\w\-./\\]*\.(?:h|hpp|cpp|c|inl|cxx|cc|cs|csproj|lua|js|mjs|html?|css)|CMakeLists\.txt)[ \t]*(?:-->|\*/)?[ \t]*$",
            RegexOptions.Multiline | RegexOptions.IgnoreCase);
        private static readonly Regex FenceRx = new(@"^[ \t]*```[ \t]*([A-Za-z+#]*)[^\n]*\n([\s\S]*?)^[ \t]*```[ \t]*$", RegexOptions.Multiline);

        /// <summary>
        /// The name line twice on top ("// Elevator.cpp", then the file's own "// Elevator.cpp"): one goes. Else the first would be a file of one line
        /// (found 2026-12-25: a file that wasn't changed at all looked like "233 -> 1 lines").
        /// </summary>
        private static string OneNameLine(string code)
        {
            static string Base(Match h) => h.Groups[1].Value.Replace('\\', '/').Split('/')[^1];
            var heads = FileHeaderRx.Matches(code);
            for (int i = heads.Count - 1; i > 0; i--)
            {
                int end = heads[i - 1].Index + heads[i - 1].Length;
                if (Base(heads[i]).Equals(Base(heads[i - 1]), StringComparison.OrdinalIgnoreCase) && code.Substring(end, heads[i].Index - end).Trim().Length == 0)
                    code = code.Substring(0, end) + code.Substring(heads[i].Index + heads[i].Length);
            }
            return code;
        }

        /// <summary>
        /// One ``` block per file. Qwen2.5 sometimes puts all 7 files in ONE block with their // Name lines inside
        /// (seen 2026-12-22): that block would be saved / reviewed / replaced as one file named after its first line.
        /// Splits such blocks at each name line; a CMakeLists.txt part gets ```cmake and a "# CMakeLists.txt" first line
        /// (a "//" line breaks CMake). Text outside the blocks is kept.
        /// </summary>
        public static string SplitFiles(string answer)
        {
            if (string.IsNullOrEmpty(answer)) return answer ?? "";
            string text = CodeEnds.AddFences(answer.Replace("\r\n", "\n"));
            return FenceRx.Replace(text, m =>
            {
                string lang = m.Groups[1].Value, code = OneNameLine(m.Groups[2].Value);
                var heads = FileHeaderRx.Matches(code);
                bool cmakeOnly = heads.Count == 1 && heads[0].Groups[1].Value.Equals("CMakeLists.txt", StringComparison.OrdinalIgnoreCase);
                // one name line in the MIDDLE ("// X.cpp" after a header with #pragma once and no name line): the part
                // before it is X.h (seen 2026-12-22 in a self-check fix that put both files in one block)
                if (heads.Count == 1 && !cmakeOnly && heads[0].Index > 0)
                {
                    string before = code.Substring(0, heads[0].Index);
                    string nm = heads[0].Groups[1].Value;
                    if (Regex.IsMatch(before, @"^\s*#\s*pragma\s+once", RegexOptions.Multiline) &&
                        Regex.IsMatch(nm, @"\.(cpp|cxx|cc|c)$", RegexOptions.IgnoreCase))
                    {
                        string hName = Regex.Replace(nm, @"\.(cpp|cxx|cc|c)$", ".h", RegexOptions.IgnoreCase);
                        return "```cpp\n// " + hName + "\n" + before.Trim('\n').TrimEnd() + "\n```\n\n```" + (lang == "" ? "cpp" : lang) + "\n" +
                               code.Substring(heads[0].Index).Trim('\n').TrimEnd() + "\n```";
                    }
                }
                if (heads.Count < 2 && !cmakeOnly) return code == m.Groups[2].Value ? m.Value : "```" + lang + "\n" + code.TrimEnd('\n') + "\n```";
                // everything before the first name line belongs to the first file (e.g. a stray blank line)
                var sb = new StringBuilder();
                for (int i = 0; i < heads.Count; i++)
                {
                    int start = i == 0 ? 0 : heads[i].Index;
                    int end = i + 1 < heads.Count ? heads[i + 1].Index : code.Length;
                    string part = code.Substring(start, end - start).Trim('\n');
                    string name = heads[i].Groups[1].Value;
                    bool cmake = name.EndsWith("CMakeLists.txt", StringComparison.OrdinalIgnoreCase);
                    if (cmake) part = FileHeaderRx.Replace(part, "# CMakeLists.txt", 1);
                    if (part.Trim().Length == 0) continue;
                    if (sb.Length > 0) sb.Append("\n\n");
                    sb.Append("```").Append(CodeLang.Fence(name)).Append('\n')
                      .Append(part.TrimEnd()).Append("\n```");
                }
                return sb.ToString();
            });
        }

        // "void CFoo::Bar(int x) const {" / "CFoo::CFoo() : m_x(0) {": a member function DEFINITION (not a call, not a declaration)
        private static readonly Regex DefinitionRx = new(
            @"^[ \t]*(?:[\w:<>,\*&~ \t]+?[ \t\*&]+)?((?:[A-Za-z_]\w*::)+~?[A-Za-z_]\w*)[ \t]*\([^;{}]*\)[ \t\r\n]*(?:const[ \t\r\n]*)?(?:noexcept[ \t\r\n]*)?(?:override[ \t\r\n]*)?(?::[^;{]*)?\{",
            RegexOptions.Multiline);

        /// <summary>The member functions a file defines (Class::Method), each once.</summary>
        public static HashSet<string> Definitions(string code)
        {
            var set = new HashSet<string>(StringComparer.Ordinal);
            foreach (Match m in DefinitionRx.Matches(code ?? "")) set.Add(m.Groups[1].Value);
            return set;
        }

        /// <summary>
        /// Definitions the old version of a file had that the new one dropped. A "fix" that silently loses whole functions
        /// (seen 2026-12-22: a self-check fix dropped FlushSignals, GetCurrentState, IsInState and GetTimeInState) is not taken.
        /// </summary>
        public static List<string> LostDefinitions(string oldCode, string newCode)
        {
            var now = Definitions(newCode);
            return Definitions(oldCode).Where(d => !now.Contains(d)).ToList();
        }

        /// <summary>The reply says NO CHANGE and has no code.</summary>
        public static bool IsNoChange(string reply) =>
            !string.IsNullOrWhiteSpace(reply) && !reply.Contains("```") &&
            Regex.IsMatch(reply, @"\bNO\s+CHANGE\b", RegexOptions.IgnoreCase);

        /// <summary>Class / function names worth a knowledge lookup: QTableWidget, CDockableWidget, REGISTER_VIEWPANE_FACTORY...</summary>
        public static string KnowledgeWords(IEnumerable<string> files)
        {
            var words = new List<string>();
            foreach (var f in files)
                foreach (Match m in Regex.Matches(f ?? "", @"\b(?:Q[A-Z]\w+|C[A-Z][a-z]\w+|I[A-Z][a-z]\w+|[A-Z][A-Z0-9]+(?:_[A-Z0-9]+){1,})\b"))
                    if (!words.Contains(m.Value)) words.Add(m.Value);
            return string.Join(" ", words.Take(40));
        }
    }
}
