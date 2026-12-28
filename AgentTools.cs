// CinderCode Forge - Copyright (C) 2026 Gform
// SPDX-License-Identifier: GPL-3.0-or-later. Additional terms (keep the credit, mark changes): see NOTICE.md

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace CppSnippetPad
{
    /// <summary>
    /// The Agent's tools (read only for now). They only look inside the folders set in CinderCode
    /// (AI > Folders: engine Code folder, game Code folder, editor plugins folder, real code folders, code library)
    /// plus your open tabs and attached files. Every result is capped so the context doesn't fill up,
    /// and its FIRST LINE is a short summary (shown in the AI tab as the step line).
    /// </summary>
    internal static class AgentTools
    {
        public const int MaxResultChars = 6000;     // one tool result
        private const int MaxEntryChars = 20000;    // one library entry: whole, instead of three overlapping reads (2026-12-25: "the library entry is cut at line 256")
        private const int DefaultReadLines = 200, MaxReadLines = 400;

        /// <summary>Extra files the agent may read (open tabs, attachments), set by the AI tab before each run.</summary>
        public static Func<IEnumerable<string>> ExtraFiles = () => Array.Empty<string>();

        // ---------------------------------------------------------
        //  the folders it may look in
        // ---------------------------------------------------------
        public sealed class Root
        {
            public string Label, Path;
        }

        /// <summary>The folders the agent can see, each with a short label (engine, game, plugins, library, ref1...).</summary>
        public static List<Root> Roots()
        {
            var list = new List<Root>();
            void Add(string label, string path)
            {
                if (string.IsNullOrWhiteSpace(path)) return;
                try
                {
                    path = System.IO.Path.GetFullPath(path.Trim().TrimEnd('\\', '/'));
                    if (!Directory.Exists(path)) return;
                    if (list.Any(r => string.Equals(r.Path, path, StringComparison.OrdinalIgnoreCase))) return;
                    list.Add(new Root { Label = label, Path = path });
                }
                catch { /* a bad path is just left out */ }
            }
            Add(WorkFolder.Label, WorkFolder.Folder);            // the folder the user asked it to work in
            Add("named", WorkFolder.ReadOnlyFolder);             // one he only pointed at
            // Real project set (AI > Folders > Project folders): read ONLY the real engine and game (+ the code library).
            // The WHOLE folders are read (engine top folder with Code, Tools, SDKs...; game project folder with Code, Assets...).
            // engine-cmake and assets are labels for places inside them (searching "all" doesn't read them twice).
            if (SaveTargets.HasRealProject)
            {
                string realEngine = SaveTargets.RealEngine;
                if (!string.IsNullOrWhiteSpace(realEngine))
                {
                    Add("engine", realEngine.Trim());
                    Add("engine-cmake", System.IO.Path.Combine(realEngine.Trim(), "Tools", "CMake"));
                }
                Add("game", SaveTargets.RealGameCode);
                Add("assets", GameAssetsFolder(SaveTargets.RealGameCode));
                Add("library", CodeLibrary.Folder);
                Add("csharp", DotnetBuild.ProjectsFolder);   // the C# programs Build & fix made: "change FolderSizes" must find them
                return list;
            }

            string eng = ApiIndex.EngineCodeFolder;
            // the whole engine (the folder above Code, when it's an engine top folder with Tools\CMake), else just Code
            string engTop = null;
            try
            {
                if (!string.IsNullOrEmpty(eng))
                {
                    string up = Directory.GetParent(eng.TrimEnd('\\', '/'))?.FullName;
                    if (up != null && Directory.Exists(System.IO.Path.Combine(up, "Tools", "CMake"))) engTop = up;
                }
            }
            catch { }
            Add("engine", engTop ?? eng);
            // the engine's CMake modules (BuildSandbox.cmake, CryEditorPlugin...) live next to Code, in Tools\CMake.
            // The engine the user BUILDS comes first: the one the editor plugins save place is in.
            string built = BuiltEngineRoot();
            if (built != null) Add("engine-cmake", System.IO.Path.Combine(built, "Tools", "CMake"));
            else
            {
                try
                {
                    if (!string.IsNullOrEmpty(eng))
                    {
                        string parent = Directory.GetParent(eng.TrimEnd('\\', '/'))?.FullName;
                        if (parent != null) Add("engine-cmake", System.IO.Path.Combine(parent, "Tools", "CMake"));
                    }
                }
                catch { }
            }
            Add("game", SaveTargets.GameCode);
            Add("assets", GameAssetsFolder(SaveTargets.ReadGameCode));
            Add("plugins", SaveTargets.EditorPlugins);
            int n = 1;
            foreach (var entry in EngineRef.Folders) Add("ref" + n++, EngineRef.PathOf(entry));
            Add("library", CodeLibrary.Folder);
            Add("csharp", DotnetBuild.ProjectsFolder);
            return list;
        }

        /// <summary>
        /// The game's Assets folder (materials .mtl, characters .cdf, levels...), found from the game Code folder:
        /// Code\Assets, or the Assets folder next to Code (blocky\Code -> blocky\Assets). Null when there isn't one.
        /// The agent only READS it.
        /// </summary>
        public static string GameAssetsFolder(string gameCode)
        {
            if (string.IsNullOrWhiteSpace(gameCode)) return null;
            try
            {
                string code = System.IO.Path.GetFullPath(gameCode.Trim().TrimEnd('\\', '/'));
                string inside = System.IO.Path.Combine(code, "Assets");
                if (Directory.Exists(inside)) return inside;
                string parent = Directory.GetParent(code)?.FullName;
                if (parent == null) return null;
                string beside = System.IO.Path.Combine(parent, "Assets");
                return Directory.Exists(beside) ? beside : null;
            }
            catch { return null; }
        }

        /// <summary>
        /// The engine the user builds: the folder above the editor plugins save place that has Tools\CMake
        /// (e.g. D:\Engine\Code\Sandbox\Plugins -> D:\Engine). Null when the save place isn't set or isn't inside one.
        /// </summary>
        public static string BuiltEngineRoot()
        {
            try
            {
                string real = SaveTargets.RealEngine;
                if (!string.IsNullOrWhiteSpace(real) && Directory.Exists(System.IO.Path.Combine(real.Trim(), "Tools", "CMake")))
                    return System.IO.Path.GetFullPath(real.Trim());
                string p = SaveTargets.EditorPlugins;
                if (string.IsNullOrWhiteSpace(p)) return null;
                var dir = new DirectoryInfo(p.Trim().TrimEnd('\\', '/'));
                for (int i = 0; i < 6 && dir != null; i++, dir = dir.Parent)
                    if (Directory.Exists(System.IO.Path.Combine(dir.FullName, "Tools", "CMake"))) return dir.FullName;
            }
            catch { }
            return null;
        }

        public static string RootsText()
        {
            var roots = Roots();
            if (roots.Count == 0) return "(no folders set yet: AI > Folders in CinderCode)";
            var sb = new StringBuilder();
            foreach (var r in roots) sb.Append("- ").Append(r.Label).Append(": ").Append(r.Path).Append(r.Label == "csharp" ? " (C# programs and web pages made with CinderCode, one folder each)" : r.Label == WorkFolder.Label ? " (THE WORK FOLDER: you may change files here)" : r.Label == "named" ? " (the user pointed at it: read only)" : "").Append('\n');
            var extra = ExtraFiles().Where(f => !string.IsNullOrEmpty(f)).Distinct(StringComparer.OrdinalIgnoreCase).Take(20).ToList();
            if (extra.Count > 0) sb.Append("- open tabs / attached files: ").Append(string.Join(", ", extra)).Append('\n');
            return sb.ToString();
        }

        private static bool IsAllowed(string fullPath)
        {
            if (string.IsNullOrEmpty(fullPath)) return false;
            foreach (var r in Roots())
                if (fullPath.Equals(r.Path, StringComparison.OrdinalIgnoreCase) ||
                    fullPath.StartsWith(r.Path + "\\", StringComparison.OrdinalIgnoreCase) ||
                    fullPath.StartsWith(r.Path + "/", StringComparison.OrdinalIgnoreCase))
                    return true;
            return ExtraFiles().Any(f => !string.IsNullOrEmpty(f) && string.Equals(System.IO.Path.GetFullPath(f), fullPath, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// A path the model gave: absolute, "label:relative" (engine:Code/CryEngine/CryCommon/CryCore/Platform/platform.h),
        /// or relative (tried under each folder). Null + why when it isn't one of the allowed places.
        /// </summary>
        private static string Resolve(string given, bool wantDir, out string why)
        {
            why = null;
            given = (given ?? "").Trim().Trim('"', '\'', '`');
            if (given.Length == 0) { why = "no path given"; return null; }
            var roots = Roots();
            try
            {
                int colon = given.IndexOf(':');
                if (colon > 1)   // "engine:..." (C:\ has the colon at 1)
                {
                    string label = given.Substring(0, colon);
                    var r = roots.FirstOrDefault(x => x.Label.Equals(label, StringComparison.OrdinalIgnoreCase));
                    if (r != null)
                    {
                        string rest = given.Substring(colon + 1).TrimStart('\\', '/');
                        string p = System.IO.Path.GetFullPath(System.IO.Path.Combine(r.Path, rest));
                        if (IsAllowed(p) && (wantDir ? Directory.Exists(p) : File.Exists(p))) return p;
                    }
                }
                if (System.IO.Path.IsPathRooted(given))
                {
                    string p = System.IO.Path.GetFullPath(given);
                    if (!IsAllowed(p)) { why = "outside the folders set in CinderCode (AI > Folders)"; return null; }
                    if (wantDir ? Directory.Exists(p) : File.Exists(p)) return p;
                    why = (wantDir ? "folder" : "file") + " not found";
                    return null;
                }
                foreach (var r in roots)
                {
                    string p = System.IO.Path.GetFullPath(System.IO.Path.Combine(r.Path, given));
                    if (IsAllowed(p) && (wantDir ? Directory.Exists(p) : File.Exists(p))) return p;
                }
                if (!wantDir)
                    foreach (var f in ExtraFiles())
                        if (!string.IsNullOrEmpty(f) && File.Exists(f) &&
                            (f.EndsWith("\\" + given, StringComparison.OrdinalIgnoreCase) || System.IO.Path.GetFileName(f).Equals(given, StringComparison.OrdinalIgnoreCase)))
                            return System.IO.Path.GetFullPath(f);
            }
            catch (Exception ex) { why = ex.Message; return null; }
            why = (wantDir ? "folder" : "file") + " not found in the allowed folders (use find_files to look for it)";
            return null;
        }

        /// <summary>A short way to show a path: label:relative when it's inside one of the folders.</summary>
        internal static string Short(string fullPath)
        {
            foreach (var r in Roots().OrderByDescending(x => x.Path.Length))
                if (fullPath.Equals(r.Path, StringComparison.OrdinalIgnoreCase)) return r.Label + ":";
                else if (fullPath.StartsWith(r.Path + "\\", StringComparison.OrdinalIgnoreCase))
                    return r.Label + ":" + fullPath.Substring(r.Path.Length + 1).Replace('\\', '/');
            return fullPath;
        }

        // ---------------------------------------------------------
        //  file lists: from the folder's file index (FileIndex.cs); walked by hand only while there's no index yet
        // ---------------------------------------------------------
        /// <summary>No folder is skipped (the user's choice: SDKs, bin, solutions... are all read). Kept for the walk without an index.</summary>
        internal static readonly HashSet<string> SkipDirs = new(StringComparer.OrdinalIgnoreCase);
        /// <summary>bin / obj of the C# programs made here: copies the build wrote, not the user's code.</summary>
        internal static bool IsBuildOutput(string dir) =>
            System.IO.Path.GetFileName(dir) is string n && (n.Equals("bin", StringComparison.OrdinalIgnoreCase) || n.Equals("obj", StringComparison.OrdinalIgnoreCase)) &&
            WorkFolder.Contains(dir) ||
            System.IO.Path.GetFileName(dir) is string m && (m.Equals("bin", StringComparison.OrdinalIgnoreCase) || m.Equals("obj", StringComparison.OrdinalIgnoreCase)) &&
            dir.Replace('\\', '/').StartsWith(DotnetBuild.ProjectsFolder.Replace('\\', '/').TrimEnd('/') + "/", StringComparison.OrdinalIgnoreCase);

        internal static readonly HashSet<string> TextExts = new(StringComparer.OrdinalIgnoreCase)
        {
            ".h", ".hpp", ".hxx", ".inl", ".c", ".cpp", ".cxx", ".cc", ".cmake", ".txt", ".cs", ".md", ".xml", ".json", ".lua", ".ini", ".cfg", ".py",
            // more code / text: boost-style .ipp/.tpp, shaders, scripts, Qt .ui/.qrc, VS project files, CRYENGINE project files
            ".ipp", ".tpp", ".inc", ".def", ".rc", ".m", ".mm", ".java", ".hlsl", ".fx", ".fxh", ".glsl", ".cfx", ".cfi", ".ext",
            ".bat", ".cmd", ".ps1", ".sh", ".yml", ".yaml", ".toml", ".natvis", ".ui", ".qrc", ".pro", ".pri", ".in",
            ".vcxproj", ".filters", ".props", ".targets", ".csproj", ".sln", ".cryproject", ".cryplugin", ".log",
            // asset text files (read from the assets folder): materials, characters, entities, layers
            ".mtl", ".cdf", ".chrparams", ".cryasset", ".ent", ".lyr",
        };
        /// <summary>
        /// A text file for search and the index. Web files count in the user's own programs and in a folder he named; not in the engine,
        /// where the SDKs hold thousands of help pages.
        /// </summary>
        internal static bool IsText(string path)
        {
            string ext = System.IO.Path.GetExtension(path);
            if (TextExts.Contains(ext)) return true;
            if (!WebBuild.IsWeb(path)) return false;
            string p = path.Replace('\\', '/');
            bool In(string folder) => !string.IsNullOrEmpty(folder) && p.StartsWith(folder.Replace('\\', '/').TrimEnd('/') + "/", StringComparison.OrdinalIgnoreCase);
            return (In(DotnetBuild.ProjectsFolder) || In(WorkFolder.Folder) || In(CodeLibrary.Folder)) && p.IndexOf("/node_modules/", StringComparison.OrdinalIgnoreCase) < 0;
        }
        private static readonly Dictionary<string, (DateTime at, List<string> files)> _fileCache = new(StringComparer.OrdinalIgnoreCase);
        private static readonly object _cacheLock = new();

        /// <summary>The agent folder that holds this one (engine holds engine-cmake, game holds assets), or null.</summary>
        internal static Root OuterOf(string path, List<Root> roots = null)
        {
            roots ??= Roots();
            string p = path.TrimEnd('\\', '/');
            return roots.Where(o => o.Label != "library" && !string.Equals(o.Path, p, StringComparison.OrdinalIgnoreCase) &&
                                    (p.StartsWith(o.Path + "\\", StringComparison.OrdinalIgnoreCase) || p.StartsWith(o.Path + "/", StringComparison.OrdinalIgnoreCase)))
                        .OrderBy(o => o.Path.Length).FirstOrDefault();
        }

        /// <summary>
        /// The file index for a folder (null while it's still being built the first time). A folder inside another agent
        /// folder uses the outer folder's index (one index, not two), so its lists must be cut to "under" (null = no cut).
        /// </summary>
        private static FileIndex IndexOf(string root, out string under)
        {
            under = null;
            var roots = Roots();
            var outer = OuterOf(root, roots);
            if (outer != null)
            {
                under = root.TrimEnd('\\', '/') + System.IO.Path.DirectorySeparatorChar;
                return FileIndexes.Get(outer.Label, outer.Path);
            }
            var r = roots.FirstOrDefault(x => string.Equals(x.Path, root, StringComparison.OrdinalIgnoreCase));
            return FileIndexes.Get(r?.Label ?? "folder", root);
        }

        private static List<string> Under(IEnumerable<string> files, string under) =>
            under == null ? files.ToList() : files.Where(f => f.StartsWith(under, StringComparison.OrdinalIgnoreCase)).ToList();

        private static List<string> FilesUnder(string root, CancellationToken ct)
        {
            var idx = IndexOf(root, out string under);
            if (idx != null) return Under(idx.TextFiles, under);
            lock (_cacheLock)
                if (_fileCache.TryGetValue(root, out var c) && (DateTime.UtcNow - c.at).TotalMinutes < 5) return c.files;
            var files = new List<string>();
            var stack = new Stack<string>();
            stack.Push(root);
            while (stack.Count > 0 && files.Count < 300000)
            {
                ct.ThrowIfCancellationRequested();
                string dir = stack.Pop();
                try
                {
                    foreach (var f in Directory.EnumerateFiles(dir))
                        if (IsText(f)) files.Add(f);
                    foreach (var d in Directory.EnumerateDirectories(dir))
                        if (!SkipDirs.Contains(System.IO.Path.GetFileName(d)) && !IsBuildOutput(d)) stack.Push(d);
                }
                catch { /* no access: skip */ }
            }
            lock (_cacheLock) _fileCache[root] = (DateTime.UtcNow, files);
            return files;
        }

        /// <summary>The folders a search covers: one label / path, or all of them.</summary>
        private static List<string> SearchRoots(string folder, out string why)
        {
            why = null;
            if (string.IsNullOrWhiteSpace(folder) || folder.Trim().Equals("all", StringComparison.OrdinalIgnoreCase))
            {
                // a folder inside another one (engine-cmake in engine, assets in game) is already read with it;
                // your own code first (small, most likely what's asked about), the big engine folder last
                var all = Roots().Where(r => r.Label != "library").ToList();
                return all.Where(r => OuterOf(r.Path, all) == null)
                              .OrderBy(r => r.Label == "engine" ? 4 : r.Label == "engine-cmake" ? 3 : r.Label.StartsWith("ref") ? 2 : r.Label == "assets" ? 1 : 0)
                              .Select(r => r.Path).ToList();
            }
            var byLabel = Roots().FirstOrDefault(r => r.Label.Equals(folder.Trim(), StringComparison.OrdinalIgnoreCase));
            if (byLabel != null) return new List<string> { byLabel.Path };
            string p = Resolve(folder, true, out why);
            return p == null ? null : new List<string> { p };
        }

        // ---------------------------------------------------------
        //  tool definitions (OpenAI-style)
        // ---------------------------------------------------------
        private static object Tool(string name, string description, object properties, params string[] required) =>
            new Dictionary<string, object>
            {
                ["type"] = "function",
                ["function"] = new Dictionary<string, object>
                {
                    ["name"] = name,
                    ["description"] = description,
                    ["parameters"] = new Dictionary<string, object>
                    {
                        ["type"] = "object",
                        ["properties"] = properties,
                        ["required"] = required,
                    },
                },
            };

        private static Dictionary<string, object> P(string type, string description) =>
            new() { ["type"] = type, ["description"] = description };

        /// <summary>The tools the model gets: the local ones, plus the public GitHub ones when they're switched on.</summary>
        public static List<object> Definitions()
        {
            var list = LocalDefinitions();
            if (GitHubCode.Enabled) list.AddRange(GitHubDefinitions());
            return list;
        }

        private static List<object> GitHubDefinitions() => new()
        {
            Tool("github_search",
                "Search PUBLIC GitHub code on the internet for real examples of a call, macro or file format you are unsure of, after the user's own " +
                "code didn't tell you. Exact text like grep, not a question and not a list of words: ONE call or name, as it stands in the code. For two things " +
                "in one file, put each in quotes: \"DockStyle.Fill\" \"DockStyle.Top\" (in that order). Send only public API names, never the user's own code or names. " +
                "Returns repo, file, license and the lines.",
                new Dictionary<string, object>
                {
                    ["query"] = P("string", "the exact code to look for, e.g. setSectionResizeMode(QHeaderView::Stretch)"),
                    ["language"] = P("string", "optional: C++, C#, Lua, CMake, XML, HLSL..., or any (default: the task's language)"),
                    ["repo"] = P("string", "optional: only this repo or owner, e.g. qt/qtbase or qt/"),
                    ["path"] = P("string", "optional: only paths with this in them, e.g. CMakeLists.txt or /widgets/"),
                    ["regex"] = P("boolean", "optional: query is a regular expression"),
                }, "query"),
            Tool("github_file",
                "Read part of one file from a public GitHub repo with line numbers (default 200 lines, max 400), e.g. around a github_search hit.",
                new Dictionary<string, object>
                {
                    ["repo"] = P("string", "owner/name, e.g. qt/qtbase"),
                    ["path"] = P("string", "the file's path in the repo exactly as github_search shows it (its URL works too)"),
                    ["branch"] = P("string", "optional: branch, tag or commit, e.g. 5.12 (default: the main branch)"),
                    ["start_line"] = P("integer", "optional: first line (default 1)"),
                    ["line_count"] = P("integer", "optional: number of lines (default 200, max 400)"),
                }, "repo", "path"),
        };

        private static List<object> LocalDefinitions() => new()
        {
            Tool("search_code",
                "Search the user's real code (text search, case-insensitive) for a word, name or phrase. Returns file:line lines. " +
                "Use this first to find where something is declared or how the user's code / the engine uses it.",
                new Dictionary<string, object>
                {
                    ["query"] = P("string", "text to find, e.g. CryEditorPlugin or REGISTER_VIEWPANE_FACTORY"),
                    ["folder"] = P("string", "optional: a folder label (engine, engine-cmake, game, plugins, ref1...), a path inside one, or all (default)"),
                    ["file_pattern"] = P("string", "optional: only file names like this, e.g. *.h or CMakeLists.txt or *.cmake"),
                    ["regex"] = P("boolean", "optional: query is a regular expression"),
                    ["max_results"] = P("integer", "optional: most lines to return (default 20, max 50)"),
                }, "query"),
            Tool("find_files",
                "Find files by name (wildcards * and ?), e.g. BuildSandbox*.cmake or *Pane.h. Returns paths.",
                new Dictionary<string, object>
                {
                    ["name_pattern"] = P("string", "file name pattern"),
                    ["folder"] = P("string", "optional: folder label or path (default all)"),
                }, "name_pattern"),
            Tool("read_file",
                "Read part of a text file with line numbers (default 200 lines, max 400). Read only the part you need: " +
                "use search_code first to find the line, then read around it. A library: entry comes whole in one read: don't read it again in parts.",
                new Dictionary<string, object>
                {
                    ["path"] = P("string", "full path, label:relative/path exactly as search_code / find_files show it (e.g. engine:Code/CryEngine/CryCommon/CryCore/Platform/platform.h), or a path relative to a folder"),
                    ["start_line"] = P("integer", "optional: first line (1-based, default 1)"),
                    ["line_count"] = P("integer", "optional: number of lines (default 200, max 400)"),
                }, "path"),
            Tool("list_folder",
                "List the files and sub folders of a folder.",
                new Dictionary<string, object>
                {
                    ["path"] = P("string", "folder label (engine, game...), full path, or label:relative/path"),
                }, "path"),
            Tool("class_api",
                "The REAL public methods and fields of an engine or game class (C++), read from the headers, with its header file. " +
                "Use this before calling a method you are not sure exists.",
                new Dictionary<string, object>
                {
                    ["name"] = P("string", "class name, e.g. IEntity, CPointLightComponent, Cry::DefaultComponents::CRigidBodyComponent"),
                }, "name"),
            Tool("guide",
                "CinderCode's CRYENGINE guide: tested rules and templates (components, editor plugins, Flow Graph, physics, CMake...). " +
                "Call with no topic to list the parts, with a part name to read it, or \"Part/Topic\" for one topic " +
                "(long parts list their topics and say which were not shown: read those by name).",
                new Dictionary<string, object>
                {
                    ["topic"] = P("string", "optional: guide part (Editor plugins, Components, CMake, Physics...) or Part/Topic, e.g. Editor plugins/Build it"),
                }),
            Tool("code_library",
                "The user's code library: tested, compiling examples. Give a short description of what you need.",
                new Dictionary<string, object>
                {
                    ["query"] = P("string", "what you need, e.g. editor plugin pane with QProcess queue"),
                }, "query"),
            Tool("knowledge",
                "The Knowledge folder: small files, one topic each: how the user's own working CRYENGINE code does it (moving, physics, rays, spawning, signals, " +
                "input, effects, AI), lessons from earlier mistakes, Qt, C++/C#/Lua/web, build errors. Search it for every topic BEFORE you write code: you get the " +
                "best file whole and the other matches as index lines. Open only the files you need, by their id. knowledge(\"index\") lists everything by folder.",
                new Dictionary<string, object>
                {
                    ["query"] = P("string", "topic words or class names (moving platform, line of sight ray, QTableWidget item), an id (cryengine/movement/MovingPlatform), or: index, index cryengine/physics"),
                }, "query"),
            Tool("ask_user",
                "Ask the user a short question and wait for the answer. Only when you can't continue without it " +
                "(a choice only they can make, or a file you can't find).",
                new Dictionary<string, object>
                {
                    ["question"] = P("string", "the question"),
                }, "question"),
        };

        // ---------------------------------------------------------
        //  running a tool
        // ---------------------------------------------------------
        /// <summary>Runs one tool (not ask_user: the runner does that). Never throws: problems come back as text.</summary>
        public static string Run(string name, string argsJson, CancellationToken ct)
        {
            Dictionary<string, JsonElement> a;
            try
            {
                a = string.IsNullOrWhiteSpace(argsJson) ? new Dictionary<string, JsonElement>()
                    : JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(argsJson) ?? new Dictionary<string, JsonElement>();
            }
            catch (Exception ex)
            {
                return "ERROR: the arguments were not valid JSON (" + ex.Message + "). Send them again as a JSON object.";
            }
            try
            {
                string result = name switch
                {
                    "search_code" => SearchCode(Str(a, "query"), Str(a, "folder"), Str(a, "file_pattern"), Bool(a, "regex"), Int(a, "max_results", 20), ct),
                    "find_files" => FindFiles(Str(a, "name_pattern"), Str(a, "folder"), ct),
                    "read_file" => ReadFile(Str(a, "path"), Int(a, "start_line", 1), Int(a, "line_count", DefaultReadLines)),
                    "list_folder" => ListFolder(Str(a, "path")),
                    "class_api" => ClassApi(Str(a, "name")),
                    "guide" => Guide(Str(a, "topic")),
                    "code_library" => Library(Str(a, "query")),
                    "knowledge" => Knowledge(Str(a, "query")),
                    "github_search" or "github_file" when !GitHubCode.Enabled => "ERROR: looking in public GitHub repos is switched off (AI > Model).",
                    "github_search" => GitHubCode.Search(Str(a, "query"), Str(a, "language"), Str(a, "repo"), Str(a, "path"), Bool(a, "regex"), MaxResultChars, ct),
                    "github_file" => GitHubCode.ReadFile(Str(a, "repo"), Str(a, "path"), Str(a, "branch"), Int(a, "start_line", 1), Int(a, "line_count", DefaultReadLines), MaxResultChars, ct),
                    _ => "ERROR: there is no tool called " + name + ".",
                };
                return name == "read_file" && (result.StartsWith("work:", StringComparison.Ordinal) || result.StartsWith("library:", StringComparison.Ordinal))
                    ? result : Cap(result);   // files to retype and library entries come whole
            }
            catch (OperationCanceledException) { throw; }
            catch (Exception ex) { return "ERROR: " + name + " failed: " + ex.Message; }
        }

        private static string Str(Dictionary<string, JsonElement> a, string k) =>
            a.TryGetValue(k, out var v) ? (v.ValueKind == JsonValueKind.String ? v.GetString() : v.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined ? null : v.ToString()) : null;

        private static int Int(Dictionary<string, JsonElement> a, string k, int def)
        {
            if (!a.TryGetValue(k, out var v)) return def;
            if (v.ValueKind == JsonValueKind.Number && v.TryGetInt32(out int n)) return n;
            if (v.ValueKind == JsonValueKind.String && int.TryParse(v.GetString(), out n)) return n;
            return def;
        }

        private static bool Bool(Dictionary<string, JsonElement> a, string k) =>
            a.TryGetValue(k, out var v) && (v.ValueKind == JsonValueKind.True ||
                                             (v.ValueKind == JsonValueKind.String && v.GetString().Equals("true", StringComparison.OrdinalIgnoreCase)));

        private static string Cap(string s)
        {
            s ??= "";
            return s.Length <= MaxResultChars ? s : s.Substring(0, MaxResultChars) + "\n[cut: result too long. Narrow the search or read fewer lines.]";
        }

        private static Regex Wildcard(string pattern) =>
            new("^" + Regex.Escape(pattern.Trim()).Replace(@"\*", ".*").Replace(@"\?", ".") + "$", RegexOptions.IgnoreCase);

        private static string SearchCode(string query, string folder, string filePattern, bool regex, int max, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(query)) return "ERROR: give a query.";
            max = Math.Clamp(max, 1, 50);
            var roots = SearchRoots(folder, out string why);
            if (roots == null) return "ERROR: folder " + folder + ": " + why;
            if (roots.Count == 0) return "ERROR: no folders are set in CinderCode (AI > Folders).";
            Regex rx = null;
            if (regex)
            {
                try { rx = new Regex(query, RegexOptions.IgnoreCase, TimeSpan.FromMilliseconds(200)); }
                catch (ArgumentException ex) { return "ERROR: bad regular expression: " + ex.Message; }
            }
            Regex namePat = string.IsNullOrWhiteSpace(filePattern) ? null : Wildcard(filePattern);
            var hits = new List<string>();
            int filesWithHits = 0, totalHits = 0;
            var sw = Stopwatch.StartNew();
            bool timedOut = false;
            int threads = Math.Max(2, Environment.ProcessorCount - 1);
            int filesRead = 0, filesTotal = 0;
            bool usedIndex = false;
            foreach (var root in roots)
            {
                var idx = IndexOf(root, out string under);
                List<string> files;
                if (idx != null)
                {
                    var inFolder = Under(idx.TextFiles, under);
                    filesTotal += inFolder.Count;
                    // only the files that have every word of the query; a regex: the words it must match (none: all files)
                    var cand = rx == null ? idx.Candidates(query) : idx.Candidates(FileIndex.RegexTerms(query));
                    if (cand != null) usedIndex = true;
                    files = cand != null ? Under(cand, under) : inFolder;
                }
                else
                {
                    files = FilesUnder(root, ct);
                    filesTotal += files.Count;
                }
                if (namePat != null) files = files.Where(f => namePat.IsMatch(System.IO.Path.GetFileName(f))).ToList();
                // every file is searched on several threads; results are kept per file so the order stays the same
                filesRead += files.Count;
                var perFile = new List<(int line, string text)>[files.Count];
                try
                {
                    Parallel.For(0, files.Count, new ParallelOptions { MaxDegreeOfParallelism = threads, CancellationToken = ct }, (i, state) =>
                    {
                        if (sw.Elapsed.TotalSeconds > 30) { timedOut = true; state.Stop(); return; }
                        perFile[i] = SearchOneFile(files[i], query, rx);
                    });
                }
                catch (OperationCanceledException) { throw; }
                catch (AggregateException ex) when (ex.InnerException is OperationCanceledException) { throw ex.InnerException; }
                for (int i = 0; i < files.Count; i++)
                {
                    var found = perFile[i];
                    if (found == null || found.Count == 0) continue;
                    filesWithHits++;
                    totalHits += found.Count;
                    foreach (var (line, text) in found)
                    {
                        if (hits.Count >= max) break;
                        hits.Add(Short(files[i]) + ":" + line + ": " + text);
                    }
                }
                if (timedOut) break;
            }
            string indexNote = usedIndex ? " [index: " + filesRead.ToString("N0") + " of " + filesTotal.ToString("N0") + " files read]" : "";
            if (totalHits == 0)
                return "0 hits for \"" + query + "\"" + (timedOut ? " (stopped after 30 s: search a smaller folder)" : "") + indexNote +
                       ". Try another word, a shorter name, or find_files.";
            var sb = new StringBuilder();
            sb.Append(totalHits).Append(" hit").Append(totalHits == 1 ? "" : "s").Append(" in ").Append(filesWithHits).Append(" file").Append(filesWithHits == 1 ? "" : "s");
            if (totalHits > hits.Count) sb.Append(", first ").Append(hits.Count).Append(" shown");
            if (timedOut) sb.Append(" (stopped after 30 s: search a smaller folder for the rest)");
            sb.Append(indexNote).Append('\n');
            foreach (var h in hits) sb.Append(h).Append('\n');
            return sb.ToString();
        }

        /// <summary>
        /// The matching lines of one file (null when none). A plain search reads the whole file and checks it once
        /// first, so files without the word cost almost nothing; lines are split only in files that have it.
        /// </summary>
        private static List<(int line, string text)> SearchOneFile(string file, string query, Regex rx)
        {
            string all;
            try
            {
                if (new FileInfo(file).Length > 2_000_000) return null;
                all = File.ReadAllText(file);
            }
            catch { return null; }
            if (rx == null && all.IndexOf(query, StringComparison.OrdinalIgnoreCase) < 0) return null;
            List<(int, string)> found = null;
            string[] lines = all.Split('\n');
            for (int i = 0; i < lines.Length; i++)
            {
                bool m;
                string ln = lines[i].TrimEnd('\r');
                try { m = rx != null ? rx.IsMatch(ln) : ln.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0; }
                catch (RegexMatchTimeoutException) { m = false; }
                if (!m) continue;
                string t = ln.Trim();
                if (t.Length > 200) t = t.Substring(0, 200) + "...";
                (found ??= new List<(int, string)>()).Add((i + 1, t));
            }
            return found;
        }

        private static string FindFiles(string pattern, string folder, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(pattern)) return "ERROR: give a name pattern.";
            if (!pattern.Contains('*') && !pattern.Contains('?')) pattern = "*" + pattern + "*";
            var roots = SearchRoots(folder, out string why);
            if (roots == null) return "ERROR: folder " + folder + ": " + why;
            var rx = Wildcard(pattern);
            var found = new List<string>();
            foreach (var root in roots)
            {
                // all file types for names (not only text): from the index, else walk the folder
                var idx = IndexOf(root, out string under);
                foreach (var f in idx != null ? Under(idx.AllFiles, under) : AllFileNames(root, ct))
                {
                    if (rx.IsMatch(System.IO.Path.GetFileName(f))) found.Add(Short(f));
                    if (found.Count >= 60) break;
                }
                if (found.Count >= 60) break;
            }
            if (found.Count == 0) return "0 files named " + pattern + ". Try a shorter pattern.";
            return found.Count + " file" + (found.Count == 1 ? "" : "s") + (found.Count >= 60 ? " (first 60)" : "") + "\n" + string.Join("\n", found);
        }

        private static IEnumerable<string> AllFileNames(string root, CancellationToken ct)
        {
            var stack = new Stack<string>();
            stack.Push(root);
            int n = 0;
            while (stack.Count > 0 && n < 300000)
            {
                ct.ThrowIfCancellationRequested();
                string dir = stack.Pop();
                string[] files = Array.Empty<string>(), dirs = Array.Empty<string>();
                try { files = Directory.GetFiles(dir); dirs = Directory.GetDirectories(dir); } catch { }
                foreach (var f in files) { n++; yield return f; }
                foreach (var d in dirs)
                    if (!SkipDirs.Contains(System.IO.Path.GetFileName(d)) && !IsBuildOutput(d)) stack.Push(d);
            }
        }

        private static string ReadFile(string path, int start, int count)
        {
            string p = Resolve(path, false, out string why);
            if (p == null) return "ERROR: " + path + ": " + why;
            // (a component is being fixed: the other components in its folder are only looked at, the big ones in parts)
            if (WorkFolder.Contains(p))
            {
                string rel = Path.GetRelativePath(WorkFolder.Folder, p).Replace('\\', '/');
                if (WorkFolder.Component == null || !WorkFolder.ReadInParts(rel) && (WorkFolder.IsComponentFile(rel) || new FileInfo(p).Length <= 24000)) return WorkFolder.ReadWhole(p, start);
            }
            if (new FileInfo(p).Length > 5_000_000) return "ERROR: " + Short(p) + " is too big to read.";
            string[] lines = File.ReadAllLines(p);
            start = Math.Max(1, start);
            bool entry = Short(p).StartsWith("library:", StringComparison.Ordinal);
            count = entry ? int.MaxValue / 2 : Math.Clamp(count, 1, MaxReadLines);
            if (start > lines.Length) return "ERROR: " + Short(p) + " has only " + lines.Length + " lines.";
            int end = Math.Min(lines.Length, start + count - 1);
            var sb = new StringBuilder();
            sb.Append(Short(p)).Append(": lines ").Append(start).Append('-').Append(end).Append(" of ").Append(lines.Length).Append('\n');
            for (int i = start; i <= end; i++)
            {
                string t = lines[i - 1];
                if (t.Length > 300) t = t.Substring(0, 300) + "...";
                sb.Append(i).Append(": ").Append(t).Append('\n');
                if (sb.Length > (entry ? MaxEntryChars : MaxResultChars) - 200)
                {
                    sb.Append("[stopped at line ").Append(i).Append(": read the rest with start_line ").Append(i + 1).Append("]\n");
                    break;
                }
            }
            return sb.ToString();
        }

        private static string ListFolder(string path)
        {
            string p = null, why = null;
            var byLabel = Roots().FirstOrDefault(r => r.Label.Equals((path ?? "").Trim(), StringComparison.OrdinalIgnoreCase));
            p = byLabel?.Path ?? Resolve(path, true, out why);
            if (p == null) return "ERROR: " + path + ": " + why;
            var dirs = Directory.GetDirectories(p).Select(System.IO.Path.GetFileName).OrderBy(x => x, StringComparer.OrdinalIgnoreCase).ToList();
            var files = Directory.GetFiles(p).Select(System.IO.Path.GetFileName).OrderBy(x => x, StringComparer.OrdinalIgnoreCase).ToList();
            var sb = new StringBuilder();
            sb.Append(Short(p)).Append(": ").Append(dirs.Count).Append(" folders, ").Append(files.Count).Append(" files\n");
            foreach (var d in dirs.Take(150)) sb.Append(d).Append("/\n");
            foreach (var f in files.Take(250)) sb.Append(f).Append('\n');
            if (dirs.Count > 150 || files.Count > 250) sb.Append("[more not shown]\n");
            return sb.ToString();
        }

        private static string ClassApi(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return "ERROR: give a class name.";
            var api = ApiIndex.Current;
            if (api == null) return "The code index isn't ready yet (" + ApiIndex.Status + "). Use search_code for \"class " + name + "\" instead.";
            var c = api.FindClass(name.Trim());
            if (c != null) return "found " + c.Full + "\n" + api.Describe(c, MaxResultChars - 100);
            string simple = name.Contains("::") ? name.Substring(name.LastIndexOf("::", StringComparison.Ordinal) + 2) : name.Trim();
            var near = api.Classes.Values.Where(k => k.Name.IndexOf(simple, StringComparison.OrdinalIgnoreCase) >= 0)
                          .Select(k => k.Full).Distinct().OrderBy(k => k.Length).Take(15).ToList();
            return "not found: " + name + (near.Count > 0 ? "\nClasses with that in their name:\n" + string.Join("\n", near)
                                                          : "\nNo class with that name in the engine or game headers. It may not exist in 5.7.");
        }

        /// <summary>A whole guide part (every topic in full) up to maxChars, for Qwen4's review rounds. Null if no such part.</summary>
        public static string GuideFull(string part, int maxChars)
        {
            var cats = CryRules.Categories();
            string cat = cats.FirstOrDefault(c => c.Equals(part, StringComparison.OrdinalIgnoreCase))
                      ?? cats.FirstOrDefault(c => c.IndexOf(part, StringComparison.OrdinalIgnoreCase) >= 0);
            if (cat == null) return null;
            var sb = new StringBuilder("## guide part " + cat + "\n");
            foreach (var t in CryRules.TopicsOf(cat))
            {
                string block = "\n### " + t.Title + "\n" + t.Body.Trim() + "\n";
                if (sb.Length + block.Length > maxChars) { sb.Append("\n(topic ").Append(t.Title).Append(" left out: too long)\n"); continue; }
                sb.Append(block);
            }
            return sb.ToString();
        }

        /// <summary>The guide part names (for picking the parts a review needs).</summary>
        public static IReadOnlyList<string> GuideParts() => CryRules.Categories();

        private static string Guide(string topic)
        {
            var cats = CryRules.Categories();
            if (string.IsNullOrWhiteSpace(topic))
            {
                var sb = new StringBuilder(cats.Count + " guide parts. Read a part with guide(\"Part\"), one topic with guide(\"Part/Topic\").\n");
                foreach (var c in cats)
                {
                    var topics = CryRules.TopicsOf(c);
                    sb.Append("- ").Append(c);
                    if (topics.Count > 0) sb.Append(": ").Append(string.Join("; ", topics.Select(t => t.Title).Take(12)));
                    sb.Append('\n');
                }
                return sb.ToString();
            }

            // "Part/Topic" (or "Part > Topic") reads one topic
            string want = topic.Trim(), topicWant = null;
            int split = want.IndexOfAny(new[] { '/', '>' });
            if (split > 0)
            {
                topicWant = want.Substring(split + 1).Trim();
                want = want.Substring(0, split).Trim();
            }
            string cat = cats.FirstOrDefault(c => c.Equals(want, StringComparison.OrdinalIgnoreCase))
                      ?? cats.FirstOrDefault(c => c.IndexOf(want, StringComparison.OrdinalIgnoreCase) >= 0 || want.IndexOf(c, StringComparison.OrdinalIgnoreCase) >= 0);
            if (cat != null)
            {
                var topics = CryRules.TopicsOf(cat);
                if (!string.IsNullOrEmpty(topicWant))
                {
                    var t = FindTopic(topics, topicWant);
                    if (t != null) return "guide topic " + cat + "/" + t.Title + "\n" + t.Body.Trim();
                    return "no topic \"" + topicWant + "\" in " + cat + ". Its topics: " + string.Join("; ", topics.Select(x => x.Title));
                }
                // the whole part when it fits; otherwise the list of topics first, then as many as fit, and the rest named
                var full = new StringBuilder();
                foreach (var t in topics) full.Append("\n### ").Append(t.Title).Append('\n').Append(t.Body.Trim()).Append('\n');
                if (full.Length < MaxResultChars - 300)
                    return "guide part " + cat + " (" + topics.Count + " topics)\n" + full;

                var sb = new StringBuilder("guide part " + cat + " (" + topics.Count + " topics, too long for one result). " +
                                           "Topics NOT shown below: read each one you need with guide(\"" + cat + "/<topic>\").\nTopics:\n");
                foreach (var t in topics)
                    sb.Append("- ").Append(t.Title).Append(string.IsNullOrWhiteSpace(t.About) ? "" : ": " + t.About.Trim()).Append('\n');
                var notShown = new List<string>();
                foreach (var t in topics)
                {
                    string block = "\n### " + t.Title + "\n" + t.Body.Trim() + "\n";
                    if (sb.Length + block.Length > MaxResultChars - 200) { notShown.Add(t.Title); continue; }
                    sb.Append(block);
                }
                if (notShown.Count > 0) sb.Append("\nNOT SHOWN (read them with guide(\"" + cat + "/<topic>\")): ").Append(string.Join("; ", notShown)).Append('\n');
                return sb.ToString();
            }
            // just a topic title, in any part
            foreach (var c in cats)
            {
                var t = FindTopic(CryRules.TopicsOf(c), topicWant ?? want);
                if (t != null) return "guide topic " + c + "/" + t.Title + "\n" + t.Body.Trim();
            }
            return "no guide part or topic called " + topic + ". Parts: " + string.Join(", ", cats);
        }

        /// <summary>A topic by title: exact, then starts-with, then contains (case ignored).</summary>
        private static CryRules.Topic FindTopic(List<CryRules.Topic> topics, string want)
        {
            if (string.IsNullOrWhiteSpace(want)) return null;
            want = want.Trim();
            return topics.FirstOrDefault(t => t.Title.Equals(want, StringComparison.OrdinalIgnoreCase))
                ?? topics.FirstOrDefault(t => t.Title.StartsWith(want, StringComparison.OrdinalIgnoreCase))
                ?? topics.FirstOrDefault(t => t.Title.IndexOf(want, StringComparison.OrdinalIgnoreCase) >= 0);
        }

        /// <summary>
        /// The Knowledge folder: "index" / "index cryengine/physics" = what is there, an id = that one file whole, anything else = a search
        /// (the best entry whole, the other matches as index lines), so the agent only gets the text it needs.
        /// </summary>
        private static string Knowledge(string query)
        {
            if (string.IsNullOrWhiteSpace(query)) return "ERROR: give class names or topic words, \"index\", or an id from the index.";
            if (KnowledgeBase.Entries.Count == 0) return "no Knowledge folder (" + KnowledgeBase.Info() + ")";
            string q = query.Trim().Trim('"');
            if (KnowledgeBase.Find(q) is { } one)
                return "Knowledge " + one.Id + " (whole file)\n# " + one.Title + (one.Status.Length > 0 ? "\n[" + one.Status + "]" : "") + "\n" + one.Body;
            bool index = q.StartsWith("index", StringComparison.OrdinalIgnoreCase) && (q.Length == 5 || " :/".Contains(q[5]));
            string page = KnowledgeBase.Index(index ? q.Substring(5).Trim(' ', ':', '/', '.') : q);
            if (page != null) return page;
            string found = index ? "" : KnowledgeBase.Lookup(q, null, deep: true);
            if (found.Length > 0) return found;
            return "no Knowledge entry matched \"" + query + "\" (nothing known against it).\n" + KnowledgeBase.Index("");
        }

        private static string Library(string query)
        {
            if (string.IsNullOrWhiteSpace(query)) return "ERROR: say what you need.";
            string found = CodeLibrary.Lookup(query, "");
            if (string.IsNullOrEmpty(found))
            {
                var titles = CodeLibrary.Entries.Select(e => e.Group + "/" + e.Title).Take(40).ToList();
                return "no library entry matched \"" + query + "\"" +
                       (titles.Count > 0 ? ". Entries (try their words):\n" + string.Join("\n", titles) : ". The library is empty.");
            }
            // entries longer than one result get cut: name their files so the rest can be read with read_file
            var root = Roots().FirstOrDefault(r => r.Label == "library");
            var paths = CodeLibrary.Entries
                .Where(e => found.Contains("### " + e.Title))
                .Select(e => root != null && e.Path.StartsWith(root.Path, StringComparison.OrdinalIgnoreCase)
                    ? "library:" + e.Path.Substring(root.Path.Length).TrimStart('\\', '/').Replace('\\', '/')
                    : e.Path)
                .ToList();
            string where = paths.Count == 0 ? "" :
                "\nFull entries (read the rest with read_file, start_line, if a result says [cut]): " + string.Join(", ", paths) + "\n";
            string text = "library entries for \"" + query + "\"" + where + "\n" + found;
            return text.Length <= MaxResultChars ? text
                : text.Substring(0, MaxResultChars - 160) + "\n[cut: read the full entry with read_file " + (paths.Count > 0 ? paths[0] : "") + " (start_line to go on)]";
        }
    }
}
