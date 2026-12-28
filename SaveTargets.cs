// CinderCode Forge - Copyright (C) 2026 Gform
// SPDX-License-Identifier: GPL-3.0-or-later. Additional terms (keep the credit, mark changes): see NOTICE.md

using System.Text.RegularExpressions;

namespace CppSnippetPad
{
    /// <summary>
    /// Where answers get saved when you ask the AI to "save" them.
    /// The AI names the folder with a first line like  FOLDER: EditorSimpleConvertDDS  (an editor plugin,
    /// saved under the Editor plugins folder) or  FOLDER: game/Components  (saved under your game Code folder).
    /// </summary>
    public static class SaveTargets
    {
        private static string SettingsDir =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "CppSnippetPad");

        private static string Read(string name)
        {
            try { string f = Path.Combine(SettingsDir, name); return File.Exists(f) ? File.ReadAllText(f).Trim() : ""; }
            catch { return ""; }
        }

        private static void Write(string name, string value)
        {
            try { Directory.CreateDirectory(SettingsDir); File.WriteAllText(Path.Combine(SettingsDir, name), value ?? ""); }
            catch { /* not important */ }
        }

        /// <summary>e.g. D:\CRYENGINE_Source-5.7.1broken\Code\Sandbox\Plugins</summary>
        public static string EditorPlugins { get => Read("save-editor-plugins.txt"); set => Write("save-editor-plugins.txt", value); }

        /// <summary>e.g. C:\Users\g\Documents\CRYENGINE Projects\svfire\Code</summary>
        public static string GameCode { get => Read("save-game-code.txt"); set => Write("save-game-code.txt", value); }

        // ---- the REAL project: read only. The AI reads these; new files never go here (they go to the save folders above). ----

        /// <summary>The engine you build, its top folder (has Code and Tools\CMake), e.g. D:\CRYENGINE_Source-5.7.1broken. Read only.</summary>
        public static string RealEngine { get => Read("real-engine.txt"); set => Write("real-engine.txt", value); }

        /// <summary>The real game project's Code folder, e.g. C:\Users\g\Documents\CRYENGINE Projects\svfire\Code. Read only.</summary>
        public static string RealGameCode { get => Read("real-game-code.txt"); set => Write("real-game-code.txt", value); }

        /// <summary>True when at least one real folder is set and exists: the agent then reads only the real project.</summary>
        public static bool HasRealProject =>
            (!string.IsNullOrWhiteSpace(RealEngine) && Directory.Exists(RealEngine)) ||
            (!string.IsNullOrWhiteSpace(RealGameCode) && Directory.Exists(RealGameCode));

        /// <summary>The game code to READ (code index, GUIDs): the real game when set, else the save folder.</summary>
        public static string ReadGameCode =>
            !string.IsNullOrWhiteSpace(RealGameCode) && Directory.Exists(RealGameCode) ? RealGameCode : GameCode;

        /// <summary>
        /// The game's C++ code folder for the code index and GUIDs: ReadGameCode, or its Code folder when ReadGameCode is the
        /// whole project folder (blocky -> blocky\Code), so Assets etc. aren't walked for headers every few seconds.
        /// </summary>
        public static string ReadGameSource
        {
            get
            {
                string g = ReadGameCode;
                if (string.IsNullOrWhiteSpace(g)) return g;
                try
                {
                    string code = Path.Combine(g.Trim(), "Code");
                    if (Directory.Exists(code)) return code;
                }
                catch { }
                return g;
            }
        }

        // "FOLDER: EditorSimpleX", also with ** or ` around it, as its own line
        private static readonly Regex FolderLine = new(
            @"^[ \t>*_`]*FOLDER[ \t*_`]*:[ \t*_`]*([A-Za-z0-9_][A-Za-z0-9_\-./\\]*)[ \t*_`]*$",
            RegexOptions.Multiline | RegexOptions.IgnoreCase);

        /// <summary>The folder name the AI gave (null if none).</summary>
        public static string FolderFromAnswer(string answer)
        {
            var m = FolderLine.Match(answer ?? "");
            return m.Success ? m.Groups[1].Value.Replace('\\', '/').Trim('/') : null;
        }

        /// <summary>Puts the right FOLDER: line in the answer (replaces the first one, or adds one at the top).</summary>
        public static string SetFolder(string answer, string folder)
        {
            answer ??= "";
            if (FolderLine.IsMatch(answer)) return FolderLine.Replace(answer, "FOLDER: " + folder, 1);
            return "FOLDER: " + folder + "\n\n" + answer;
        }

        /// <summary>Removes FOLDER: lines (in case the AI put one inside a code block).</summary>
        public static string StripFolderLines(string code) => FolderLine.Replace(code ?? "", "").TrimStart('\r', '\n');

        /// <summary>True when the question asks for the files to be saved ("... and save it").</summary>
        public static bool AsksToSave(string question) =>
            Regex.IsMatch(question ?? "", @"\bsave\b", RegexOptions.IgnoreCase);

        /// <summary>
        /// A full folder path YOU typed in the question after "to" / "into", e.g. "save the files to D:\Cryengine code\components".
        /// Quotes are optional; the path ends at the line end, a comma, or " and ... / then ...". A path to a file (Name.cpp) is not a folder.
        /// Only the question counts: a path the AI writes is never used.
        /// </summary>
        public static string PathFromQuestion(string question)
        {
            string q = question ?? "";
            int fence = q.IndexOf("```", StringComparison.Ordinal);
            if (fence >= 0) q = q.Substring(0, fence);
            var m = Regex.Match(q, @"\b(?:to|into)\s+[""']?([A-Za-z]:[\\/][^""'\r\n]*)", RegexOptions.IgnoreCase);
            if (!m.Success) return null;
            string p = m.Groups[1].Value;
            var cut = Regex.Match(p, @"\s+(?:and|then|please|so|with|using)\b|[,;]", RegexOptions.IgnoreCase);
            if (cut.Success) p = p.Substring(0, cut.Index);
            p = p.Trim().TrimEnd('.', ' ', '\\', '/').Replace('/', '\\');
            if (p.Length < 3) return p.Length == 2 ? p + "\\" : null;   // "D:" -> the drive itself
            if (Regex.IsMatch(Path.GetFileName(p), @"\.(h|hpp|cpp|c|inl|txt|cmake|md|json|xml)$", RegexOptions.IgnoreCase)) return null;
            try { return Path.GetFullPath(p); } catch { return null; }
        }

        /// <summary>
        /// Full folder for a FOLDER: name. "game" or "game/Sub" -> game Code folder; anything else -> Editor plugins folder.
        /// Returns null (with a reason) when the needed setting is missing or the name is not a plain relative path.
        /// </summary>
        public static string Resolve(string folder, out string problem)
        {
            problem = null;
            if (string.IsNullOrWhiteSpace(folder)) { problem = "the answer has no FOLDER: line"; return null; }
            var parts = folder.Split('/');
            if (parts.Any(p => p.Length == 0 || p == "." || p == ".." || p.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0))
            { problem = "\"" + folder + "\" is not a plain folder name"; return null; }

            bool game = parts[0].Equals("game", StringComparison.OrdinalIgnoreCase);
            string root = game ? GameCode : EditorPlugins;
            if (string.IsNullOrEmpty(root) || !Directory.Exists(root))
            {
                problem = (game ? "the Game code folder" : "the Editor plugins folder") + " is not set (AI > Save places...)";
                return null;
            }
            var rest = game ? parts.Skip(1) : parts;
            return Path.Combine(new[] { root }.Concat(rest).ToArray());
        }
    }
}
