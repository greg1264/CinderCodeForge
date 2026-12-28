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
    /// The language a task is about (2.28): C++ (the default, with the CRYENGINE rules), C#, Lua or web pages (JavaScript + HTML + CSS, 2.47). The agent, the quick answers,
    /// the reviews and the fix rounds all take their rules from here, so they can't disagree.
    /// </summary>
    public enum Lang { Cpp, CSharp, Lua, Web }

    internal static class CodeLang
    {
        private static readonly Regex CSharpRx = new(@"(?<![\w.])c\s?#|\bcsharp\b|\.cs\b|\.csproj\b|\bwin ?forms?\b|\bwpf\b|\bconsole app\b|\bdotnet\b|(?<!\w)\.net\b", RegexOptions.IgnoreCase);
        private static readonly Regex LuaRx = new(@"\blua\b|\.lua\b", RegexOptions.IgnoreCase);
        private static readonly Regex WebRx = new(@"\bjavascript\b|(?<![\w])js\b|\btypescript\b|\bhtml5?\b|\bcss\b|\bthree\.?js\b|\.(?:mjs|html?|css)\b|\bweb ?(?:page|site|app|game)s?\b|\b(?:browser|canvas|webgl) game\b", RegexOptions.IgnoreCase);
        // the C++ side of a mixed request: "expose this C++ function to Lua", "convert this C# to C++", a script bind
        private static readonly Regex CppRx = new(@"c\+\+|\bcpp\b|\.(?:cpp|hpp|h)\b|script ?bind|\beditor ?plugin\b|\bschematyc\b|\b(?:game|entity) component\b", RegexOptions.IgnoreCase);

        /// <summary>The language of a request. "to / in / into X" decides a mixed one, else C++ wins (it has the most rules).</summary>
        public static Lang Of(string task)
        {
            string t = task ?? "";
            bool cs = CSharpRx.IsMatch(t), lua = LuaRx.IsMatch(t), cpp = CppRx.IsMatch(t);
            bool web = WebRx.IsMatch(t);
            // "convert this C# to JavaScript"; a program that only reads or writes html stays what it is
            if (web && (cs || lua || cpp) && Regex.IsMatch(t, @"\b(?:to|into|in|as|using)\s+(?:plain\s+|a\s+)?(?:javascript|js|three\.?\s?js)\b(?![\s\S]*\b(?:to|into|in|as|using)\s+(?:c\+\+|cpp|c\s?#|csharp|lua))", RegexOptions.IgnoreCase)) return Lang.Web;
            if (!cs && !lua) return web && !cpp ? Lang.Web : Lang.Cpp;
            var target = Regex.Match(t, @"\b(?:to|into|in|as|using)\s+(?:a\s+|an\s+)?(c\+\+|cpp|c\s?#|csharp|lua)(?![\w+#])", RegexOptions.IgnoreCase | RegexOptions.RightToLeft);
            if (target.Success && (cs ? 1 : 0) + (lua ? 1 : 0) + (cpp ? 1 : 0) > 1)
            {
                string l = target.Groups[1].Value.ToLowerInvariant().Replace(" ", "");
                return l == "lua" ? (cpp ? Lang.Cpp : Lang.Lua) : l is "c++" or "cpp" ? Lang.Cpp : Lang.CSharp;
            }
            if (cpp) return Lang.Cpp;
            return cs ? Lang.CSharp : Lang.Lua;
        }

        /// <summary>The language of an answer, from its file names; null when it has no C# / Lua / C++ file.</summary>
        public static Lang? OfFiles(IEnumerable<string> names)
        {
            var ext = names.Where(n => n != null).Select(n => Path.GetExtension(n).ToLowerInvariant()).ToList();
            if (ext.Any(e => e is ".cpp" or ".h" or ".hpp" or ".inl" or ".cc" or ".cxx")) return Lang.Cpp;
            if (ext.Any(e => e is ".cs" or ".csproj")) return Lang.CSharp;
            if (ext.Contains(".lua")) return Lang.Lua;
            return ext.Any(e => e is ".html" or ".htm" or ".js" or ".mjs" or ".css" or ".jsx" or ".ts" or ".tsx") ? Lang.Web : null;
        }

        public static string Name(Lang l) => l switch { Lang.CSharp => "C#", Lang.Lua => "Lua", Lang.Web => "JavaScript", _ => "C++" };

        /// <summary>The ``` tag for a file in this language / with this name.</summary>
        public static string Fence(string fileName, Lang fallback = Lang.Cpp) => Path.GetExtension(fileName ?? "").ToLowerInvariant() switch
        {
            ".cs" => "csharp",
            ".csproj" or ".xml" or ".ent" or ".config" or ".props" => "xml",
            ".lua" => "lua",
            ".json" => "json",
            ".js" or ".mjs" or ".jsx" => "js",
            ".ts" or ".tsx" => "ts",
            ".html" or ".htm" => "html",
            ".css" => "css",
            ".cmake" => "cmake",
            ".h" or ".hpp" or ".cpp" or ".c" or ".inl" or ".cc" or ".cxx" => "cpp",
            _ when (fileName ?? "").EndsWith("CMakeLists.txt", StringComparison.OrdinalIgnoreCase) => "cmake",
            _ => fallback == Lang.CSharp ? "csharp" : fallback == Lang.Lua ? "lua" : fallback == Lang.Web ? "js" : "cpp",
        };

        /// <summary>How each file block starts, for the agent and the fix prompts.</summary>
        public static string BlockRule(Lang l) => l switch
        {
            Lang.CSharp => "each file in its own ``` block that starts with its name: ```csharp with first line // Program.cs, and ```xml with first line <!-- HiApp.csproj -->",
            Lang.Lua => "each file in its own ```lua block whose first line is -- and the file's name, e.g. -- Door.lua",
            Lang.Web => "each file in its own ``` block that starts with its path as a comment: ```html with first line <!-- index.html -->, ```js with first line // js/main.js, ```css with first line /* style.css */",
            _ => "each file in its own ```cpp block whose first line is // and the file's name, e.g. // StdAfx.h or // DemoPane.cpp (a CMakeLists.txt block starts with # CMakeLists.txt). " +
                 "Just the name: no \"FileName:\" in front",
        };

        /// <summary>The rules for C# / Lua work (empty for C++: that has the guide and the golden rules).</summary>
        public static string Rules(Lang l) => l switch
        {
            Lang.CSharp =>
                "LANGUAGE: C#. Write only C#, never C++, and leave out every CRYENGINE rule, macro and CMake file.\n" +
                "- A program is COMPLETE only with its project file. Files: Program.cs, other .cs files if needed (MainForm.cs...), and ONE .csproj.\n" +
                "- .csproj: Sdk=\"Microsoft.NET.Sdk\", TargetFramework net10.0 (console / library) or net10.0-windows with UseWindowsForms true and OutputType WinExe (WinForms). " +
                "Say <ImplicitUsings>enable</ImplicitUsings> and <Nullable>disable</Nullable> unless the user wants otherwise.\n" +
                "- .cs files in the folder are built by themselves: never list them in the .csproj. Every class you use must be in the files you give (no Form1 that isn't there, " +
                "no InitializeComponent() without the code for it).\n" +
                "- WinForms: [STAThread] on Main, ApplicationConfiguration.Initialize(), build the controls in code. Slow work goes in await Task.Run(...); touch controls only on the " +
                "window's own thread. async void only for event handlers, with try / catch inside.\n" +
                "- using / using var for files, streams, processes and fonts you make. Catch the exceptions a file or network call can really throw, and tell the user.\n" +
                "- Prefer what .NET has. A NuGet package only when the task needs one: say which and why, with its exact name and version from a real project.\n",
            Lang.Lua =>
                "LANGUAGE: Lua 5.1 (what CRYENGINE runs). Write only Lua, never C++ or C#.\n" +
                "- 5.1 only: no goto, no // integer division, no & | ~ << >> operators, no <const>, no table.unpack / table.pack (use unpack, select(\"#\", ...)), no utf8 library, " +
                "no +=, no !=, no continue. Not equal is ~=. Comments are --.\n" +
                "- local for every variable and helper function, unless the game must see it (the entity's own table).\n" +
                "- Lists start at 1. #t only for lists without holes. pairs has no fixed order. 0 and \"\" are true; only nil and false are false.\n" +
                "- obj:Method(a) passes obj as self; obj.Method(a) does not. Check for nil before you use what a call returned.\n" +
                "- CRYENGINE entity script: a global table named like the file (Door.lua -> Door = { Properties = { ... } }), then functions Door:OnInit(), Door:OnReset(), Door:OnUpdate(dt)... " +
                "Look up every engine call (self:SetPos, System.Log...) with knowledge(\"CRYENGINE Lua\") and in the engine's ScriptBind_*.cpp files with search_code: never guess one.\n" +
                "- A plain Lua script (not for the engine) uses only the standard 5.1 library.\n",
            Lang.Web =>
                "LANGUAGE: a web page: HTML, CSS and plain JavaScript that a browser runs as it is. Never C++ or C#, no CRYENGINE rule, macro or CMake file.\n" +
                "- A page is COMPLETE only with its .html file (index.html). Give EVERY file that index.html or an import names. Split it into more files only when it gets long (about 300 lines).\n" +
                "- No TypeScript, JSX, npm, bundler or server code unless the user asks. A library comes from a CDN with a fixed version: https://cdn.jsdelivr.net/npm/three@0.160.0/build/three.module.js, " +
                "named in an importmap that stands BEFORE the first module script.\n" +
                "- Modules: <script type=\"module\" src=\"./js/main.js\">, relative paths with ./ and the .js ending, and every name you import is exported by that file.\n" +
                "- ORDER in constructors: make this.group, this.mesh... BEFORE you call a method that uses them (reset(), update()). This is the most common crash.\n" +
                "- No picture, model or sound files: you can't make them and the page would ask for files that aren't there. Draw with code (shapes, canvas, CSS), make sounds with the Web Audio API after the first key or click.\n" +
                "- Animation: requestAnimationFrame with the time since the last frame, at most 0.05 s, so a slow frame doesn't throw things through walls. Never a loop that waits for something.\n" +
                "- Keys: a Set of e.code that is emptied on window blur; preventDefault for Space and the arrows. Right mouse button: preventDefault on contextmenu.\n" +
                "- A game has a start, a way to win, a way to lose and a restart, and says its controls on the page.\n" +
                "- localStorage in try / catch. Text from the user goes in with textContent, not innerHTML.\n" +
                "- CinderCode opens the page in its own window (Build & fix), so don't tell the user to start a server. Outside CinderCode a page with modules needs one: double-clicking the file isn't enough.\n",
            _ => "",
        };

        /// <summary>What the agent must look at before it writes C# / Lua (state 2 RESEARCH).</summary>
        public static string ResearchNeed(Lang l) => l switch
        {
            Lang.CSharp => "Look up a tested example first: code_library(\"C# ...\") for what this program needs (WinForms app, csproj, async, files...) and knowledge(\"C# ...\"). " +
                           "If it belongs to a C# program the user already has, read that program's files.",
            Lang.Lua => "Look up a tested example first: code_library(\"Lua ...\") and knowledge(\"CRYENGINE Lua\" or \"Lua 5.1\"). For an entity script also search_code the engine's " +
                        "ScriptBind_Entity.cpp / ScriptBind_System.cpp for each engine function you call, and look for .lua files of the user's own (find_files *.lua).",
            Lang.Web => "Look up a tested example first: code_library(\"JavaScript ...\") for what this page needs (three.js game, canvas, form...) and knowledge(\"JavaScript\"). " +
                        "If it belongs to a page the user already has, read that page's files.",
            _ => "Look up what you need with the tools.",
        };
    }
}
