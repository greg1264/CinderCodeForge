// CinderCode Forge - Copyright (C) 2026 Gform
// SPDX-License-Identifier: GPL-3.0-or-later. Additional terms (keep the credit, mark changes): see NOTICE.md

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace CppSnippetPad
{
    /// <summary>
    /// Build &amp; fix (2.11): builds an answer's editor plugin with the engine's REAL build (the CMake + MSBuild setup the user
    /// already has in solutions\win64), reads the real compiler errors and gives them back to the model to fix.
    /// Everything about the build comes from the engine's own CMakeCache.txt: the cmake.exe it was made with, the build
    /// folder, the Visual Studio generator. Nothing is guessed.
    ///
    ///   configure (only when the plugin folder is new: BuildSandbox.cmake GLOBs EditorSimple* folders at configure time)
    ///     "cmake.exe" "&lt;build folder&gt;"
    ///   build just that plugin (and whatever it depends on, which is normally up to date)
    ///     "cmake.exe" --build "&lt;build folder&gt;" --config Profile --target EditorSimpleX -- /m /nologo /v:minimal
    /// </summary>
    internal static class EngineBuild
    {
        // ---------------------------------------------------------
        //  settings (%AppData%\CppSnippetPad\build-*.txt)
        // ---------------------------------------------------------
        private static string SettingsDir =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "CppSnippetPad");
        private static string Read(string name)
        {
            try { string f = Path.Combine(SettingsDir, name); return File.Exists(f) ? File.ReadAllText(f).Trim() : null; }
            catch { return null; }
        }
        private static void Write(string name, string value)
        {
            try { Directory.CreateDirectory(SettingsDir); File.WriteAllText(Path.Combine(SettingsDir, name), value ?? ""); }
            catch { /* not important */ }
        }

        /// <summary>The "Build &amp; fix" box under the answer.</summary>
        public static bool Enabled
        {
            get => Read("build-fix.txt") == "on";
            set => Write("build-fix.txt", value ? "on" : "off");
        }

        /// <summary>Debug / Profile / Release (the engine's CMAKE_CONFIGURATION_TYPES). Profile is what Sandbox is usually run from.</summary>
        public static string Config
        {
            get { string v = Read("build-config.txt"); return string.IsNullOrWhiteSpace(v) ? "Profile" : v; }
            set => Write("build-config.txt", value);
        }

        /// <summary>How many times the model may fix and rebuild.</summary>
        public static int MaxRounds
        {
            get => int.TryParse(Read("build-rounds.txt"), out int n) ? Math.Clamp(n, 1, 10) : 4;
            set => Write("build-rounds.txt", Math.Clamp(value, 1, 10).ToString());
        }

        public static string BackupRoot => Path.Combine(SettingsDir, "build-backups");

        // ---------------------------------------------------------
        //  finding the engine's build setup
        // ---------------------------------------------------------
        public sealed class Setup
        {
            public string EngineRoot;   // D:\CRYENGINE_Source-5.7.1broken
            public string BuildDir;     // ...\solutions\win64
            public string CMakeExe;     // ...\Tools\CMake\Win32\bin\cmake.exe (CMAKE_COMMAND)
            public string Generator;    // Visual Studio 16 2019
            public string[] Configs = Array.Empty<string>();
            public override string ToString() => BuildDir + " (" + Generator + ", cmake " + CMakeExe + ")";
        }

        /// <summary>
        /// The engine's build folder: the newest CMakeCache.txt under &lt;engine&gt;\solutions*\* whose CMAKE_HOME_DIRECTORY is
        /// this engine. Null (with why) when there is none.
        /// </summary>
        public static Setup Find(string engineRoot, out string why) => Find(engineRoot, engineRoot, out why);

        /// <summary>
        /// The build folder of a CMake tree: the newest CMakeCache.txt under &lt;root&gt;\solutions*\* whose CMAKE_HOME_DIRECTORY is
        /// homeDir. Engine: root = home = the engine folder. Game project: root = the project folder, home = its Code folder.
        /// </summary>
        public static Setup Find(string engineRoot, string homeDir, out string why)
        {
            why = null;
            if (string.IsNullOrWhiteSpace(engineRoot) || !Directory.Exists(engineRoot))
            {
                why = "the engine folder isn't set (AI > Folders > Project folders: Real engine)";
                return null;
            }
            var caches = new List<string>();
            try
            {
                foreach (var sol in Directory.GetDirectories(engineRoot, "solutions*"))
                    foreach (var sub in Directory.GetDirectories(sol))
                    {
                        string c = Path.Combine(sub, "CMakeCache.txt");
                        if (File.Exists(c)) caches.Add(c);
                    }
            }
            catch (Exception ex) { why = "couldn't look in " + engineRoot + ": " + ex.Message; return null; }

            foreach (var cache in caches.OrderByDescending(File.GetLastWriteTimeUtc))
            {
                var s = ParseCache(File.ReadAllText(cache));
                if (s.CMakeExe == null || s.HomeDir == null) continue;
                if (!SamePath(s.HomeDir, homeDir)) continue;
                string exe = s.CMakeExe.Replace('/', Path.DirectorySeparatorChar);
                if (!File.Exists(exe)) { why = "the engine's cmake.exe isn't there any more: " + exe; continue; }
                return new Setup
                {
                    EngineRoot = engineRoot,
                    BuildDir = Path.GetDirectoryName(cache),
                    CMakeExe = exe,
                    Generator = s.Generator ?? "?",
                    Configs = (s.Configs ?? "").Split(';', StringSplitOptions.RemoveEmptyEntries),
                };
            }
            why ??= caches.Count == 0
                ? "no CMakeCache.txt in " + engineRoot + "\\solutions*\\ (make the engine solution once with cmake-gui)"
                : "no CMakeCache.txt there belongs to " + homeDir;
            return null;
        }

        public sealed class CacheValues { public string CMakeExe, HomeDir, Generator, Configs; }

        /// <summary>The few CMakeCache.txt lines the build needs.</summary>
        public static CacheValues ParseCache(string text)
        {
            string Get(string key)
            {
                var m = Regex.Match(text ?? "", @"^" + Regex.Escape(key) + @":[A-Z]+=(.*)$", RegexOptions.Multiline);
                return m.Success ? m.Groups[1].Value.Trim() : null;
            }
            return new CacheValues
            {
                CMakeExe = Get("CMAKE_COMMAND"),
                HomeDir = Get("CMAKE_HOME_DIRECTORY"),
                Generator = Get("CMAKE_GENERATOR"),
                Configs = Get("CMAKE_CONFIGURATION_TYPES"),
            };
        }

        private static bool SamePath(string a, string b)
        {
            static string N(string p) => p.Replace('\\', '/').TrimEnd('/').ToLowerInvariant();
            return N(a) == N(b);
        }

        /// <summary>The plugin's CMake target name: CryEditorPlugin(EditorSimpleX ...) in its CMakeLists.txt.</summary>
        public static string PluginName(string cmakeLists)
        {
            var m = Regex.Match(cmakeLists ?? "", @"\bCryEditorPlugin\s*\(\s*([A-Za-z_]\w*)");
            return m.Success ? m.Groups[1].Value : null;
        }

        /// <summary>The plugin's folder in the engine (where BuildSandbox.cmake finds it).</summary>
        public static string PluginFolder(Setup s, string name) => Path.Combine(s.EngineRoot, "Code", "Sandbox", "Plugins", name);

        /// <summary>CMake has never seen this plugin folder: configure first (the EditorSimple* GLOB runs only then).</summary>
        public static bool NeedsConfigure(Setup s, string name) =>
            !File.Exists(Path.Combine(s.BuildDir, "Code", "Sandbox", "Plugins", name, name + ".vcxproj"));

        // ---------------------------------------------------------
        //  game components (the game project: Code\Components, target Game)
        // ---------------------------------------------------------
        /// <summary>The answer is a game component (Schematyc entity component), not an editor plugin.</summary>
        public static bool IsComponent(IEnumerable<string> codes) =>
            codes.Any(c => c != null && (c.Contains("SCHEMATYC_MAKE_ENV_COMPONENT") || Regex.IsMatch(c, @":\s*public\s+IEntityComponent\b")));

        /// <summary>The game project's CMake target (its CMakeLists project, "Game" in the launcher's template).</summary>
        public const string GameTarget = "Game";

        /// <summary>
        /// Adds "Components/X.cpp" / ".h" lines that aren't listed yet to the game's CMakeLists.txt, inside the
        /// add_sources("Components_uber.cpp" ...) block (else the first block with SOURCE_GROUP "Components"), before its ")".
        /// Returns the new text, the same text when everything is listed, or null when there is no such block.
        /// </summary>
        public static string AddToGameCMake(string cmake, IEnumerable<string> relPaths, out List<string> added)
        {
            added = new List<string>();
            string text = cmake ?? "";
            var missing = relPaths.Select(r => r.Replace('\\', '/')).Distinct(StringComparer.OrdinalIgnoreCase)
                .Where(r => !Regex.IsMatch(text, "\"" + Regex.Escape(r) + "\"", RegexOptions.IgnoreCase)).ToList();
            if (missing.Count == 0) return text;

            var block = Regex.Match(text, @"add_sources\(\s*""Components_uber\.cpp""[^)]*\)", RegexOptions.IgnoreCase);
            if (!block.Success)
                block = Regex.Match(text, @"add_sources\(\s*""[^""]*""[^)]*SOURCE_GROUP\s+""Components""[^)]*\)", RegexOptions.IgnoreCase);
            if (!block.Success) return null;

            int close = block.Index + block.Length - 1;                     // the ")"
            int lineStart = text.LastIndexOf('\n', close - 1) + 1;          // start of the ")" line
            // copy the indent of the block's last file line
            var lastItem = Regex.Matches(block.Value, @"^([ \t]*)""[^""]+""", RegexOptions.Multiline).Cast<Match>().LastOrDefault();
            string indent = lastItem != null ? lastItem.Groups[1].Value : "\t\t";
            string nl = text.Contains("\r\n") ? "\r\n" : "\n";
            var sb = new StringBuilder();
            foreach (var r in missing.OrderBy(r => r.EndsWith(".h", StringComparison.OrdinalIgnoreCase) ? 1 : 0))
            {
                sb.Append(indent).Append('"').Append(r).Append('"').Append(nl);
                added.Add(r);
            }
            return text.Substring(0, lineStart) + sb + text.Substring(lineStart);
        }

        /// <summary>
        /// Writes files into a folder that holds other code too (the game's Components): only a file being replaced is
        /// copied to the backup first. Returns the backup folder, or null when nothing was replaced.
        /// </summary>
        public static string WriteFilesInto(string folder, IEnumerable<(string name, string code)> files, string backupName)
        {
            string saved = null;
            Directory.CreateDirectory(folder);
            foreach (var (name, code) in files)
            {
                string fileName = FileName(name);
                if (fileName.Length == 0 || fileName.Contains("..")) continue;
                string path = Path.Combine(folder, fileName);
                if (backupName != null && File.Exists(path))
                {
                    saved ??= Path.Combine(BackupRoot, backupName + "-" + DateTime.Now.ToString("yyyyMMdd-HHmmss"));
                    Directory.CreateDirectory(saved);
                    if (!File.Exists(Path.Combine(saved, fileName))) File.Copy(path, Path.Combine(saved, fileName));
                }
                File.WriteAllText(path, (code ?? "").Replace("\r\n", "\n").Replace("\n", "\r\n"), new UTF8Encoding(false));
            }
            return saved;
        }

        // ---------------------------------------------------------
        //  writing the files (with a backup of what was there)
        // ---------------------------------------------------------
        /// <summary>
        /// Writes the files into the plugin folder. The first time in a run, a folder that already has files is MOVED to
        /// %AppData%\CppSnippetPad\build-backups\&lt;name&gt;-&lt;time&gt; first (never next to it: BuildSandbox.cmake would GLOB a
        /// "EditorSimpleX.bak" folder as another plugin). Returns the backup folder or null.
        /// </summary>
        public static string WriteFiles(string folder, IEnumerable<(string name, string code)> files, bool backup)
        {
            string saved = null;
            if (backup && Directory.Exists(folder) && Directory.EnumerateFileSystemEntries(folder).Any())
            {
                saved = Path.Combine(BackupRoot, Path.GetFileName(folder.TrimEnd('\\', '/')) + "-" + DateTime.Now.ToString("yyyyMMdd-HHmmss"));
                CopyDir(folder, saved);
                // the old files are safe in the backup: empty the folder so no stale file of the old plugin is built with the new one
                foreach (var f in Directory.GetFiles(folder)) File.Delete(f);
                foreach (var d in Directory.GetDirectories(folder)) Directory.Delete(d, true);
            }
            Directory.CreateDirectory(folder);
            foreach (var (name, code) in files)
            {
                string rel = name.Replace('/', Path.DirectorySeparatorChar);
                if (Path.IsPathRooted(rel) || rel.Contains("..")) continue;   // never outside the plugin folder
                string path = Path.Combine(folder, rel);
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                File.WriteAllText(path, (code ?? "").Replace("\r\n", "\n").Replace("\n", "\r\n"), new UTF8Encoding(false));
            }
            return saved;
        }

        private static void CopyDir(string from, string to)
        {
            Directory.CreateDirectory(to);
            foreach (var f in Directory.GetFiles(from)) File.Copy(f, Path.Combine(to, Path.GetFileName(f)), true);
            foreach (var d in Directory.GetDirectories(from)) CopyDir(d, Path.Combine(to, Path.GetFileName(d)));
        }

        // ---------------------------------------------------------
        //  running cmake / msbuild
        // ---------------------------------------------------------
        public sealed class RunResult
        {
            public int ExitCode;
            public string Output = "";
            public TimeSpan Time;
            public bool Ok => ExitCode == 0;
        }

        /// <summary>Runs a program, streams every output line (stdout + stderr) through line, returns all of it.</summary>
        public static async Task<RunResult> RunAsync(string exe, string args, string workDir, Action<string> line, CancellationToken ct)
        {
            var psi = new ProcessStartInfo(exe, args)
            {
                WorkingDirectory = workDir,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true,
            };
            psi.Environment["MSBUILDDISABLENODEREUSE"] = "1";   // no msbuild nodes left running after the build
            var sb = new StringBuilder();
            var sw = Stopwatch.StartNew();
            using var p = new Process { StartInfo = psi, EnableRaisingEvents = true };
            void OnLine(string l)
            {
                if (l == null) return;
                lock (sb) sb.Append(l).Append('\n');
                line?.Invoke(l);
            }
            p.OutputDataReceived += (s, e) => OnLine(e.Data);
            p.ErrorDataReceived += (s, e) => OnLine(e.Data);
            p.Start();
            p.BeginOutputReadLine();
            p.BeginErrorReadLine();
            using (ct.Register(() => { try { if (!p.HasExited) p.Kill(entireProcessTree: true); } catch { } }))
                await p.WaitForExitAsync(ct).ContinueWith(_ => { }, TaskScheduler.Default);
            try { p.WaitForExit(); } catch { }   // flush the last output lines
            ct.ThrowIfCancellationRequested();
            lock (sb) return new RunResult { ExitCode = p.ExitCode, Output = sb.ToString(), Time = sw.Elapsed };
        }

        public static string ConfigureArgs(Setup s) => Quote(s.BuildDir);

        public static string BuildArgs(Setup s, string target, string config) =>
            "--build " + Quote(s.BuildDir) + " --config " + config + " --target " + target + " -- /m /nologo /v:minimal";

        private static string Quote(string p) => "\"" + p.TrimEnd('\\') + "\"";

        // ---------------------------------------------------------
        //  reading the errors
        // ---------------------------------------------------------
        public sealed class BuildError
        {
            public string File;     // full path, or null (linker / CMake)
            public int Line;
            public string Code;     // C2039, LNK2019, CMake
            public string Message;
            public string Raw;
            public override string ToString() =>
                (File != null ? FileName(File) + (Line > 0 ? "(" + Line + ")" : "") + ": " : "") +
                "error " + Code + ": " + Message;
        }

        // D:\...\MaterialPane.cpp(136): error C2039: 'takeRow': is not a member of 'QTableWidget' [D:\...\EditorSimpleMaterial.vcxproj]
        // D:\...\MaterialPane.cpp(136,12): fatal error C1083: Cannot open include file: 'QFoo': No such file or directory [...]
        private static readonly Regex CompilerRx = new(
            @"^\s*(?:\d+>)?(?<file>[A-Za-z]:[\\/][^:\r\n]+?)\((?<line>\d+)(?:,\d+)?\)\s*:\s*(?:fatal\s+)?error\s+(?<code>[A-Z]+\d+)\s*:\s*(?<msg>.+?)\s*(?:\[[^\]]+\])?\s*$",
            RegexOptions.Multiline);
        // MaterialPane.obj : error LNK2019: unresolved external symbol ... [D:\...\x.vcxproj]
        // LINK : fatal error LNK1104: cannot open file 'x.dll' [...]
        private static readonly Regex LinkerRx = new(
            @"^\s*(?:\d+>)?(?<file>[^\s:][^:\r\n]*?)\s*:\s*(?:fatal\s+)?error\s+(?<code>LNK\d+|MSB\d+|C\d+)\s*:\s*(?<msg>.+?)\s*(?:\[[^\]]+\])?\s*$",
            RegexOptions.Multiline);
        // CMake Error at Code/Sandbox/Plugins/EditorSimpleX/CMakeLists.txt:3 (add_sources):
        private static readonly Regex CMakeRx = new(@"^CMake Error(?: at (?<file>[^:\r\n]+):(?<line>\d+))?[^\r\n]*\n(?<msg>(?:[ \t]+[^\r\n]*\n?|\n(?=[ \t]))*)",
            RegexOptions.Multiline);

        /// <summary>The errors in a build's output, each once (MSBuild repeats them in its summary).</summary>
        public static List<BuildError> ParseErrors(string output)
        {
            var list = new List<BuildError>();
            var seen = new HashSet<string>();
            string text = (output ?? "").Replace("\r\n", "\n");
            void Add(BuildError e)
            {
                string key = (e.File ?? "") + "|" + e.Line + "|" + e.Code + "|" + e.Message;
                if (seen.Add(key)) list.Add(e);
            }
            foreach (Match m in CompilerRx.Matches(text))
                Add(new BuildError { File = m.Groups["file"].Value.Trim(), Line = int.Parse(m.Groups["line"].Value), Code = m.Groups["code"].Value, Message = m.Groups["msg"].Value.Trim(), Raw = m.Value.Trim() });
            foreach (Match m in LinkerRx.Matches(text))
            {
                if (CompilerRx.IsMatch(m.Value)) continue;
                string f = m.Groups["file"].Value.Trim();
                Add(new BuildError { File = f.Equals("LINK", StringComparison.OrdinalIgnoreCase) ? null : f, Code = m.Groups["code"].Value, Message = m.Groups["msg"].Value.Trim(), Raw = m.Value.Trim() });
            }
            foreach (Match m in CMakeRx.Matches(text))
            {
                string msg = Regex.Replace(m.Groups["msg"].Value, @"\s+", " ").Trim();
                Add(new BuildError
                {
                    File = m.Groups["file"].Success ? m.Groups["file"].Value.Trim() : null,
                    Line = m.Groups["line"].Success ? int.Parse(m.Groups["line"].Value) : 0,
                    Code = "CMake",
                    Message = msg.Length > 0 ? msg : m.Value.Trim(),
                    Raw = m.Value.Trim(),
                });
            }
            return list;
        }

        /// <summary>The file name of a Windows or Unix path (Path.GetFileName only splits at this OS's separator).</summary>
        public static string FileName(string path)
        {
            string p = (path ?? "").TrimEnd('\\', '/');
            int i = p.LastIndexOfAny(new[] { '\\', '/' });
            return i >= 0 ? p.Substring(i + 1) : p;
        }

        /// <summary>
        /// The build couldn't write the plugin's .dll (LNK1104 on a .dll): Sandbox is running and has it loaded. Not a code
        /// mistake, so the AI isn't asked to fix it.
        /// </summary>
        public static bool DllLocked(IEnumerable<BuildError> errors) =>
            errors.Any(e => e.Code == "LNK1104" && Regex.IsMatch(e.Message ?? "", @"\.dll'?", RegexOptions.IgnoreCase));

        /// <summary>The prompt for one fix round: the real errors, the source lines they point at, then the files.</summary>
        public static string FixPrompt(int round, int maxRounds, string plugin, string config, List<BuildError> errors,
                                       IReadOnlyList<(string name, string code)> files, string realMethods, Lang lang = Lang.Cpp,
                                       IReadOnlyCollection<BuildError> stuck = null)
        {
            var sb = new StringBuilder();
            sb.Append("BUILD FIX ROUND ").Append(round).Append(" of ").Append(maxRounds).Append(".\n");
            if (lang == Lang.Web)
                sb.Append("The web page ").Append(plugin).Append(" was opened in a REAL browser (Edge / Chromium), which pressed keys and clicked for a few seconds. These are the browser's own errors, not guesses. [a <- b] is the way there: a was called by b.\n\n");
            else sb.Append(lang == Lang.CSharp ? "The REAL build (dotnet build, " : "The REAL engine build (CMake + MSBuild, Visual Studio 2019, ").Append(config)
              .Append(lang == Lang.CSharp ? ") of the C# program " : ") of the editor plugin ")
              .Append(plugin).Append(" failed. These are the compiler's own error lines, not guesses:\n\n");
            foreach (var e in errors.Take(40))
            {
                sb.Append("- ").Append(e).Append('\n');
                // the line it points at, from our files
                if (e.File != null && e.Line > 0)
                {
                    var f = files.FirstOrDefault(x => string.Equals(FileName(x.name), FileName(e.File), StringComparison.OrdinalIgnoreCase));
                    if (f.code != null)
                    {
                        var lines = f.code.Replace("\r\n", "\n").Split('\n');
                        if (e.Line - 1 < lines.Length) sb.Append("    line ").Append(e.Line).Append(": ").Append(lines[e.Line - 1].Trim()).Append('\n');
                    }
                }
            }
            if (errors.Count > 40) sb.Append("(").Append(errors.Count - 40).Append(" more errors not shown: fix these first)\n");
            if (lang == Lang.Web)
                sb.Append("\nFix the CAUSE. \"undefined\" mostly means something is used before it was made: look at the order in constructors and at the way in [ ]. Look for the same mistake in the other files too: " +
                          "the browser stops at the first one. Don't hide an error with ?. or try / catch, don't take features out, and don't change anything else.\n");
            else sb.Append("\nFix the code so these errors go away. Fix the CAUSE (a wrong name, a missing ").Append(lang == Lang.CSharp ? "using or package" : "#include").Append(", a wrong type, a missing " +
                      "definition); don't delete features to hide an error, and don't change anything else.\n");
            if (lang == Lang.CSharp)
                sb.Append("A type or method the compiler doesn't know: find the real one (code_library, knowledge, then github_search with language \"C#\"), don't guess again.\n");
            if (stuck != null && stuck.Count > 0)
            {
                sb.Append("\nYOUR LAST FIX DIDN'T SOLVE THESE, so what you believe about them is probably wrong:\n");
                foreach (var e in stuck.Take(8)) sb.Append("- ").Append(e).Append('\n');
                sb.Append("Before you write anything: github_search the public API name in them (language \"").Append(CodeLang.Name(lang))
                  .Append("\"; never the user's own names) and see how real code uses it. Then try something DIFFERENT from last time.\n");
            }
            sb.Append("Send EVERY file you change, complete: ").Append(CodeLang.BlockRule(lang)).Append(". After the code, one short line per error saying what you changed.\n");
            if (!string.IsNullOrWhiteSpace(realMethods))
                sb.Append("\nThe REAL members of the classes in these errors (from the engine and Qt headers):\n").Append(realMethods.Trim()).Append('\n');
            sb.Append("\nThe files as they are now (line numbers in the errors count from each file's first line):\n");
            foreach (var (name, code) in files)
                sb.Append("\n```").Append(CodeLang.Fence(name, lang)).Append('\n')
                  .Append(ReviewTools.NameOf(code) == null && lang == Lang.Web ? (name.EndsWith(".css") ? "/* " + name + " */" : name.EndsWith("js") ? "// " + name : "<!-- " + name + " -->") + "\n" : "")
                  .Append(ReviewTools.NameOf(code) == null && lang == Lang.CSharp ? (name.EndsWith(".cs", StringComparison.OrdinalIgnoreCase) ? "// " + name : "<!-- " + name + " -->") + "\n" : "")
                  .Append(code.TrimEnd()).Append("\n```\n");
            return sb.ToString();
        }

        /// <summary>
        /// The errors a fix didn't solve: the same code + message in the same file as in the build before (the line may have moved).
        /// When none is the same but there are as many as before or more, all of them: the fixes aren't getting anywhere.
        /// </summary>
        public static List<BuildError> Stuck(IReadOnlyCollection<BuildError> before, IReadOnlyCollection<BuildError> now)
        {
            if (before == null || before.Count == 0) return new List<BuildError>();
            static string Key(BuildError e) => (e.File == null ? "" : FileName(e.File)) + "|" + e.Code + "|" + Regex.Replace(e.Message ?? "", @"\s+", " ").Trim();
            var old = before.Select(Key).ToHashSet(StringComparer.OrdinalIgnoreCase);
            var same = now.Where(e => old.Contains(Key(e))).ToList();
            return same.Count > 0 || now.Count < before.Count ? same : now.ToList();
        }

        /// <summary>Class names an error is about: "'takeRow': is not a member of 'QTableWidget'" -> QTableWidget.</summary>
        public static List<string> ClassesInErrors(IEnumerable<BuildError> errors)
        {
            var names = new List<string>();
            foreach (var e in errors)
                foreach (Match m in Regex.Matches(e.Message ?? "", @"(?:not a member of|of class|class|struct)\s+'(?:[\w:]+::)?([A-Za-z_]\w*)'"))
                    if (!names.Contains(m.Groups[1].Value)) names.Add(m.Groups[1].Value);
            return names;
        }
    }
}
