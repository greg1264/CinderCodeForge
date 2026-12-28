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
    /// Build &amp; fix for C# programs (2.28): the answer's files go into a NEW folder of their own, "dotnet build" builds them, and the
    /// real compiler errors go back to the model (EngineBuild does the same for CRYENGINE code with CMake).
    /// </summary>
    internal static class DotnetBuild
    {
        private static string SettingFile =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "CppSnippetPad", "csharp-projects.txt");

        /// <summary>Where new C# programs go (AI > Build > C# projects folder...). Default: Documents\CinderCode Projects.</summary>
        public static string ProjectsFolder
        {
            get
            {
                try { if (File.Exists(SettingFile)) { string f = File.ReadAllText(SettingFile).Trim(); if (f.Length > 0) return f; } } catch { }
                return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "CinderCode Projects");
            }
            set { try { Directory.CreateDirectory(Path.GetDirectoryName(SettingFile)); File.WriteAllText(SettingFile, value ?? ""); } catch { } }
        }

        /// <summary>dotnet.exe: Program Files\dotnet, else the PATH. Null when the .NET SDK isn't there.</summary>
        public static string FindDotnet()
        {
            string exe = OperatingSystem.IsWindows() ? "dotnet.exe" : "dotnet";
            var dirs = new List<string>();
            string pf = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
            if (!string.IsNullOrEmpty(pf)) dirs.Add(Path.Combine(pf, "dotnet"));
            dirs.AddRange((Environment.GetEnvironmentVariable("PATH") ?? "").Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries));
            foreach (var d in dirs)
                try { string f = Path.Combine(d.Trim().Trim('"'), exe); if (File.Exists(f)) return f; } catch { }
            return null;
        }

        /// <summary>The program's project file in an answer: the first .csproj (not a test project when there are two).</summary>
        public static string ProjectFile(IEnumerable<string> names)
        {
            var p = names.Where(n => n != null && n.EndsWith(".csproj", StringComparison.OrdinalIgnoreCase)).ToList();
            return p.FirstOrDefault(n => n.IndexOf("test", StringComparison.OrdinalIgnoreCase) < 0) ?? p.FirstOrDefault();
        }

        /// <summary>
        /// The C# program the agent just worked on: the last one it read a file of (csharp:FolderSizes/MainForm.cs, or a full path in the
        /// projects folder) that has a .csproj and at least one of the answer's files. Null: the answer is a new program.
        /// </summary>
        public static (string folder, string project)? Existing(IEnumerable<string> reads, string projectsFolder, IEnumerable<string> answerNames)
        {
            var names = answerNames.Select(EngineBuild.FileName).ToHashSet(StringComparer.OrdinalIgnoreCase);
            string own = names.FirstOrDefault(n => n.EndsWith(".csproj", StringComparison.OrdinalIgnoreCase));   // an answer with its own, other .csproj is a new program
            string root = (projectsFolder ?? "").Replace('\\', '/').TrimEnd('/') + "/";
            foreach (var read in reads.Reverse())
            {
                string r = read.Replace('\\', '/'), rel = r.StartsWith("csharp:", StringComparison.OrdinalIgnoreCase) ? r.Substring(7)
                         : root.Length > 1 && r.StartsWith(root, StringComparison.OrdinalIgnoreCase) ? r.Substring(root.Length) : null;
                string top = rel?.TrimStart('/').Split('/')[0];
                if (string.IsNullOrEmpty(top) || top is "." or ".." || !rel.TrimStart('/').Contains('/')) continue;
                string folder = Path.Combine(projectsFolder, top);
                if (!Directory.Exists(folder)) continue;
                string proj = ProjectFile(Files(folder).Where(f => f.EndsWith(".csproj", StringComparison.OrdinalIgnoreCase)));
                if (proj != null && own != null && !own.Equals(EngineBuild.FileName(proj), StringComparison.OrdinalIgnoreCase)) continue;
                if (proj != null && Files(folder).Any(f => names.Contains(EngineBuild.FileName(f)))) return (folder, proj);
            }
            return null;
        }

        /// <summary>A program's own files (relative, with /), without bin and obj.</summary>
        private static IEnumerable<string> Files(string folder) =>
            Directory.EnumerateFiles(folder, "*", SearchOption.AllDirectories).Select(f => Path.GetRelativePath(folder, f).Replace('\\', '/'))
                     .Where(f => !Regex.IsMatch(f, @"(^|/)(bin|obj|\.vs|\.git)/", RegexOptions.IgnoreCase));

        /// <summary>The path an answer's file has in the program: "MainForm.cs" -> "Forms/MainForm.cs" when that is the only one of that name.</summary>
        public static string PathIn(string folder, string name)
        {
            name = (name ?? "").Replace('\\', '/');
            if (File.Exists(Path.Combine(folder, name))) return name;
            var same = Files(folder).Where(f => EngineBuild.FileName(f).Equals(EngineBuild.FileName(name), StringComparison.OrdinalIgnoreCase)).ToList();
            return same.Count == 1 ? same[0] : name;
        }

        /// <summary>Copies the files that are about to be replaced to backupFolder. Returns how many.</summary>
        public static int Backup(string folder, IEnumerable<string> names, string backupFolder)
        {
            int n = 0;
            foreach (var name in names)
            {
                string from = Path.Combine(folder, name.Replace('/', Path.DirectorySeparatorChar)), to = Path.Combine(backupFolder, name.Replace('/', Path.DirectorySeparatorChar));
                if (!File.Exists(from) || name.Contains("..")) continue;
                Directory.CreateDirectory(Path.GetDirectoryName(to));
                File.Copy(from, to, true);
                n++;
            }
            return n;
        }

        /// <summary>Why this project file must not be built (it runs commands or pulls in other build files), or null.</summary>
        public static string Unsafe(string csproj)
        {
            var m = Regex.Match(csproj ?? "", @"<\s*(Exec|UsingTask|Import|PreBuildEvent|PostBuildEvent|DownloadFile|Target)\b", RegexOptions.IgnoreCase);
            return m.Success ? "its project file has <" + m.Groups[1].Value + ">, which can run other things while building. Look at it yourself and build it in Visual Studio" : null;
        }

        /// <summary>The NuGet packages a project asks for: "Name 1.2.3".</summary>
        public static List<string> Packages(string csproj) =>
            Regex.Matches(csproj ?? "", @"<PackageReference\b[^>]*\bInclude\s*=\s*""([^""]+)""([^>]*)", RegexOptions.IgnoreCase)
                 .Select(m => m.Groups[1].Value + (Regex.Match(m.Groups[2].Value, @"\bVersion\s*=\s*""([^""]+)""") is { Success: true } v ? " " + v.Groups[1].Value : "")).ToList();

        /// <summary>A folder that isn't there yet: root\HiApp, root\HiApp-2... so nothing of the user's is ever replaced.</summary>
        public static string NewFolder(string root, string name)
        {
            name = Regex.Replace(name ?? "", @"[^\w.\- ]", "").Trim(' ', '.');
            if (name.Length == 0) name = "CSharpApp";
            string f = Path.Combine(root, name);
            for (int i = 2; Directory.Exists(f) || File.Exists(f); i++) f = Path.Combine(root, name + "-" + i);
            return f;
        }

        /// <summary>Writes the files under folder (sub folders kept). A name that would leave the folder is refused.</summary>
        public static int Write(string folder, IEnumerable<(string name, string code)> files)
        {
            int n = 0;
            string root = Path.GetFullPath(folder) + Path.DirectorySeparatorChar;
            foreach (var (name, code) in files)
            {
                string path = Path.GetFullPath(Path.Combine(root, (name ?? "").Replace('\\', '/').Replace('/', Path.DirectorySeparatorChar)));
                if (!path.StartsWith(root, StringComparison.OrdinalIgnoreCase)) continue;
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                File.WriteAllText(path, (code ?? "").Replace("\r\n", "\n").Replace("\n", "\r\n"), new UTF8Encoding(false));
                n++;
            }
            return n;
        }

        public static string BuildArgs(string projectPath) => "build \"" + projectPath + "\" -c Debug -nologo -v:minimal -tl:off";

        // D:\x\Program.cs(12,5): error CS1002: ; expected [D:\x\HiApp.csproj]
        // C:\Program Files\dotnet\sdk\...\x.targets(266,5): error NETSDK1045: ... [D:\x\HiApp.csproj]
        // D:\x\HiApp.csproj : error NU1101: Unable to find package ...
        // CSC : error CS5001: Program does not contain a static 'Main' method ... [D:\x\HiApp.csproj]
        private static readonly Regex ErrorRx = new(
            @"^\s*(?:\d+>)?(?<file>(?:[A-Za-z]:)?[^:\r\n]+?)\s*(?:\((?<line>\d+)(?:,\d+){0,3}\))?\s*:\s*error\s+(?<code>[A-Z]+\d+)\s*:\s*(?<msg>.+?)\s*(?:\[[^\]\r\n]+\])?\s*$",
            RegexOptions.Multiline);

        public static List<EngineBuild.BuildError> ParseErrors(string output)
        {
            var list = new List<EngineBuild.BuildError>();
            var seen = new HashSet<string>();
            foreach (Match m in ErrorRx.Matches((output ?? "").Replace("\r\n", "\n")))
            {
                string file = m.Groups["file"].Value.Trim();
                int line = m.Groups["line"].Success ? int.Parse(m.Groups["line"].Value) : 0;
                var e = new EngineBuild.BuildError
                {
                    File = file is "CSC" or "MSBUILD" ? null : file, Line = line,
                    Code = m.Groups["code"].Value, Message = m.Groups["msg"].Value.Trim(), Raw = m.Value.Trim(),
                };
                if (seen.Add(EngineBuild.FileName(file) + "|" + line + "|" + e.Code + "|" + e.Message)) list.Add(e);
            }
            return list;
        }

        /// <summary>The program is still running, so its .exe can't be replaced: not a code mistake.</summary>
        public static bool ExeLocked(IEnumerable<EngineBuild.BuildError> errors) =>
            errors.Any(e => e.Code is "MSB3021" or "MSB3027" && Regex.IsMatch(e.Message ?? "", "being used by another process|locked by", RegexOptions.IgnoreCase));

        /// <summary>The program that was built: "  HiApp -> D:\...\HiApp.dll" in the output, as the .exe when there is one.</summary>
        public static string BuiltProgram(string output)
        {
            var m = Regex.Match((output ?? "").Replace("\r\n", "\n"), @"^\s*\S.* -> (.+?\.(?:dll|exe))\s*$", RegexOptions.Multiline | RegexOptions.RightToLeft);
            if (!m.Success) return null;
            string dll = m.Groups[1].Value.Trim(), exe = Path.ChangeExtension(dll, ".exe");
            return File.Exists(exe) ? exe : dll;
        }
    }
}
