// CinderCode Forge - Copyright (C) 2026 Gform
// SPDX-License-Identifier: GPL-3.0-or-later. Additional terms (keep the credit, mark changes): see NOTICE.md

using System.Text.RegularExpressions;

namespace CppSnippetPad
{
    /// <summary>
    /// The names a new component or editor plugin MUST get, worked out from the question:
    ///   "create component Light"            -> class CLightComponent, LightComponent.h/.cpp, FOLDER: game/Components
    ///   "Editor plugin DdsToTiff: ..."       -> FOLDER / CMake target EditorSimpleDdsToTiff, EditorSimpleDdsToTiff_EXPORTS
    /// The model is told the names before it answers; MainForm fixes any it still gets wrong (ApplyNameRules).
    /// </summary>
    public sealed class NamePlan
    {
        public bool IsPlugin;
        public string Base;        // Light / DdsToTiff
        public string ClassName;   // CLightComponent (components)
        public string FileBase;    // LightComponent (components)
        public string Folder;      // game/Components or EditorSimpleDdsToTiff

        public string Checklist()
        {
            if (IsPlugin)
                return $"NAMES (use exactly these): FOLDER: {Folder}. CMake target CryEditorPlugin({Folder} ...). Export macro {Folder}_EXPORTS. " +
                       $"Classes C{Base}Plugin and C{Base}Pane (files {Base}Pane.h / {Base}Pane.cpp), plugin and pane title \"Simple {Spaced(Base)}\".";
            return $"NAMES (use exactly these): class {ClassName}, files {FileBase}.h and {FileBase}.cpp, register function Register{FileBase}, " +
                   $"editor label \"{Spaced(Base)} Component\", FOLDER: {Folder}.";
        }

        private static string Spaced(string s) => Regex.Replace(s, @"(?<=[a-z0-9])(?=[A-Z])", " ");
    }

    public static class NameRules
    {
        private const string Verb = @"\b(?:create|make|write|add|build|generate|new)\b";

        // words that can sit where the name goes but are not names
        private static readonly HashSet<string> NotNames = new(StringComparer.OrdinalIgnoreCase)
        {
            "a","an","the","new","simple","basic","my","our","entity","schematyc","game","cryengine","sandbox","editor","small",
            "that","which","for","with","to","in","on","of","and","or","it","this","one","some","custom","c","cpp","code","class",
            "component","components","plugin","plugins","called","named","please","me","us","so","can","could","would","will",
            "needs","need","is","are","has","have","should","does","do","did","was","were","be","from","more","better","work","works",
            "working","settable","node","nodes","property","properties","file","files","now","still","also","too","into","so",
            // "make an engine plugin" / "a tools plugin" say WHAT kind of plugin, not its name
            "engine","tool","tools","menu","pane","window",
        };

        public static NamePlan FromQuestion(string question)
        {
            string q = question ?? "";
            // only the question itself, not code pasted into it
            int fence = q.IndexOf("```", StringComparison.Ordinal);
            if (fence >= 0) q = q.Substring(0, fence);

            // ---- editor plugin ----
            // "plugin X" / "component X": X only counts when it is said as a name - "called X", in quotes, or with a capital
            // ("the component needs nodes" must not make a component called Needs)
            string p = First(q,
                @"^\s*(?:editor\s+|sandbox\s+|engine\s+|tools?\s+)?plugin\s+(?:[""'`]([A-Za-z_]\w*)|(?-i:([A-Z]\w*)))",                     // "Editor plugin DdsToTiff: ..."
                Verb + @"[^.\n]{0,40}?\b(?:editor\s+|sandbox\s+|engine\s+|tools?\s+)?plugin\s+(?:(?:called|named)\s+[""'`]?([A-Za-z_]\w*)|[""'`]([A-Za-z_]\w*)|(?-i:([A-Z]\w*)))",   // "make an editor plugin called X"
                Verb + @"\s+(?:(?:a|an|the|new|simple)\s+)*[""'`]?([A-Za-z_]\w*(?:[ \t]+[A-Za-z_]\w*){0,2})[""'`]?\s+(?:editor\s+|sandbox\s+|engine\s+|tools?\s+)?plugin\b"); // "create a DdsToTiff plugin"
            if (p != null)
            {
                string b = Clean(p, isPlugin: true);
                if (b != null) return new NamePlan { IsPlugin = true, Base = b, Folder = "EditorSimple" + b };
            }

            // ---- component ----
            string c = First(q,
                @"^\s*component\s+(?:[""'`]([A-Za-z_]\w*)|(?-i:([A-Z]\w*)))",
                Verb + @"[^.\n]{0,40}?\bcomponent\s+(?:(?:called|named)\s+[""'`]?([A-Za-z_]\w*)|[""'`]([A-Za-z_]\w*)|(?-i:([A-Z]\w*)))",
                Verb + @"\s+(?:(?:a|an|the|new|simple)\s+)*[""'`]?([A-Za-z_]\w*(?:[ \t]+[A-Za-z_]\w*){0,2})[""'`]?\s+component\b");   // "make a gravity lift component" -> GravityLift
            if (c != null)
            {
                string b = Clean(c, isPlugin: false);
                if (b != null) return new NamePlan { Base = b, ClassName = "C" + b + "Component", FileBase = b + "Component", Folder = "game/Components" };
            }
            return null;
        }

