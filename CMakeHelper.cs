// CinderCode Forge - Copyright (C) 2026 Gform
// SPDX-License-Identifier: GPL-3.0-or-later. Additional terms (keep the credit, mark changes): see NOTICE.md

using System.Text;
using System.Text.RegularExpressions;

namespace CppSnippetPad
{
    /// <summary>
    /// Adds .h / .cpp files to a CRYENGINE project CMakeLists.txt, following the project's own layout:
    ///  - normal files go into the folder's   add_sources("Components_uber.cpp" ...)   list
    ///    (.cpp next to the other .cpp lines, .h next to the other .h lines)
    ///  - files that need their own translation unit get a new   add_sources("NoUberFile" ...)   block
    ///    after the last block of the same SOURCE_GROUP (or just before end_sources()).
    /// Never touches the #BEGIN-CUSTOM block. Always makes a backup first.
    /// </summary>
    public static class CMakeHelper
    {
        private static string SettingsFile =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "CppSnippetPad", "cmake-path.txt");

        /// <summary>The CMakeLists.txt used last time.</summary>
        public static string SavedPath
        {
            get { try { return File.Exists(SettingsFile) ? File.ReadAllText(SettingsFile).Trim() : null; } catch { return null; } }
            set { try { Directory.CreateDirectory(Path.GetDirectoryName(SettingsFile)); File.WriteAllText(SettingsFile, value ?? ""); } catch { } }
        }

        /// <summary>True if a file should get its own translation unit (it pulls in the whole GameTokenSchematyc.h).</summary>
        public static bool NeedsOwnUnit(IEnumerable<string> files)
        {
            foreach (var f in files)
            {
                try
                {
                    if (File.Exists(f) && Regex.IsMatch(File.ReadAllText(f), @"#\s*include\s*[""<][^"">]*GameTokenSchematyc\.h["">]"))
                        return true;
                }
                catch { }
            }
            return false;
        }

        public class Plan
        {
            public string NewText;                         // the whole new CMakeLists.txt
            public List<string> AddedLines = new();        // for the preview
            public List<string> AlreadyThere = new();      // files that were listed already
            public string Where = "";                      // plain-English description
            public string Error;                           // set if nothing can be done
        }

