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
    /// The folder the user asked the agent to work in ("in D:\Tools\FolderSizes, add ..."). The agent loads its code, sends the files it
    /// changes back whole (retyped), and the app saves them there after a preview. Nothing outside this folder is ever written.
    ///  - FromTask: the folder named in the user's own words; Load: the file list and the code for the agent;
    ///  - Finish / Check: edits of long files made whole, and what is wrong with a retyped file (left-out parts, lost functions);
    ///  - Plan / Save / Undo: what goes where, written with a backup, and taken back again.
    ///  - SetComponent: the folder of a component the user wants fixed (GameComponents.cs), for that one question.
    /// No window code in here, so all of it can be tested.
    /// </summary>
    internal static class WorkFolder
    {
        public const string Label = "work";
        private const int LoadChars = 24000;       // code sent along with the task; more than this and the agent reads the files itself
        private const int ReadChars = 60000;       // one whole file for the agent
        private const int ComponentChars = 50000;  // the code of a component to fix, sent along with the task (Door + Elevator are 45000)
        public const int RetypeLines = 700;        // longer files are changed with edits: retyping them doesn't fit in one answer
        private const int MaxFiles = 20000;

        /// <summary>The folder (full path), or null. Until another one is named, it is switched off, or the app closes.</summary>
        public static string Folder { get; private set; }
        /// <summary>A folder the user only pointed at ("like the one in D:\Old"): the agent may read it, nothing is saved there.</summary>
        public static string ReadOnlyFolder { get; private set; }
        public static bool Active => Folder != null;
        /// <summary>The user named the folder in the question that runs now (not in an earlier one).</summary>
        public static bool NamedNow;

        private static readonly HashSet<string> _seen = new(StringComparer.OrdinalIgnoreCase);              // files whose whole text the agent had
        private static readonly Dictionary<string, DateTime> _stamps = new(StringComparer.OrdinalIgnoreCase); // their time then

        public static void Set(string folder)
        {
            string f = folder == null ? null : Path.GetFullPath(folder).TrimEnd('\\', '/');
            if (!string.Equals(f, Folder, StringComparison.OrdinalIgnoreCase)) { _seen.Clear(); _stamps.Clear(); }
            Folder = f;
            _component = null;
            _componentFiles.Clear();
        }

        // ---- a component of the game that is being fixed: only its files matter, the ~100 others in the folder don't ----
        private static string _component;                    // "Elevator", or null
        private static string _folderBefore;                 // the user's own work folder, back after the question
        private static readonly HashSet<string> _componentFiles = new(StringComparer.OrdinalIgnoreCase);
        /// <summary>The component(s) this question is about ("Elevator"), or null: an ordinary work folder.</summary>
        public static string Component => Active ? _component : null;
        public static bool IsComponentFile(string rel) => _component == null || _componentFiles.Contains((rel ?? "").Replace('\\', '/'));

        private static bool _playAll;
        /// <summary>The user wants the component fixed but says nothing about what is wrong: all of it is played through, and what goes wrong is fixed.</summary>
        public static bool PlayAll => Component != null && _playAll;

        /// <summary>Works in the folder of these components until EndComponent (the next question).</summary>
        public static void SetComponent(string names, string folder, IEnumerable<string> files, bool playAll = false)
        {
            string before = _component != null ? _folderBefore : Folder;
            Set(folder);
            _folderBefore = before;
            _component = names;
            _playAll = playAll;
            _componentFiles.UnionWith(files.Select(f => f.Replace('\\', '/')));
        }

        /// <summary>The question about a component is over: back to the folder the user chose himself, or none.</summary>
        public static bool EndComponent()
        {
            if (_component == null) return false;
            string before = _folderBefore;
            _folderBefore = null;
            Set(before != null && Directory.Exists(before) ? before : null);
            return true;
        }

        public static void SetReadOnly(string folder) => ReadOnlyFolder = folder == null ? null : Path.GetFullPath(folder).TrimEnd('\\', '/');

        public static bool Contains(string fullPath) => Active && Inside(Folder, fullPath);

        private static bool Inside(string folder, string path) =>
            path != null && (path.StartsWith(folder + "\\", StringComparison.OrdinalIgnoreCase) || path.StartsWith(folder + "/", StringComparison.OrdinalIgnoreCase));

        // ---------------------------------------------------------
        //  the folder in the user's words
        // ---------------------------------------------------------
        public sealed class Named
        {
            public string Folder;      // exists
            public string File;        // the user named this file (relative), or null
            public bool ReadOnly;      // "like the one in ...", "explain ...": not a place to save in
        }

        internal static Regex PathStart = new(OperatingSystem.IsWindows() ? @"(?<![A-Za-z])[A-Za-z]:[\\/]" : @"(?<![\w/:.])/(?=\w)");
        private static readonly Regex ReferenceWord = new(@"\b(like|same as|based on|similar to|compared? (?:to|with)|copy|copied|example|reference|look(?:ing)? at|see|explain|describe|review|what (?:is|does))\b", RegexOptions.IgnoreCase);
        private static readonly Regex WorkWord = new(@"\b(load|open|edit|change|fix|update|modify|rewrite|retype|refactor|rename|improve|work|save|add|remove)\b", RegexOptions.IgnoreCase);

        /// <summary>Every existing folder (or file: its folder) the text names, in order. Paths may have spaces, with or without quotes.</summary>
        public static List<Named> FromTask(string text)
        {
            var list = new List<Named>();
            text ??= "";
            int from = 0;
            while (from < text.Length)
            {
                var m = PathStart.Match(text, from);
                if (!m.Success) break;
                from = m.Index + m.Length;
                int end = text.IndexOfAny(new[] { '\n', '\r', '"', '<', '>', '|', '*', '?' }, m.Index + 2);
                string rest = text.Substring(m.Index, (end < 0 ? text.Length : end) - m.Index);
                // the longest beginning that exists: "D:\My Tools\App, add a button" -> D:\My Tools\App
                for (int len = Math.Min(rest.Length, 300); len >= 3; len--)
                {
                    if (len < rest.Length && (char.IsLetterOrDigit(rest[len]) || rest[len] == '_') && rest[len - 1] is not ('\\' or '/')) continue;   // not in the middle of a name
                    string p = rest.Substring(0, len).TrimEnd(' ');
                    if (p.Length < 2) break;
                    bool dir, file;
                    try
                    {
                        dir = Directory.Exists(p); file = !dir && File.Exists(p);
                        if (!dir && !file)
                        {   // without the punctuation of the sentence ("(2)" can be part of a real name, so that was tried first)
                            p = p.TrimEnd('.', ',', ';', ':', ')', '\'', '`');
                            if (p.Length < 2) continue;
                            dir = Directory.Exists(p); file = !dir && File.Exists(p);
                        }
                    }
                    catch { continue; }
                    if (!dir && !file) continue;
                    if (!dir && Path.GetDirectoryName(p) is not { Length: > 0 }) continue;
                    // the nearest word before the path says what it is for
                    string before = Regex.Match(text.Substring(0, m.Index), @"[^.!?;\n]*$").Value;
                    int asRef = ReferenceWord.Matches(before).LastOrDefault()?.Index ?? -1, asWork = WorkWord.Matches(before).LastOrDefault()?.Index ?? -1;
                    string folder = Path.GetFullPath(dir ? p : Path.GetDirectoryName(p)).TrimEnd('\\', '/');
                    if (folder.Length < 2 || folder.EndsWith(":")) { from = m.Index + p.Length; list.Add(new Named { Folder = Path.GetFullPath(p) }); break; }
                    if (list.All(n => !n.Folder.Equals(folder, StringComparison.OrdinalIgnoreCase)))
                        list.Add(new Named { Folder = folder, File = file ? Path.GetFileName(p) : null, ReadOnly = asRef > asWork });
                    from = m.Index + p.Length;
                    break;
                }
            }
            return list;
        }

        /// <summary>Why the agent may not work in this folder (a whole drive, Windows, your user folder...), or null.</summary>
        public static string Refused(string folder)
        {
            string f = Path.GetFullPath(folder).TrimEnd('\\', '/');
            if (Path.GetDirectoryName(f + Path.DirectorySeparatorChar) is null || Directory.GetParent(f) == null || f.EndsWith(":")) return "that is a whole drive";
            foreach (var s in new[] { Environment.SpecialFolder.Windows, Environment.SpecialFolder.ProgramFiles, Environment.SpecialFolder.ProgramFilesX86, Environment.SpecialFolder.CommonApplicationData })
            {
                string sys = Environment.GetFolderPath(s).TrimEnd('\\', '/');
                if (sys.Length > 0 && (f.Equals(sys, StringComparison.OrdinalIgnoreCase) || Inside(sys, f))) return "that is a Windows or program folder";
            }
            foreach (var s in new[] { Environment.SpecialFolder.UserProfile, Environment.SpecialFolder.MyDocuments, Environment.SpecialFolder.DesktopDirectory, Environment.SpecialFolder.ApplicationData, Environment.SpecialFolder.LocalApplicationData })
            {
                string own = Environment.GetFolderPath(s).TrimEnd('\\', '/');
                if (own.Length > 0 && (f.Equals(own, StringComparison.OrdinalIgnoreCase) || Inside(f, own))) return "that holds all your own files: name the project's folder inside it";
            }
            return null;
        }

        // ---------------------------------------------------------
        //  loading
        // ---------------------------------------------------------
        /// <summary>The text files in the folder, relative with /, without build output.</summary>
        public static List<string> Files()
        {
            if (Folder == null) return new List<string>();
            _list = (Folder, DateTime.UtcNow, FilesIn(Folder));
            return _list.files;
        }

        private static (string folder, DateTime at, List<string> files) _list;
        /// <summary>The list again when it is only a few seconds old: names are looked up many times in a row.</summary>
        public static List<string> Listed() => _list.folder == Folder && (DateTime.UtcNow - _list.at).TotalSeconds < 5 ? _list.files : Files();

        private static List<string> FilesIn(string folder)
        {
            var list = new List<string>();
            var stack = new Stack<string>();
            stack.Push(folder);
            while (stack.Count > 0 && list.Count < MaxFiles)
            {
                string d = stack.Pop();
                try
                {
                    foreach (var f in Directory.EnumerateFiles(d))
                        if ((AgentTools.TextExts.Contains(Path.GetExtension(f)) || WebBuild.IsWeb(f)) && !f.EndsWith(".log", StringComparison.OrdinalIgnoreCase)) list.Add(Path.GetRelativePath(folder, f).Replace('\\', '/'));
                    foreach (var s in Directory.EnumerateDirectories(d))
                        if (!SkipDir(Path.GetFileName(s)) && (File.GetAttributes(s) & FileAttributes.ReparsePoint) == 0) stack.Push(s);
                }
                catch { /* no access: left out */ }
            }
            list.Sort(StringComparer.OrdinalIgnoreCase);
            return list;
        }

        internal static bool SkipDir(string name) => name.ToLowerInvariant() is "bin" or "obj" or ".vs" or ".git" or ".svn" or "node_modules" or "packages";

        /// <summary>What the agent gets with the task: the rules, the file list, and the code when it isn't too much.</summary>
        public static string Load(string task, out int files, out int loaded)
        {
            files = loaded = 0;
            if (!Active) return "";
            var all = Files();
            files = all.Count;
            var info = all.Select(f => (rel: f, size: Size(f))).ToList();
            // named in the task first, then small ones
            bool Named(string rel) => (task ?? "").IndexOf(Path.GetFileName(rel), StringComparison.OrdinalIgnoreCase) >= 0 ||
                                      Path.GetFileNameWithoutExtension(rel).Length > 3 && Regex.IsMatch(task ?? "", @"\b" + Regex.Escape(Path.GetFileNameWithoutExtension(rel)) + @"\b", RegexOptions.IgnoreCase);
            if (Component != null) return LoadComponent(out loaded);
            bool fits = info.Sum(x => x.size) <= LoadChars;
            var take = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            long used = 0;
            foreach (var x in info.OrderByDescending(x => Named(x.rel)).ThenBy(x => x.size))
                if ((fits || Named(x.rel)) && used + x.size <= LoadChars) { take.Add(x.rel); used += x.size; }

            var sb = new StringBuilder();
            sb.Append("\n\n").Append(Rules()).Append("\nThe files in it").Append(all.Count >= MaxFiles ? " (the first " + MaxFiles + ")" : "").Append(":\n");
            foreach (var x in info.Take(300))
                sb.Append("- ").Append(x.rel).Append(take.Contains(x.rel) ? " (whole text below)" : " (" + Kb(x.size) + ", not loaded)").Append('\n');
            if (info.Count > 300) sb.Append("- ... and ").Append(info.Count - 300).Append(" more: find_files / list_folder with folder \"work\"\n");
            foreach (var x in info.Where(x => take.Contains(x.rel)))
            {
                string text = ReadText(Full(x.rel), out _);
                if (text == null) continue;
                Saw(x.rel);
                loaded++;
                sb.Append("\n--- ").Append(x.rel).Append(" ---\n").Append(text.Replace("\r\n", "\n").TrimEnd()).Append('\n');
            }
            return sb.ToString();
        }

        /// <summary>The code of the component(s) to fix, whole as far as there is room. The other files in the folder are only counted.</summary>
        private static string LoadComponent(out int loaded)
        {
            loaded = 0;
            var mine = Listed().Where(IsComponentFile).ToList();
            var take = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            long used = 0;
            foreach (var f in mine.OrderBy(Size)) if (used + Size(f) <= ComponentChars) { take.Add(f); used += Size(f); }
            var sb = new StringBuilder();
            sb.Append("\n\n").Append(Rules()).Append(PlayAll
                ? "- The user names NO symptom. That is clear enough: don't ask him what he saw (UNSURE: nothing). The task is: play ALL of this component through, and fix every situation that comes out WRONG. " +
                  "What to play comes with the next step. No new features, no clean-ups.\n\nIts files:\n"
                : "- FIRST find the cause: play what the user describes through this code with real values, and say in one or two lines what goes wrong and where. " +
                  "Then change only what the fix needs. Other mistakes you see: one line each after ALSO NOTICED, not changed.\n\nIts files:\n");
            foreach (var f in mine) sb.Append("- ").Append(f).Append(take.Contains(f) ? " (whole text below)" : " (" + Kb(Size(f)) + ", " + (Size(f) > ReadChars ? "too long to load: search_code in it, then read_file \"work:" + f + "\" with start_line)" : "not loaded: read it with read_file \"work:" + f + "\")")).Append('\n');
            sb.Append("(").Append(Listed().Count - mine.Count).Append(" more files in the folder belong to other components.)\n");
            foreach (var f in mine.Where(take.Contains))
            {
                string text = ReadText(Full(f), out _);
                if (text == null) continue;
                Saw(f);
                loaded++;
                sb.Append("\n--- ").Append(f).Append(" ---\n").Append(text.Replace("\r\n", "\n").TrimEnd()).Append('\n');
            }
            return sb.ToString();
        }

        /// <summary>A long file of the component that is read in parts: it can only be changed with edits, and those have to fit its text.</summary>
        public static bool ReadInParts(string rel)
        {
            if (Component == null || !IsComponentFile(rel) || Size(rel) <= ReadChars) return false;
            Saw(rel);
            return true;
        }

        private static string Kb(long size) => size < 1024 ? size + " bytes" : (size / 1024.0).ToString("0.#", System.Globalization.CultureInfo.InvariantCulture) + " KB";
        private static long Size(string rel) { try { return new FileInfo(Full(rel)).Length; } catch { return 0; } }
        private static string Full(string rel) => Path.Combine(Folder, rel.Replace('/', Path.DirectorySeparatorChar));

        private static void Saw(string rel)
        {
            _seen.Add(rel);
            try { _stamps[rel] = File.GetLastWriteTimeUtc(Full(rel)); } catch { }
        }

        /// <summary>The rules for work in this folder (with the task and in the system prompt of fix rounds).</summary>
        public static string Rules() =>
            "WORK FOLDER: " + Folder + " (label work:). The user asked you to work in THIS folder: his files here may be changed.\n" +
            (Component == null ? "" :
            "THIS IS A CHANGE TO A COMPONENT THAT IS ALREADY BUILT: " + Component + " (" + string.Join(", ", _componentFiles) + "). It may be placed in levels and used in graphs, so:\n" +
            "- Every GUID that is there stays exactly as it is. This goes before the guide's GUID rules. {NEW-GUID} only for something NEW (a new node, a new signal), or for a registered " +
            "function whose parameters or return type you change (old graph nodes crash on that: tell the user which node he has to place again).\n" +
            "- Don't rename the class, a signal, a registered function, or the short IDs in quotes of properties and pins.\n" +
            "- Only this component's files, no new ones, no CMakeLists.txt. If the fault is in another file, say so and don't change it.\n") +
            "- Read every file you change first (read_file \"work:<name>\" gives the whole file).\n" +
            "- Then RETYPE it: send the whole changed file, first line to last, in its own ``` block. The first line in the block is its path inside the folder " +
            "as a comment (// Forms/MainForm.cs, # CMakeLists.txt, -- Door.lua, <!-- App.csproj -->). The app takes that line off again and saves the file for you.\n" +
            "- Copy everything you don't change exactly, comments too. Never write \"... rest unchanged\": what you leave out is deleted.\n" +
            "- Files you don't change: leave them out. A new file: a new path in the same folder.\n" +
            "- Only a file of more than " + RetypeLines + " lines: send EDIT FILE: <its path> with SEARCH / REPLACE edits in place of the whole file" +
            " (<<<<<<< SEARCH, 2 to 6 lines copied exactly, =======, the new lines, >>>>>>> REPLACE).\n" +
            "- This goes before any other rule about where files go. Don't tell the user to copy or save files.\n";

        /// <summary>read_file for a file in the work folder: the whole text, no line numbers (it is going to be retyped).</summary>
        public static string ReadWhole(string fullPath, int start)
        {
            string rel = Path.GetRelativePath(Folder, fullPath).Replace('\\', '/');
            // while an answer is being checked its own version counts (2026-12-25: a fix step read the old file on the disk and called a right error wrong)
            bool draft = _drafts.TryGetValue(rel, out string text);
            if (!draft) text = ReadText(fullPath, out _);
            else if (ReadText(fullPath, out _) is string onDisk && onDisk.Replace("\r\n", "\n").TrimEnd() == text.Replace("\r\n", "\n").TrimEnd()) draft = false;
            if (text == null) return "ERROR: work:" + rel + " can't be read.";
            var lines = text.Replace("\r\n", "\n").TrimEnd('\n').Split('\n');
            start = Math.Clamp(start, 1, lines.Length);
            var sb = new StringBuilder();
            int i = start;
            for (; i <= lines.Length && sb.Length < ReadChars; i++) sb.Append(lines[i - 1]).Append('\n');
            bool whole = i > lines.Length;
            if (whole) Saw(rel);
            return "work:" + rel + ": lines " + start + "-" + (i - 1) + " of " + lines.Length + (draft ? " (YOUR new version, the one that is being checked: not saved yet)" : "") + (whole ? "" : " (read on with start_line " + i + ")") +
                   (lines.Length > RetypeLines ? ". Long file: change it with EDIT FILE edits" : "") + "\n" + sb;
        }

        /// <summary>The .csproj that builds these files: the nearest one above a changed file, else the only one, else one just above the folder.</summary>
        public static string CSharpProject(IEnumerable<string> rels)
        {
            if (!Active) return null;
            var projects = Files().Where(f => f.EndsWith(".csproj", StringComparison.OrdinalIgnoreCase)).ToList();
            string Dir(string p) => p.Contains('/') ? p.Substring(0, p.LastIndexOf('/') + 1) : "";
            foreach (var rel in rels)
            {
                var near = projects.Where(p => rel.StartsWith(Dir(p), StringComparison.OrdinalIgnoreCase)).OrderByDescending(p => Dir(p).Length).ToList();
                if (near.Count > 0 && near.Count(p => Dir(p).Length == Dir(near[0]).Length) == 1) return Path.GetFullPath(Full(near[0]));
            }
            if (projects.Count == 1) return Path.GetFullPath(Full(projects[0]));
            if (projects.Count > 1) return null;
            string up = Folder;
            for (int i = 0; i < 3 && (up = Path.GetDirectoryName(up)) != null; i++)
                try { var here = Directory.GetFiles(up, "*.csproj"); if (here.Length == 1) return here[0]; if (here.Length > 1) return null; } catch { return null; }
            return null;
        }

        // ---------------------------------------------------------
        //  the answer
        // ---------------------------------------------------------
        private static readonly Regex HeadRx = new(@"^\s*(?://|#|--|<!--|/\*)\s*(?:file\s*(?:name)?\s*:\s*)?(?<name>[\w][\w\-./\\ ]*\.\w+)\s*(?:-->|\*/)?\s*$", RegexOptions.IgnoreCase);
        private static readonly Regex FenceRx = new(@"^[ \t]*```[^\n]*\n([\s\S]*?)^[ \t]*```[ \t]*$\n?", RegexOptions.Multiline);
        private static readonly Regex LeftOutRx = new(@"^\s*(?://|#|--|/\*|<!--)?\s*(?:\.\.\.|…|\[).{0,60}\b(rest|unchanged|existing|same|remaining|previous|omitted)\b|^\s*(?://|#|--|/\*|<!--)\s*.{0,40}\b(rest of|unchanged|remains? the same|existing code|omitted|same as before)\b.{0,40}$", RegexOptions.IgnoreCase);

        /// <summary>
        /// The answer with one block per file and the edits of long files turned into whole files. An edit that doesn't fit the file is left
        /// out (problems says why).
        /// </summary>
        public static string Finish(string answer, List<string> problems = null)
        {
            string text = ReviewTools.SplitFiles((answer ?? "").Replace("\r\n", "\n"));
            if (!Active || !Edits.HasEdits(text)) return text;
            var whole = new StringBuilder();
            var edits = Edits.Parse(text);
            var here = new HashSet<string>(StringComparer.OrdinalIgnoreCase);   // edits of files in this folder; others (an open tab) stay as they are
            foreach (var g in edits.Where(e => e.File != null).GroupBy(e => e.File, StringComparer.OrdinalIgnoreCase))
            {
                string rel = Find(g.Key, out string why);
                string old = rel == null ? null : _drafts.TryGetValue(rel, out var draft) ? draft : ReadText(Full(rel), out _);
                if (rel == null && why == null) continue;
                here.Add(g.Key);
                if (old == null) { problems?.Add(g.Key + ": " + (why ?? "it can't be read") + ". Send the whole file, with its path"); continue; }
                var r = Edits.Apply(rel, old.Replace("\r\n", "\n"), g);
                if (r.Failed.Count > 0) { problems?.Add(rel + ": " + string.Join("; ", r.Failed)); continue; }
                whole.Append("\n```").Append(CodeLang.Fence(rel)).Append('\n').Append(Head(rel)).Append('\n').Append(r.After.TrimEnd()).Append("\n```\n");
            }
            string all = text;
            text = FenceRx.Replace(text, m => Edits.HasEdits(m.Groups[1].Value) && Edits.Parse(all.Substring(0, m.Index + m.Length)).LastOrDefault()?.File is string f && here.Contains(f) ? "" : m.Value);
            return text.TrimEnd() + "\n" + whole;
        }

        private static readonly Dictionary<string, string> _drafts = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>The files as the agent has them now (not saved yet): edits in a fix round are for these, not for the ones on disk.</summary>
        public static void SetDrafts(IEnumerable<(string name, string code)> files)
        {
            _drafts.Clear();
            if (!Active || files == null) return;
            foreach (var (name, code) in files)
                if (Find(name, out _) is string rel) _drafts[rel] = TakeHeadOff(rel, code.Replace("\r\n", "\n"), ReadText(Full(rel), out _)?.Replace("\r\n", "\n"));
        }

        private static string Head(string rel) => Path.GetExtension(rel).ToLowerInvariant() switch
        {
            ".csproj" or ".xml" or ".vcxproj" or ".mtl" or ".xaml" or ".props" or ".targets" or ".html" or ".htm" => "<!-- " + rel + " -->",
            ".css" => "/* " + rel + " */",
            ".lua" => "-- " + rel,
            ".txt" or ".cmake" or ".py" or ".yml" or ".yaml" or ".ini" or ".cfg" => "# " + rel,
            _ => "// " + rel,
        };

        /// <summary>The existing file a name in the answer means (relative with /): the path itself, or the only file of that name. Null + why when there are several.</summary>
        private static string Find(string name, out string why)
        {
            why = null;
            string n = (name ?? "").Trim().Replace('\\', '/').TrimStart('/');
            if (n.StartsWith("work:", StringComparison.OrdinalIgnoreCase)) n = n.Substring(5).TrimStart('/');
            string own = Path.GetFileName(Folder) + "/";
            var all = Listed();
            // the list, or (new since then, or past its end) the disk
            string Is(string p) => all.FirstOrDefault(f => f.Equals(p, StringComparison.OrdinalIgnoreCase)) ??
                                   (Safe(p) && (AgentTools.TextExts.Contains(Path.GetExtension(p)) || WebBuild.IsWeb(p)) && !p.Split('/').SkipLast(1).Any(SkipDir) && File.Exists(Full(p)) ? p : null);
            string hit = Is(n) ?? (n.StartsWith(own, StringComparison.OrdinalIgnoreCase) ? Is(n.Substring(own.Length)) : null);
            if (hit != null) return hit;
            if (n.Contains('/')) return null;
            var same = all.Where(f => Path.GetFileName(f).Equals(n, StringComparison.OrdinalIgnoreCase)).ToList();
            if (same.Count == 1) return same[0];
            if (same.Count > 1) why = "there are " + same.Count + " files with that name (" + string.Join(", ", same.Take(4)) + "): give the path";
            return null;
        }

        /// <summary>
        /// True when the answer changes files of this folder, or the user named the folder in this very question. A new program or plugin made
        /// while an older question's folder is still set has files of the same name (MainForm.cs, StdAfx.h) but its own project: not for here.
        /// </summary>
        public static bool IsFor(IReadOnlyCollection<(string name, string code)> files, bool namedNow) =>
            Active && files.Count > 0 && (namedNow || files.Any(f => Find(f.name, out _) != null) && !files.Any(OtherProject));

        private static bool OtherProject((string name, string code) f)
        {
            if (f.name.EndsWith(".csproj", StringComparison.OrdinalIgnoreCase)) return Find(f.name, out _) == null && Listed().Any(x => x.EndsWith(".cs", StringComparison.OrdinalIgnoreCase));
            if (!Path.GetFileName(f.name.Replace('\\', '/')).Equals("CMakeLists.txt", StringComparison.OrdinalIgnoreCase) || EngineBuild.PluginName(f.code) is not string plugin) return false;
            return Find(f.name, out _) is not string rel || EngineBuild.PluginName(ReadText(Full(rel), out _)) != plugin;
        }

        public sealed class Change
        {
            public string Rel, Full;
            public string Before;              // \n line ends; null = a new file
            public string After;               // \n line ends
            public bool Crlf;
            public Encoding Encoding;
            public List<string> Lost = new();  // functions / classes the old file had and the new one hasn't
            public int LinesBefore => Before == null ? 0 : Before.TrimEnd('\n').Split('\n').Length;
            public int LinesAfter => After.TrimEnd('\n').Split('\n').Length;
            /// <summary>"Forms/MainForm.cs (120 -> 131 lines)" + what is gone.</summary>
            public string Describe() => Rel + (Before == null ? " (new, " + LinesAfter + " lines)" : " (" + LinesBefore + " -> " + LinesAfter + " lines)") +
                                        (Lost.Count > 0 ? " NO LONGER HAS: " + string.Join(", ", Lost.Take(8)) + (Lost.Count > 8 ? "..." : "") : "");
        }

        /// <summary>
        /// What saving the answer's files would do. Files that stay the same are left out. problems: reasons not to save (nothing is written
        /// when there is one). written: files this run already saved, so their new time isn't someone else's change.
        /// </summary>
        public static List<Change> Plan(IEnumerable<(string name, string code)> files, List<string> problems)
        {
            var list = new List<Change>();
            if (!Active) { problems.Add("no work folder is set"); return list; }
            foreach (var (name, code) in files)
            {
                string rel = Find(name, out string why);
                if (why != null) { problems.Add(name + ": " + why); continue; }
                bool isNew = rel == null;
                if (isNew)
                {
                    rel = (name ?? "").Trim().Replace('\\', '/').TrimStart('/');
                    string own = Path.GetFileName(Folder) + "/";
                    if (rel.StartsWith(own, StringComparison.OrdinalIgnoreCase) && !Directory.Exists(Full(own))) rel = rel.Substring(own.Length);
                    if (Regex.IsMatch(rel, @"^unnamed\d", RegexOptions.IgnoreCase)) { problems.Add("a code block has no file name on its first line"); continue; }
                    if (!Safe(rel)) { problems.Add(name + ": that isn't a path inside the work folder"); continue; }
                    if (!AgentTools.TextExts.Contains(Path.GetExtension(rel)) && !WebBuild.IsWeb(rel) || Path.GetExtension(rel).ToLowerInvariant() is ".bat" or ".cmd" or ".ps1" or ".sh" or ".targets" or ".props" or ".vcxproj")
                    { problems.Add(rel + ": the agent doesn't make new files of this kind"); continue; }
                    if (rel.Split('/').SkipLast(1).Any(SkipDir)) { problems.Add(rel + ": that is a build or tool folder"); continue; }
                }
                string full = Path.GetFullPath(Full(rel));
                if (!Inside(Folder, full) || ThroughLink(full)) { problems.Add(name + ": that isn't inside the work folder"); continue; }
                string old = null;
                Encoding enc = new UTF8Encoding(false);
                if (!isNew)
                {
                    old = ReadText(full, out enc);
                    if (old == null) { problems.Add(rel + ": can't be read"); continue; }
                    if (_stamps.TryGetValue(rel, out var t) && File.GetLastWriteTimeUtc(full) != t) { problems.Add(rel + ": it was changed by another program since the agent read it. Ask again, so it reads the new version"); continue; }
                }
                else if (File.Exists(full)) { problems.Add(rel + ": a file of that name is there, but it isn't a text file the agent knows"); continue; }
                string before = old?.Replace("\r\n", "\n"), after = TakeHeadOff(rel, (code ?? "").Replace("\r\n", "\n"), before);
                after = before != null && !before.EndsWith("\n") ? after.TrimEnd('\n') : after.TrimEnd('\n') + "\n";
                list.RemoveAll(c => c.Rel.Equals(rel, StringComparison.OrdinalIgnoreCase));   // the later copy counts, also when that one changes nothing
                if (before != null && (before == after || before.TrimEnd() == after.TrimEnd())) continue;
                list.Add(new Change
                {
                    Rel = rel, Full = full, Before = before, After = after, Encoding = enc,
                    Crlf = old != null ? old.Contains("\r\n") : NewFilesCrlf(),
                    Lost = before == null ? new List<string>() : Lost(rel, before, after),
                });
            }
            return list;
        }

        private static bool NewFilesCrlf()
        {
            foreach (var f in Listed().Take(5)) if (ReadText(Full(f), out _) is string t && t.Contains('\n')) return t.Contains("\r\n");
            return OperatingSystem.IsWindows();
        }

        /// <summary>The name line the agent put on top goes off again, unless the user's file has one itself.</summary>
        private static string TakeHeadOff(string rel, string code, string before)
        {
            code = code.TrimStart('\n');
            int nl = code.IndexOf('\n');
            string first = nl < 0 ? code : code.Substring(0, nl);
            var m = HeadRx.Match(first);
            if (!m.Success || !Path.GetFileName(m.Groups["name"].Value.Replace('\\', '/')).Equals(Path.GetFileName(rel), StringComparison.OrdinalIgnoreCase)) return code;
            string rest = nl < 0 ? "" : code.Substring(nl + 1);
            string own = before?.TrimStart('\n').Split('\n')[0].TrimEnd() ?? "";
            if (HeadRx.Match(own) is { Success: true } o && Path.GetFileName(o.Groups["name"].Value.Replace('\\', '/')).Equals(Path.GetFileName(rel), StringComparison.OrdinalIgnoreCase))
                return rest.TrimStart('\n').Split('\n')[0].Trim() == own.Trim() ? rest.TrimStart('\n') : own + "\n" + rest;      // the user's own name line stays as it was
            // a blank line the agent left under its name line goes too
            return before != null && !before.StartsWith("\n") ? rest.TrimStart('\n') : rest;
        }

        private static bool Safe(string rel) =>
            !string.IsNullOrWhiteSpace(rel) && !Path.IsPathRooted(rel) && !rel.Contains(':') &&
            rel.Split('/').All(p => p.Length > 0 && p != "." && p != ".." && p.IndexOfAny(Path.GetInvalidFileNameChars()) < 0);

        private static bool ThroughLink(string full)
        {
            try
            {
                for (string d = full; d != null && d.Length > Folder.Length; d = Path.GetDirectoryName(d))
                    if ((File.Exists(d) || Directory.Exists(d)) && (File.GetAttributes(d) & FileAttributes.ReparsePoint) != 0) return true;
                return false;
            }
            catch { return true; }
        }

        private static readonly Regex CSharpMethod = new(@"^[ \t]*(?:\[[^\]\n]*\][ \t]*)*(?:(?:public|private|protected|internal|static|async|override|virtual|sealed|abstract|partial|extern|unsafe|new)[ \t]+)+[^=;{}()\n]*?\b([A-Za-z_]\w*)[ \t]*(?:<[^>()\n]*>)?[ \t]*\(", RegexOptions.Multiline);
        private static readonly Regex TypeRx = new(@"^[ \t]*(?:[\w\[\]]+[ \t]+)*?(?:class|struct|enum|interface|record)[ \t]+(?:class[ \t]+|struct[ \t]+)?([A-Za-z_]\w*)[^;\n]*$", RegexOptions.Multiline);
        private static readonly Regex LuaFunction = new(@"^[ \t]*(?:local[ \t]+)?function[ \t]+([\w.:]+)|^[ \t]*([\w.:]+)[ \t]*=[ \t]*function\b", RegexOptions.Multiline);

        /// <summary>The functions and classes a file defines (by name).</summary>
        public static HashSet<string> Names(string rel, string code)
        {
            var set = new HashSet<string>(StringComparer.Ordinal);
            string plain = Regex.Replace(code ?? "", @"^[ \t]*(//|--(?!\[\[)).*$", "", RegexOptions.Multiline);
            void Add(Regex rx) { foreach (Match m in rx.Matches(plain)) set.Add(m.Groups[1].Success ? m.Groups[1].Value : m.Groups[2].Value); }
            switch (CodeLang.OfFiles(new[] { rel }))
            {
                case Lang.CSharp: Add(CSharpMethod); Add(TypeRx); break;
                case Lang.Lua: Add(LuaFunction); break;
                case Lang.Web: set.UnionWith(WebBuild.Names(plain)); break;
                default: set.UnionWith(ReviewTools.Definitions(plain)); if (Regex.IsMatch(rel, @"\.(h|hpp|hxx|inl|c|cc|cpp|cxx)$", RegexOptions.IgnoreCase)) Add(TypeRx); break;
            }
            return set;
        }

        private static List<string> Lost(string rel, string before, string after)
        {
            var now = Names(rel, after);
            var lost = Names(rel, before).Where(n => !now.Contains(n)).ToList();
            int b = before.Split('\n').Count(l => l.Trim().Length > 0), a = after.Split('\n').Count(l => l.Trim().Length > 0);
            if (lost.Count == 0 && b >= 20 && a * 10 < b * 6) lost.Add((b - a) + " lines");
            return lost;
        }

        /// <summary>
        /// What to tell the agent about its answer before it is used (once per answer), or null: files it never read, parts left out,
        /// functions that are gone, edits that don't fit.
        /// </summary>
        public static string Check(string answer, Func<string, List<(string name, string code)>> filesOf)
        {
            if (!Active) return null;
            var problems = new List<string>();
            string text = Finish(answer, problems);
            var files = filesOf(text);
            if (files.Count == 0 && problems.Count == 0) return null;
            if (problems.Count == 0 && !IsFor(files, NamedNow)) return null;   // files for somewhere else
            foreach (var (name, code) in files)
                if (Find(name, out _) is string rel && !_seen.Contains(rel)) problems.Add(rel + ": you never read this file, so its old code would be lost. Read it first (read_file \"work:" + rel + "\")");
            var plan = Plan(files, problems);
            foreach (var c in plan)
            {
                var old = (c.Before ?? "").Split('\n').Select(l => l.Trim()).ToHashSet();
                string left = c.After.Split('\n').FirstOrDefault(l => LeftOutRx.IsMatch(l) && !old.Contains(l.Trim()));
                if (left != null) problems.Add(c.Rel + ": \"" + left.Trim() + "\" stands for code you left out. That code would be DELETED. Write it all");
                else if (c.Lost.Count > 0) problems.Add(c.Rel + ": the old file had " + string.Join(", ", c.Lost.Take(10)) + " and yours hasn't");
            }
            if (problems.Count == 0) return null;
            return "Before your files are saved over the user's:\n- " + string.Join("\n- ", problems.Distinct()) +
                   "\nSend each of THESE files again, whole and right (not the other ones). If something was removed because the user asked for that, answer only NO CHANGE.";
        }

        /// <summary>The first answer and the files sent again after Check: the later copy of a file counts.</summary>
        public static string Combine(string first, string again, Func<string, List<(string name, string code)>> filesOf)
        {
            string a = Finish(first), b = Finish(again);
            string Id(string name) => (Active ? Find(name, out _) : null) ?? name.Replace('\\', '/');      // (no work folder: new files, by their name)
            var redone = filesOf(b).Select(f => Id(f.name)).ToHashSet(StringComparer.OrdinalIgnoreCase);
            // the first copy of a file that was sent again goes out
            a = FenceRx.Replace(a, m =>
            {
                var h = HeadRx.Match(m.Groups[1].Value.TrimStart('\n').Split('\n')[0]);
                return h.Success && redone.Contains(Id(h.Groups["name"].Value)) ? "" : m.Value;
            });
            return a.TrimEnd() + "\n\n" + b;
        }

        /// <summary>The lines that differ, like a diff (- old, + new, two lines around them). changed: how many lines that are.</summary>
        public static string Diff(string before, string after, out int changed)
        {
            var a = (before ?? "").TrimEnd('\n').Split('\n');
            var b = (after ?? "").TrimEnd('\n').Split('\n');
            if (string.IsNullOrEmpty(before)) a = Array.Empty<string>();
            int top = 0, ea = a.Length, eb = b.Length;
            while (top < ea && top < eb && a[top] == b[top]) top++;
            while (ea > top && eb > top && a[ea - 1] == b[eb - 1]) { ea--; eb--; }
            int n = ea - top, m = eb - top;
            var ops = new List<(char op, string line)>();
            for (int i = 0; i < top; i++) ops.Add((' ', a[i]));
            if ((long)n * m <= 4_000_000)
            {
                var len = new int[n + 1, m + 1];   // longest common lines from i, j on
                for (int i = n - 1; i >= 0; i--)
                    for (int j = m - 1; j >= 0; j--)
                        len[i, j] = a[top + i] == b[top + j] ? len[i + 1, j + 1] + 1 : Math.Max(len[i + 1, j], len[i, j + 1]);
                int x = 0, y = 0;
                while (x < n || y < m)
                    if (x < n && y < m && a[top + x] == b[top + y]) { ops.Add((' ', a[top + x])); x++; y++; }
                    else if (y >= m || x < n && len[x + 1, y] >= len[x, y + 1]) ops.Add(('-', a[top + x++]));
                    else ops.Add(('+', b[top + y++]));
            }
            else
            {
                for (int i = top; i < ea; i++) ops.Add(('-', a[i]));
                for (int j = top; j < eb; j++) ops.Add(('+', b[j]));
            }
            for (int i = ea; i < a.Length; i++) ops.Add((' ', a[i]));
            changed = ops.Count(o => o.op != ' ');
            var sb = new StringBuilder();
            bool gap = false;
            for (int i = 0; i < ops.Count; i++)
            {
                bool near = false;
                for (int k = Math.Max(0, i - 2); k <= Math.Min(ops.Count - 1, i + 2) && !near; k++) near = ops[k].op != ' ';
                if (near) { if (gap && sb.Length > 0) sb.Append("...\n"); sb.Append(ops[i].op).Append(' ').Append(ops[i].line).Append('\n'); gap = false; }
                else gap = true;
            }
            return sb.ToString();
        }

        /// <summary>
        /// Why a review's version of a changed file is not used, or null: it added functions / classes, or changed far more than the change it
        /// had to review (seen 2026-12-23: "add AttributesToSkip = 0" came back from the review with a Cancel button).
        /// </summary>
        public static string Overreach(string rel, string onDisk, string draft, string reviewed)
        {
            if (string.IsNullOrEmpty(onDisk)) return null;   // a new file: the review may do more
            var had = Names(rel, draft);
            var extra = Names(rel, reviewed).Where(x => !had.Contains(x)).ToList();
            if (extra.Count > 0) return "it added " + string.Join(", ", extra.Take(6));
            Diff(onDisk, draft, out int asked);
            Diff(draft, reviewed, out int more);
            return more > Math.Max(12, asked * 2) ? "it changed " + more + " more lines, for a change of " + asked : null;
        }

        // ---------------------------------------------------------
        //  saving
        // ---------------------------------------------------------
        /// <summary>One save (with the fix rounds after it): where the old files are, and which files are new.</summary>
        public sealed class SaveRecord
        {
            public string Folder, BackupFolder;
            public Dictionary<string, bool> Files = new(StringComparer.OrdinalIgnoreCase);   // relative path -> true: it was new
        }
        public static SaveRecord Last { get; private set; }

        /// <summary>Starts a save: the files written until the next Begin belong together, for the backup and for Undo.</summary>
        public static SaveRecord Begin(string backupRoot) =>
            new() { Folder = Folder, BackupFolder = Path.Combine(backupRoot, Path.GetFileName(Folder) + "-" + DateTime.Now.ToString("yyyyMMdd-HHmmss")) };

        /// <summary>
        /// Writes the changes. The old version of each file is copied to the backup folder first (once per save: fix rounds keep the original).
        /// write: an own way to write a file (one that is open in a tab), true when it did it. Returns what went wrong.
        /// </summary>
        public static List<string> Save(SaveRecord rec, IEnumerable<Change> changes, Func<Change, string, bool> write = null)
        {
            var errors = new List<string>();
            foreach (var c in changes)
            {
                try
                {
                    if (!rec.Files.ContainsKey(c.Rel))
                    {
                        if (c.Before != null)
                        {
                            string to = Path.Combine(rec.BackupFolder, c.Rel.Replace('/', Path.DirectorySeparatorChar));
                            Directory.CreateDirectory(Path.GetDirectoryName(to));
                            File.Copy(c.Full, to, true);
                        }
                        rec.Files[c.Rel] = c.Before == null;
                    }
                    string text = c.Crlf ? c.After.Replace("\n", "\r\n") : c.After;
                    if (write == null || !write(c, text))
                    {
                        Directory.CreateDirectory(Path.GetDirectoryName(c.Full));
                        File.WriteAllText(c.Full, text, c.Encoding);
                    }
                    Saw(c.Rel);
                    Last = rec;
                }
                catch (Exception ex) { errors.Add(c.Rel + ": " + ex.Message); }
            }
            return errors;
        }

        /// <summary>Puts the files of the last save back as they were. New files go to the backup folder. Returns what was done, or null when there is nothing.</summary>
        public static List<string> Undo()
        {
            if (Last == null) return null;
            var done = new List<string>();
            foreach (var (rel, wasNew) in Last.Files)
            {
                string part = rel.Replace('/', Path.DirectorySeparatorChar), full = Path.Combine(Last.Folder, part), old = Path.Combine(Last.BackupFolder, part);
                try
                {
                    if (wasNew)
                    {
                        if (!File.Exists(full)) continue;
                        string to = Path.Combine(Last.BackupFolder, "new files", part);
                        Directory.CreateDirectory(Path.GetDirectoryName(to));
                        File.Move(full, to, true);
                        done.Add(rel + " (was new: moved to the backup folder)");
                    }
                    else
                    {
                        // the agent's version is kept too, so undoing can itself be undone by hand
                        string to = Path.Combine(Last.BackupFolder, "undone", part);
                        Directory.CreateDirectory(Path.GetDirectoryName(to));
                        if (File.Exists(full)) File.Copy(full, to, true);
                        File.Copy(old, full, true);
                        done.Add(rel);
                    }
                }
                catch (Exception ex) { done.Add(rel + ": NOT undone: " + ex.Message); }
            }
            _stamps.Clear();
            _seen.Clear();
            _list = default;
            Last = null;
            return done;
        }

        // ---------------------------------------------------------
        //  text as it is on disk
        // ---------------------------------------------------------
        /// <summary>The file's text and the encoding to write it back in: UTF-8 with or without BOM, UTF-16, or the old one-byte kind.</summary>
        internal static string ReadText(string path, out Encoding enc)
        {
            enc = new UTF8Encoding(false);
            byte[] b;
            try { b = File.ReadAllBytes(path); } catch { return null; }
            if (b.Length >= 3 && b[0] == 0xEF && b[1] == 0xBB && b[2] == 0xBF) { enc = new UTF8Encoding(true); return enc.GetString(b, 3, b.Length - 3); }
            if (b.Length >= 2 && b[0] == 0xFF && b[1] == 0xFE) { enc = new UnicodeEncoding(false, true); return enc.GetString(b, 2, b.Length - 2); }
            if (b.Length >= 2 && b[0] == 0xFE && b[1] == 0xFF) { enc = new UnicodeEncoding(true, true); return enc.GetString(b, 2, b.Length - 2); }
            try { return new UTF8Encoding(false, true).GetString(b); }
            catch (DecoderFallbackException) { enc = Encoding.Latin1; return enc.GetString(b); }
        }
    }
}
