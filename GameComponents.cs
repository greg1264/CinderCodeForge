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
    /// "Fix the elevator component: it stays down": which component of the user's game that is, and its files (2.53). The app then loads them as the
    /// work folder of this one question (WorkFolder.SetComponent), so the agent changes the code that is built instead of writing a new component.
    ///  - All: the components in the game's code, by class, label and file name;
    ///  - InRequest: the ones a request wants changed. "make an elevator component" is a new one, "like the door component" only an example.
    /// No window code in here, so all of it can be tested.
    /// </summary>
    internal static class GameComponents
    {
        public sealed class Component
        {
            public string Name;                        // what the user sees in Sandbox ("Sample Rotator"), else the file name
            public string Class;                       // CWeaponAttachmentComponent
            public string Folder;                      // full path
            public List<string> Files = new();         // file names in that folder, .h first
            public HashSet<string> Keys = new();       // "samplerotator": small letters and digits only, without "component"
        }

        private const int MaxFiles = 4000;
        private static readonly Regex ClassRx = new(@"\bclass\s+(?:\w+_API\s+)?(\w+)\s*(?:final\s*)?:\s*public\s+(?:\w+::)*\w*EntityComponent\b");
        private static readonly Regex RegisteredRx = new(@"\bSCHEMATYC_MAKE_ENV_COMPONENT\s*\(\s*(?:\w+::)*(\w+)\s*\)");
        private static readonly Regex LabelRx = new(@"CTypeDesc\s*<\s*(?:\w+::)*(\w+)\s*>(?:(?!CTypeDesc)[\s\S])*?\bSetLabel\s*\(\s*""([^""]+)""");

        /// <summary>The components in this code folder (the game's Code folder), with the files each one is in.</summary>
        public static List<Component> All(string codeFolder)
        {
            var list = new List<Component>();
            if (string.IsNullOrWhiteSpace(codeFolder) || !Directory.Exists(codeFolder)) return list;
            var labels = new Dictionary<string, string>(StringComparer.Ordinal);
            var where = new Dictionary<string, List<string>>(StringComparer.Ordinal);     // class -> files it is defined / registered in
            foreach (var path in CodeFiles(codeFolder))
            {
                string text;
                try { if (new FileInfo(path).Length > 2_000_000) continue; text = File.ReadAllText(path); } catch { continue; }
                if (text.IndexOf("Component", StringComparison.Ordinal) < 0) continue;
                foreach (Match m in ClassRx.Matches(text).Concat(RegisteredRx.Matches(text)))
                {
                    if (!where.TryGetValue(m.Groups[1].Value, out var files)) where[m.Groups[1].Value] = files = new List<string>();
                    if (!files.Contains(path, StringComparer.OrdinalIgnoreCase)) files.Add(path);
                }
                foreach (Match m in LabelRx.Matches(text)) labels.TryAdd(m.Groups[1].Value, m.Groups[2].Value);
            }
            foreach (var (cls, files) in where)
            {
                string folder = Path.GetDirectoryName(files[0]), stem = Path.GetFileNameWithoutExtension(files[0]);
                var all = files.Where(f => Path.GetDirectoryName(f).Equals(folder, StringComparison.OrdinalIgnoreCase)).ToList();
                foreach (var ext in new[] { ".h", ".hpp", ".inl", ".cpp" })
                {
                    string other = Path.Combine(folder, stem + ext);
                    if (!all.Contains(other, StringComparer.OrdinalIgnoreCase) && File.Exists(other)) all.Add(other);
                }
                var c = new Component { Class = cls, Folder = folder, Files = all.Select(Path.GetFileName).OrderBy(f => f.EndsWith(".cpp", StringComparison.OrdinalIgnoreCase)).ThenBy(f => f, StringComparer.OrdinalIgnoreCase).ToList() };
                string plain = Regex.IsMatch(cls, "^C[A-Z]") ? cls.Substring(1) : cls;
                c.Name = Regex.Replace(labels.TryGetValue(cls, out var label) ? label : Regex.Replace(plain, "(?<=[a-z0-9])(?=[A-Z])", " "), @"\s*Component$", "");
                if (c.Name.Length == 0) c.Name = stem;
                c.Keys.Add(Key(plain));
                if (label != null) c.Keys.Add(Key(label));
                // the file's name too, when the file is about this one component only
                if (where.Count(w => w.Value.Any(f => f.Equals(files[0], StringComparison.OrdinalIgnoreCase))) == 1) c.Keys.Add(Key(stem));
                c.Keys.RemoveWhere(k => k.Length < 3);
                if (c.Keys.Count > 0) list.Add(c);
            }
            return list;
        }

        private static IEnumerable<string> CodeFiles(string folder)
        {
            var stack = new Stack<string>();
            stack.Push(folder);
            int n = 0;
            while (stack.Count > 0 && n < MaxFiles)
            {
                string d = stack.Pop();
                string[] files, dirs;
                try { files = Directory.GetFiles(d); dirs = Directory.GetDirectories(d); } catch { continue; }
                foreach (var f in files.OrderBy(f => f.EndsWith(".cpp", StringComparison.OrdinalIgnoreCase)).ThenBy(f => f, StringComparer.OrdinalIgnoreCase))
                    if (Path.GetExtension(f).ToLowerInvariant() is ".h" or ".hpp" or ".inl" or ".cpp" && n++ < MaxFiles) yield return f;
                foreach (var s in dirs)
                    if (!WorkFolder.SkipDir(Path.GetFileName(s)) && !Path.GetFileName(s).StartsWith("solution", StringComparison.OrdinalIgnoreCase)) stack.Push(s);
            }
        }

        /// <summary>"Sample Rotator Component" -> "samplerotator".</summary>
        private static string Key(string name)
        {
            string k = Regex.Replace(name ?? "", "[^A-Za-z0-9]", "").ToLowerInvariant();
            return k.Length > 9 && k.EndsWith("component") ? k.Substring(0, k.Length - 9) : k;
        }

        // ---------------------------------------------------------
        //  the request
        // ---------------------------------------------------------
        private static readonly Regex ChangeWord = new(
            @"\b(fix(?:es|ed|ing)?|repair|debug|bugs?|buggy|broken?|breaks?|chang(?:e|es|ing)|edit|updat(?:e|ing)|modify|adjust|improve|correct|rework|rewrite|refactor|tweak|tune|rename|remove|" +
            @"wrong|crash(?:es|ed|ing)?|problems?|issues?|errors?|fails?|stuck|" +
            @"(?:does|do|is|are|did|was|wo|ca|can|could|should)(?:n['’]?t| not)|cannot|never|no longer|still|instead of|" +
            @"make (?:the|my|our|this|that)|(?:add|put)\b[^.!?;\n]{1,120}?\b(?:to|in|into|on) (?:the|my|our|this|that))\b", RegexOptions.IgnoreCase);
        private static readonly Regex FixBefore = new(@"\b(?:fix|repair|debug|correct|(?:bugs?|mistakes?|errors?) in|(?:problems?|issues?|wrong) with)(?:\s+(?:the|my|our|this|that))?\s*$", RegexOptions.IgnoreCase);
        // what may follow a plain name in "fix the elevator ...": the sentence goes on, or it is about a part of it
        private const string AfterName = @"^\s+(?:it|its|that|which|so|when|while|because|since|to|in|on|at|and|or|as|if|with|for|where|after|before|now|again|please|from|is|does\w*|stays?|stops?|keeps?|goes|" +
                                         @"moves?|never|still|only|code|class)\b|^(?:\s+\w+){1,2}\s+(?:nodes?|pins?|signals?|propert(?:y|ies)|settings?|components?)\b";
        private static readonly Regex ExampleBefore = new(@"\b(?:like|same as|based on|similar to|compared? (?:to|with)|copy|copied from|as in|example)(?:\W+\w+){0,3}\W*$", RegexOptions.IgnoreCase);
        private static readonly Regex NewBefore = new(@"\b(?:(?:an?|another|new)(?:\s+[\w+#.-]+){0,4}|(?:make|create|write|build|generate|design|add)(?:\s+(?:me|us))?)\s*$", RegexOptions.IgnoreCase);
        private static readonly Regex OneThere = new(@"\b(?:the|my|our|this|that|your)(?:\s+\w+){0,2}\s*$", RegexOptions.IgnoreCase);

        /// <summary>The request asks for a change to something that is there (in any words).</summary>
        public static bool WantsChange(string text) => ChangeWord.IsMatch(NoCode(text));

        /// <summary>It means what was made just before: "fix the component", "it still stays down", "fix it".</summary>
        public static bool MeansTheLastOne(string text) =>
            WantsChange(text) && Regex.IsMatch(NoCode(text), @"\b(?:the|this|that|my|your) component\b(?!\s*[:,]?\s*(?:called|named))|\bfix (?:it|this|that)\b|\b(?:it|this|that) (?:still|never|\w+n['’]?t|does not|is not|will not|can ?not|crashes|breaks)\b", RegexOptions.IgnoreCase);

        private static string NoCode(string text) => Regex.Replace(text ?? "", @"```[\s\S]*?(```|$)", " ");

        /// <summary>The components the user wants changed, in the order he names them. Empty: none, or he wants a new one.</summary>
        public static List<Component> InRequest(string text, IReadOnlyList<Component> all)
        {
            var found = new List<Component>();
            text = NoCode(text);
            if (all.Count == 0 || !ChangeWord.IsMatch(text)) return found;
            var words = Regex.Matches(text, @"[A-Za-z0-9_]+").ToList();
            for (int i = 0; i < words.Count; i++)
                for (int n = Math.Min(5, words.Count - i); n >= 1; n--)
                {
                    int start = words[i].Index, end = words[i + n - 1].Index + words[i + n - 1].Length;
                    if (n > 1 && Regex.IsMatch(text.Substring(start, end - start), @"[.,:;!?\n(]")) continue;     // not across a sentence or a list
                    string said = string.Concat(words.Skip(i).Take(n).Select(w => w.Value)), key = Key(said);
                    var hits = all.Where(c => c.Keys.Contains(key) || n == 1 && Regex.IsMatch(said, "^C[A-Z]") && c.Keys.Contains(Key(said.Substring(1)))).ToList();
                    if (hits.Count == 0) continue;
                    string before = Regex.Match(text.Substring(0, start), @"[^.!?;\n]*$").Value, after = text.Substring(end);
                    // sure: "elevator component", ElevatorComponent, CElevatorComponent, Elevator.cpp, "component Elevator". A plain word ("door") only right after "fix the"
                    bool file = Regex.IsMatch(after, @"^\.(h|hpp|cpp|inl)\b", RegexOptions.IgnoreCase);
                    bool sure = file || said.EndsWith("component", StringComparison.OrdinalIgnoreCase) || Regex.IsMatch(after, @"^(?:['’]s)?\s+components?\b", RegexOptions.IgnoreCase) ||
                                Regex.IsMatch(before, @"\bcomponent(?:\s+(?:called|named))?\s*[:""'“]?\s*$", RegexOptions.IgnoreCase);
                    // ("fix the player spawn" isn't about Player)
                    bool fix = FixBefore.IsMatch(before) && (sure || !Regex.IsMatch(after, @"^\s+\w") || Regex.IsMatch(after, AfterName, RegexOptions.IgnoreCase));
                    if (!fix && (!sure || ExampleBefore.IsMatch(before) || !file && NewBefore.IsMatch(before) && !OneThere.IsMatch(before))) { i += n - 1; break; }
                    foreach (var c in hits.Take(1)) if (!found.Contains(c)) found.Add(c);
                    i += n - 1;
                    break;
                }
            return found.Take(3).ToList();
        }

        private static readonly HashSet<string> Empty = new(("find search look looking for at in on into the a an my our your this that these please pls and then so it its is are was has have had with of to can could would will you u me i we " +
            "fix fixes fixed fixing repair debug correct improve update change review check test go through play whole all any every everything some bug bugs buggy mistake mistakes error errors problem problems issue issues " +
            "wrong broken code file files h cpp component components game cryengine project load open get make sure works work working worked does doesn doesnt don dont do t s isn isnt not right properly good better again now there here " +
            "what whatever whats which just need needs want wants still something somewhere stuff things thing up out them").Split(' '));

        /// <summary>The request says what is wrong ("it stays down"), not only that the component has to be fixed.</summary>
        public static bool HasSymptom(string text, IEnumerable<Component> found)
        {
            var own = found.SelectMany(c => c.Files.Select(Path.GetFileNameWithoutExtension).Append(c.Name)).SelectMany(n => Regex.Split(Regex.Replace(n, "(?<=[a-z0-9])(?=[A-Z])", " "), @"\W+").Append(n).Append("C" + n))
                .Concat(found.SelectMany(c => c.Keys)).Select(w => w.ToLowerInvariant()).ToHashSet();
            return Regex.Matches(NoCode(text).ToLowerInvariant(), "[a-z0-9_]+").Select(m => m.Value).Any(w => !Empty.Contains(w) && !own.Contains(w) && !own.Contains(Key(w))) || (text ?? "").Contains("```");
        }

        /// <summary>The components these files are of (the agent's last answer), when they are in the game now.</summary>
        public static List<Component> OfFiles(IEnumerable<string> names, IReadOnlyList<Component> all)
        {
            var set = names.Where(n => n != null).Select(n => Path.GetFileName(n.Replace('\\', '/'))).ToHashSet(StringComparer.OrdinalIgnoreCase);
            return all.Where(c => c.Files.Any(set.Contains)).Take(3).ToList();
        }

        // ---------------------------------------------------------
        //  the closest one that is there already, for a NEW component (2.55)
        // ---------------------------------------------------------
        /// <summary>Words that say nothing about what a component does.</summary>
        private static readonly HashSet<string> Vague = new(("simple standard general generic basic custom normal new better own non another component components entity entities game object objects system manager controller handler helper " +
            "test sample example my the a an and or of for to in on at with that this it its is are be can when while from into by as make create write build generate design add need want give me us use uses using please cryengine cry engine c cpp " +
            "schematyc node nodes signal signals setable settable set get able number one two all any some only also should will has have not no property properties value values code file class setting settings called named").Split(' '));

        /// <summary>"attachments", "attaches", "attachment" -> "attach". Only for comparing words.</summary>
        internal static string Stem(string word)
        {
            string w = (word ?? "").ToLowerInvariant();
            foreach (var end in new[] { "ments", "ment", "ings", "ing", "ers", "ors", "er", "or", "ed", "es", "s", "e" })
                if (w.Length - end.Length >= 4 && w.EndsWith(end, StringComparison.Ordinal)) { w = w.Substring(0, w.Length - end.Length); break; }
            if (w.Length > 4 && w[^1] == w[^2] && "bdgmnprt".Contains(w[^1])) w = w.Substring(0, w.Length - 1);      // spinning -> spin
            return w;
        }

        private static List<string> StemsOf(string text) =>
            Regex.Matches(Regex.Replace(text ?? "", "(?<=[a-z0-9])(?=[A-Z])", " "), "[A-Za-z]+").Select(m => m.Value.ToLowerInvariant())
                 .Where(w => w.Length >= 3 && !Vague.Contains(w)).Select(Stem).Where(s => !Vague.Contains(s)).Distinct().ToList();

        /// <summary>
        /// The component in the game that is closest to a new one: its name shares a telling word with the new one's name ("AttachmentComponent": Weapon Attachment),
        /// or two words with the request. A word for the same thing counts too, for less ("truck": Vehicle Driver). same: one with exactly the new name is there already (never the example: it can be an earlier try). Null when nothing is close.
        /// </summary>
        public static Component Closest(string request, string newName, IReadOnlyList<Component> all, out Component same, IReadOnlyList<string[]> sameWords = null)
        {
            var lines = (sameWords ?? Array.Empty<string[]>()).Select(l => l.Where(w => !w.Contains(' ')).Select(Stem).ToHashSet()).Where(l => l.Count > 1).ToList();
            string key = Key(newName);
            same = key.Length < 3 ? null : all.FirstOrDefault(c => c.Keys.Contains(key));
            var name = StemsOf(newName).ToHashSet();
            var asked = StemsOf(NoCode(request)).ToHashSet();
            var words = all.ToDictionary(c => c, c => StemsOf(c.Name));
            Component best = null;
            double most = 0;
            foreach (var c in all)
            {
                if (c == same || c.Class.StartsWith("CSample", StringComparison.Ordinal) || words[c].Count == 0) continue;
                double score = 0;
                int inName = 0, inBoth = 0;
                foreach (var w in words[c])
                {
                    int has = words.Values.Count(l => l.Contains(w));
                    if (has > 6) continue;                          // "player": says nothing about which one
                    bool n = name.Contains(w), r = asked.Contains(w);
                    double weight = n ? 2 : r ? 1 : 0;
                    var like = lines.Where(l => l.Contains(w)).SelectMany(l => l).Where(x => x != w).ToHashSet();
                    bool likeName = !n && name.Any(like.Contains);
                    weight += (likeName ? 1.2 : 0) + 0.5 * Math.Min(2, asked.Count(x => like.Contains(x) && !(likeName && name.Contains(x))));
                    if (weight == 0) continue;
                    if (n || likeName) inName++;
                    inBoth++;
                    score += weight / Math.Sqrt(has);
                }
                if (inName == 0 && inBoth < 2) continue;
                // all of its name matches: closer than one word of four ("Signal Gate" for a sliding gate)
                score *= 0.5 + 0.5 * inBoth / Regex.Matches(Regex.Replace(c.Name, "(?<=[a-z0-9])(?=[A-Z])", " "), @"\w+").Count;
                if (score > most) { most = score; best = c; }
            }
            return best;
        }

        /// <summary>
        /// The code of a component to work from: the functions that fit the request whole, with their comments, up to about maxChars; of the others the name and line.
        /// pathOf makes the path the agent's tools understand. Null when its code can't be read.
        /// </summary>
        public static string Excerpt(Component c, string request, string newName, int maxChars, Func<string, string> pathOf, out int shown)
        {
            shown = 0;
            var want = StemsOf(newName + " " + NoCode(request)).Where(w => w.Length >= 4).ToList();
            var functions = new List<(string file, string name, int line, int endLine, string code, int rank, int order)>();
            string header = null;
            foreach (var f in c.Files)
            {
                string path = Path.Combine(c.Folder, f), text;
                try { text = File.ReadAllText(path).Replace("\r\n", "\n"); } catch { continue; }
                string t = AnswerChecks.Mask(text);
                var declared = Regex.Match(t, @"\b(?:class|struct)\s+(?:\w+_API\s+)?" + c.Class + @"\b[^;{]*\{");
                if (declared.Success)
                {
                    int end = AnswerChecks.MatchClose(t, declared.Index + declared.Length - 1, '{', '}');
                    header = pathOf(path) + " lines " + LineAt(t, declared.Index) + "-" + LineAt(t, end < 0 ? t.Length - 1 : end);
                }
                foreach (Match m in Regex.Matches(t, @"^[^\n;{}#]*?\b" + c.Class + @"\s*::\s*(~?\w+)\s*\(", RegexOptions.Multiline))
                {
                    int close = AnswerChecks.MatchClose(t, m.Index + m.Length - 1, '(', ')');
                    int open = close < 0 ? -1 : AnswerChecks.BodyAfterParams(t, close + 1);
                    int stop = open < 0 ? -1 : AnswerChecks.MatchClose(t, open, '{', '}');
                    if (stop < 0) continue;
                    int start = m.Index;
                    while (start > 0)      // the comment above it says why it is done like this
                    {
                        int above = text.LastIndexOf('\n', Math.Max(0, start - 2)) + 1;
                        if (above >= start || !text.Substring(above, start - above).TrimStart().StartsWith("//", StringComparison.Ordinal)) break;
                        start = above;
                    }
                    string name = m.Groups[1].Value, code = text.Substring(start, stop - start + 1);
                    if (name is "Register" or "ReflectType") continue;       // nodes and GUIDs: the sample shows those
                    string bare = Regex.Replace(name, "^~?" + c.Class + "$", "");
                    var parts = StemsOf(bare);
                    int rank = want.Count(w => parts.Any(p => p == w || p.StartsWith(w, StringComparison.Ordinal) || w.StartsWith(p, StringComparison.Ordinal) && p.Length >= 4)) * 10;
                    rank += name switch { "ProcessEvent" or "Begin" or "End" or "Update" => 6, "Initialize" or "OnShutDown" => 4, _ => name[0] == '~' ? 4 : 0 };
                    if (Regex.IsMatch(name, "^(?:Set|Get|Is|Has)[A-Z]") && code.Count(ch => ch == '\n') < 8) rank -= 6;    // small ones say little
                    functions.Add((path, name, LineAt(t, m.Index), LineAt(t, stop), code, rank, functions.Count));
                }
            }
            if (functions.Count == 0)
            {   // all of it is in the class itself
                foreach (var f in c.Files)
                {
                    string path = Path.Combine(c.Folder, f), text;
                    try { text = File.ReadAllText(path).Replace("\r\n", "\n"); } catch { continue; }
                    string t = AnswerChecks.Mask(text);
                    var m = Regex.Match(t, @"\b(?:class|struct)\s+(?:\w+_API\s+)?" + c.Class + @"\b[^;{]*\{");
                    int end = m.Success ? AnswerChecks.MatchClose(t, m.Index + m.Length - 1, '{', '}') : -1;
                    if (end < 0) continue;
                    string body = text.Substring(m.Index, end - m.Index + 1);
                    if (body.Length > maxChars) return c.Name + " (class " + c.Class + "): read it with read_file \"" + pathOf(path) + "\", start_line " + LineAt(t, m.Index) + ".\n";
                    shown = 1;
                    return c.Name + " (class " + c.Class + "), " + pathOf(path) + " from line " + LineAt(t, m.Index) + ":\n```cpp\n" + body + "\n```\n";
                }
                return null;
            }
            var take = new HashSet<int>();
            int room = maxChars;
            foreach (var f in functions.OrderByDescending(f => f.rank).ThenBy(f => f.order))
            {
                if (f.code.Length > room) continue;
                take.Add(f.order);
                room -= f.code.Length;
            }
            var sb = new System.Text.StringBuilder();
            sb.Append(c.Name).Append(" (class ").Append(c.Class).Append(header == null ? ")" : ", declared in " + header + ")").Append(":\n");
            foreach (var g in functions.GroupBy(f => f.file))
            {
                var whole = g.Where(f => take.Contains(f.order)).OrderBy(f => f.line).ToList();
                if (whole.Count > 0)
                {
                    sb.Append("```cpp\n");
                    foreach (var f in whole) sb.Append("// ").Append(pathOf(f.file)).Append(" line ").Append(f.line).Append('\n').Append(f.code).Append("\n\n");
                    sb.Append("```\n");
                    shown += whole.Count;
                }
                var rest = g.Where(f => !take.Contains(f.order)).OrderBy(f => f.line).ToList();
                if (rest.Count > 0)
                    sb.Append("Not shown, in ").Append(pathOf(g.Key)).Append(" (read_file with start_line when you need one): ")
                      .Append(string.Join(", ", rest.Take(60).Select(f => f.name + " " + f.line + "-" + f.endLine))).Append(rest.Count > 60 ? "..." : "").Append('\n');
            }
            return sb.ToString();
        }

        /// <summary>What goes with the task of a new component. Code null: nothing close; Same: where one with this name is already.</summary>
        public sealed class Example
        {
            public string Name, Code, Same;
            public int Shown;
        }

        private const int ExampleChars = 13000;     // about 4000 tokens: what reading it with the tools would take, at most

        /// <summary>The closest component in the user's game, with the part of its code that fits. Null when the game's code isn't set.</summary>
        public static Example ForNew(string request, string newName)
        {
            string code = SaveTargets.ReadGameSource?.Trim();
            if (string.IsNullOrEmpty(code) || !Directory.Exists(code)) return null;
            var c = Closest(request, newName, All(code), out var same, KnowledgeBase.SameWords);
            var e = new Example { Same = same == null ? null : string.Join(", ", same.Files.Select(f => AgentTools.Short(Path.Combine(same.Folder, f)))) };
            if (c == null) return e;
            e.Name = c.Name;
            e.Code = Excerpt(c, request, newName, ExampleChars, AgentTools.Short, out e.Shown);
            if (e.Shown == 0) e.Code = null;
            return e;
        }

        private static int LineAt(string t, int pos)
        {
            int line = 1;
            for (int i = 0; i < pos && i < t.Length; i++) if (t[i] == '\n') line++;
            return line;
        }
    }
}