        /// <summary>Works out the change without writing anything.</summary>
        public static Plan MakePlan(string cmakePath, IList<string> files, bool ownUnit, string comment)
        {
            var plan = new Plan();
            string text = File.ReadAllText(cmakePath);
            string nl = text.Contains("\r\n") ? "\r\n" : "\n";
            var lines = text.Replace("\r\n", "\n").Split('\n').ToList();
            string cmakeDir = Path.GetDirectoryName(cmakePath);

            // relative paths, forward slashes
            var rels = new List<string>();
            foreach (var f in files)
            {
                string rel = Path.GetRelativePath(cmakeDir, f).Replace('\\', '/');
                if (rel.StartsWith(".."))
                {
                    plan.Error = Path.GetFileName(f) + " is not inside the folder that holds CMakeLists.txt (" + cmakeDir + ").\n" +
                                 "Save the files into your Code folder (e.g. Code\\Components) first.";
                    return plan;
                }
                if (text.Contains("\"" + rel + "\"")) plan.AlreadyThere.Add(rel);
                else rels.Add(rel);
            }
            if (rels.Count == 0)
            {
                plan.Error = "Already listed in CMakeLists.txt: " + string.Join(", ", plan.AlreadyThere);
                return plan;
            }

            // .cpp first, then .h (matches the existing style)
            rels = rels.OrderBy(r => r.EndsWith(".h", StringComparison.OrdinalIgnoreCase) ? 1 : 0).ThenBy(r => r).ToList();

            string folder = rels[0].Contains('/') ? rels[0].Substring(0, rels[0].IndexOf('/')) : "Root";
            int endSources = lines.FindIndex(l => l.Trim().StartsWith("end_sources()"));
            if (endSources < 0)
            {
                plan.Error = "Couldn't find end_sources() in CMakeLists.txt — is this a CRYENGINE project CMakeLists?";
                return plan;
            }

            // all add_sources blocks before end_sources: (start, end, name, group)
            var blocks = new List<(int start, int end, string name, string group)>();
            for (int i = 0; i < endSources; i++)
            {
                var m = Regex.Match(lines[i], @"^\s*add_sources\(\s*""([^""]+)""");
                if (!m.Success) continue;
                int end = -1;
                string group = "";
                for (int k = i + 1; k < endSources; k++)
                {
                    var g = Regex.Match(lines[k], @"SOURCE_GROUP\s+""([^""]*)""");
                    if (g.Success) group = g.Groups[1].Value;
                    if (lines[k].Trim() == ")") { end = k; break; }
                }
                if (end > 0) blocks.Add((i, end, m.Groups[1].Value, group));
            }

            string projects = "Game";
            foreach (var b in blocks)
            {
                for (int k = b.start; k <= b.end; k++)
                {
                    var p = Regex.Match(lines[k], @"PROJECTS\s+(\S+)");
                    if (p.Success) { projects = p.Groups[1].Value; break; }
                }
                if (projects != "Game") break;
            }

            string indent = FileIndent(lines, blocks);

            var uber = blocks.FirstOrDefault(b => b.name.Equals(folder + "_uber.cpp", StringComparison.OrdinalIgnoreCase));
            if (!ownUnit && uber.end > 0)
            {
                // insert .cpp after the last .cpp line, .h after the last .h line (or before the closing ")")
                var hs = rels.Where(r => r.EndsWith(".h", StringComparison.OrdinalIgnoreCase)).ToList();
                var cpps = rels.Except(hs).ToList();

                int lastH = LastLineIndex(lines, uber.start, uber.end, ".h\"");
                if (hs.Count > 0)
                    InsertAt(lines, lastH >= 0 ? lastH + 1 : uber.end, hs.Select(r => indent + "\"" + r + "\""), plan);

                int lastCpp = LastLineIndex(lines, uber.start, uber.end + hs.Count, ".cpp\"");
                if (cpps.Count > 0)
                {
                    int closing = lines.FindIndex(uber.start, l => l.Trim() == ")");
                    InsertAt(lines, lastCpp >= 0 ? lastCpp + 1 : closing, cpps.Select(r => indent + "\"" + r + "\""), plan);
                }
                plan.Where = $"into the add_sources(\"{uber.name}\") list";
            }
            else
            {
                // a new NoUberFile block, after the last block of the same SOURCE_GROUP
                var block = new List<string>();
                if (!string.IsNullOrWhiteSpace(comment))
                    foreach (var c in comment.Trim().Replace("\r\n", "\n").Split('\n'))
                        block.Add("# " + c.Trim());
                block.Add("add_sources(\"NoUberFile\"");
                block.Add("    PROJECTS " + projects);
                block.Add("    SOURCE_GROUP \"" + folder + "\"");
                foreach (var r in rels) block.Add(indent + "\"" + r + "\"");
                block.Add(")");

                var sameGroup = blocks.Where(b => b.group.Equals(folder, StringComparison.OrdinalIgnoreCase)).ToList();
                int at = sameGroup.Count > 0 ? sameGroup.Last().end + 1 : endSources;
                InsertAt(lines, at, block, plan);
                plan.Where = sameGroup.Count > 0
                    ? $"as a new add_sources(\"NoUberFile\") block after the other \"{folder}\" blocks"
                    : "as a new add_sources(\"NoUberFile\") block just before end_sources()";
            }

            plan.NewText = string.Join(nl, lines);
            return plan;
        }

        private static string FileIndent(List<string> lines, List<(int start, int end, string name, string group)> blocks)
        {
            foreach (var b in blocks)
                for (int k = b.start + 1; k < b.end; k++)
                {
                    var m = Regex.Match(lines[k], @"^(\s+)""[^""]+\.(cpp|h)""");
                    if (m.Success) return m.Groups[1].Value;
                }
            return "\t\t";
        }

        private static int LastLineIndex(List<string> lines, int from, int to, string endsWith)
        {
            int found = -1;
            for (int k = from; k <= to && k < lines.Count; k++)
                if (lines[k].TrimEnd().EndsWith(endsWith, StringComparison.OrdinalIgnoreCase)) found = k;
            return found;
        }

        private static void InsertAt(List<string> lines, int index, IEnumerable<string> newLines, Plan plan)
        {
            var list = newLines.ToList();
            lines.InsertRange(index, list);
            plan.AddedLines.AddRange(list);
        }

        /// <summary>Writes the plan, keeping a timestamped backup. Returns the backup path.</summary>
        public static string Apply(string cmakePath, Plan plan)
        {
            string backup = cmakePath + ".bak-" + DateTime.Now.ToString("yyyyMMdd-HHmmss");
            File.Copy(cmakePath, backup, false);
            File.WriteAllText(cmakePath, plan.NewText, new UTF8Encoding(false));
            return backup;
        }
    }
}