        private static string First(string q, params string[] patterns)
        {
            foreach (var pat in patterns)
            {
                foreach (Match m in Regex.Matches(q, pat, RegexOptions.IgnoreCase | RegexOptions.Multiline))
                {
                    string v = "";
                    for (int g = 1; g < m.Groups.Count && v.Length == 0; g++) if (m.Groups[g].Success) v = m.Groups[g].Value;
                    if (v.Split(' ', '\t').Any(w => w.Length > 0 && !NotNames.Contains(w))) return v;
                }
            }
            return null;
        }

        /// <summary>LightComponent / CLight / light -> Light; EditorSimpleFoo / FooPlugin -> Foo.</summary>
        private static string Clean(string name, bool isPlugin)
        {
            // "gravity lift" -> GravityLift (words like a / new / simple dropped)
            var words = name.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries).Where(w => !NotNames.Contains(w)).ToList();
            if (words.Count == 0) return null;
            string n = string.Concat(words.Select(w => char.ToUpperInvariant(w[0]) + w.Substring(1))).Trim('_');
            if (isPlugin)
            {
                if (n.StartsWith("EditorSimple", StringComparison.OrdinalIgnoreCase)) n = n.Substring(12);
                else if (n.Length > 6 && n.StartsWith("Editor", StringComparison.Ordinal) && char.IsUpper(n[6])) n = n.Substring(6);
                if (n.Length > 6 && n.EndsWith("Plugin", StringComparison.OrdinalIgnoreCase)) n = n.Substring(0, n.Length - 6);
            }
            else
            {
                if (n.Length > 1 && n[0] == 'C' && char.IsUpper(n[1])) n = n.Substring(1);
                if (n.Length > 9 && n.EndsWith("Component", StringComparison.OrdinalIgnoreCase)) n = n.Substring(0, n.Length - 9);
            }
            n = n.Trim('_');
            if (n.Length == 0 || NotNames.Contains(n)) return null;
            return char.ToUpperInvariant(n[0]) + n.Substring(1);
        }

        /// <summary>True when code already sent with the question has this component / plugin (then it's a change, not a new one).</summary>
        public static bool AlreadyExists(NamePlan plan, string sentText)
        {
            string pat = plan.IsPlugin
                ? @"CryEditorPlugin\(\s*([A-Za-z_]\w*)"
                : @"\bclass\s+([A-Za-z_]\w*)\s+(?:final\s*)?:\s*public\s+(?:Schematyc::)?IEntityComponent\b";
            foreach (Match m in Regex.Matches(sentText ?? "", pat))
                if (string.Equals(Clean(m.Groups[1].Value, plan.IsPlugin), plan.Base, StringComparison.OrdinalIgnoreCase)) return true;
            return false;
        }

        /// <summary>Replaces a whole name (letters/digits not touching it; a following _ is allowed, for X_EXPORTS).</summary>
        public static string ReplaceName(string text, string oldName, string newName) =>
            Regex.Replace(text, @"(?<![A-Za-z0-9_])" + Regex.Escape(oldName) + @"(?![A-Za-z0-9])", newName.Replace("$", "$$"));
    }
}
