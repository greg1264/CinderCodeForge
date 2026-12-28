// CinderCode Forge - Copyright (C) 2026 Gform
// SPDX-License-Identifier: GPL-3.0-or-later. Additional terms (keep the credit, mark changes): see NOTICE.md

using System.Text.RegularExpressions;

namespace CppSnippetPad
{
    /// <summary>
    /// Things the model can make the app DO, by writing action lines in its answer (outside the code blocks):
    ///   FOLDER: game/Components      where the files go (already used by "save")
    ///   SAVE FILES                   save every code block into FOLDER
    ///   MAKE FOLDER: Assets/Icons    make a folder inside FOLDER
    ///   OPEN FILE: LightComponent.h  open a saved file in a new editor tab
    ///   ADD TO CMAKE                 add the saved .h/.cpp to CMakeLists.txt
    /// The app carries them out on its own after the answer (it still asks before replacing an existing file).
    /// </summary>
    public sealed class SkillActions
    {
        public bool SaveFiles;
        public bool AddToCMake;
        public List<string> MakeFolders = new();
        public List<string> OpenFiles = new();
        public bool Any => SaveFiles || AddToCMake || MakeFolders.Count > 0 || OpenFiles.Count > 0;
    }

    public static class Skills
    {
        // a line like  SAVE FILES  /  **MAKE FOLDER:** `Icons`  /  - OPEN FILE: X.h
        private const string Lead = @"^[ \t>*_`\-]*";
        private const string Trail = @"[ \t*_`.]*$";
        private static readonly Regex SaveRx = new(Lead + @"SAVE[ \t]+(?:ALL[ \t]+)?FILES?" + Trail, RegexOptions.Multiline | RegexOptions.IgnoreCase);
        private static readonly Regex CMakeRx = new(Lead + @"ADD[ \t]+(?:THEM[ \t]+|FILES[ \t]+)?TO[ \t]+CMAKE(?:LISTS(?:\.txt)?)?" + Trail, RegexOptions.Multiline | RegexOptions.IgnoreCase);
        private static readonly Regex MakeFolderRx = new(Lead + @"(?:MAKE|CREATE)[ \t]+FOLDER[ \t*_`]*:[ \t*_`]*([A-Za-z0-9_][A-Za-z0-9_\-./\\ ]*?)" + Trail, RegexOptions.Multiline | RegexOptions.IgnoreCase);
        private static readonly Regex OpenFileRx = new(Lead + @"OPEN[ \t]+FILE[ \t*_`]*:[ \t*_`]*([A-Za-z0-9_][A-Za-z0-9_\-./\\]*\.[A-Za-z0-9]+)" + Trail, RegexOptions.Multiline | RegexOptions.IgnoreCase);

        /// <summary>The action lines in the answer's text OUTSIDE the code (pass the answer with its code blanked out).</summary>
        public static SkillActions Parse(string proseOnly)
        {
            var a = new SkillActions();
            string t = proseOnly ?? "";
            a.SaveFiles = SaveRx.IsMatch(t);
            a.AddToCMake = CMakeRx.IsMatch(t);
            foreach (Match m in MakeFolderRx.Matches(t))
            {
                string f = m.Groups[1].Value.Trim().Replace('\\', '/').Trim('/');
                if (f.Length > 0 && !a.MakeFolders.Contains(f, StringComparer.OrdinalIgnoreCase)) a.MakeFolders.Add(f);
            }
            foreach (Match m in OpenFileRx.Matches(t))
            {
                string f = m.Groups[1].Value.Trim().Replace('\\', '/');
                if (!a.OpenFiles.Contains(f, StringComparer.OrdinalIgnoreCase)) a.OpenFiles.Add(f);
            }
            return a;
        }

        /// <summary>Removes action lines the model put inside a code block (they'd break the file).</summary>
        public static string StripActionLines(string code)
        {
            code = SaveRx.Replace(code ?? "", "");
            code = CMakeRx.Replace(code, "");
            code = MakeFolderRx.Replace(code, "");
            return OpenFileRx.Replace(code, "");
        }

        /// <summary>True when the question is about making / saving files, so the model gets the action list.</summary>
        /// <summary>
        /// The question asks for files to be made (then the ACTIONS guide is sent). Not for questions that only ask to explain
        /// something: "build errors explain" or "why does this component crash" have no files to save.
        /// </summary>
        public static bool QuestionWantsFiles(string question) =>
            Regex.IsMatch(question ?? "", @"\b(make|create|save|folder|folders|file|files|new|generate|build|write|plugin|component)\b", RegexOptions.IgnoreCase)
            && !IsExplainOnly(question);

        /// <summary>
        /// The question only asks to explain (errors, warnings, a picture, why / what does ...) and asks for nothing to be made.
        /// "explain this error and write the fix" is not explain-only.
        /// </summary>
        public static bool IsExplainOnly(string question) =>
            Regex.IsMatch(question ?? "", @"\b(errors?|warnings?|explain|explains|why|meaning|mean|means|what does|what is|what's|whats|screen ?shot|picture|pic|image)\b", RegexOptions.IgnoreCase)
            && !Regex.IsMatch(question ?? "", @"\b(make|create|save|generate|write|new|add|rewrite|fix it|fix this|fix them)\b", RegexOptions.IgnoreCase);

        /// <summary>The question is about build errors / warnings (an error code, or the words error / warning).</summary>
        public static bool IsErrorQuestion(string question) =>
            Regex.IsMatch(question ?? "", @"\b(errors?|warnings?|C\d{4}|LNK\d{4}|MSB\d{4}|CS\d{4})\b", RegexOptions.IgnoreCase);

        public const string Guide =
            "ACTIONS: the app does these for you. Write each on its own line, OUTSIDE the code blocks:\n" +
            "FOLDER: <name>  = where the files go (game/Components for components, EditorSimpleName for editor plugins). First line of the answer.\n" +
            "SAVE FILES  = save every code block of this answer into FOLDER. Write it when I ask you to make, create or save files.\n" +
            "MAKE FOLDER: <sub/folder>  = make an extra folder inside FOLDER (only if a file needs it).\n" +
            "OPEN FILE: <Name.ext>  = open a saved file in a new editor tab.\n" +
            "ADD TO CMAKE  = add the saved .h/.cpp files to CMakeLists.txt (game components; editor plugins have their own CMakeLists.txt).\n" +
            "Never write a path outside FOLDER.";
    }
}
