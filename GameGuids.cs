// CinderCode Forge - Copyright (C) 2026 Gform
// SPDX-License-Identifier: GPL-3.0-or-later. Additional terms (keep the credit, mark changes): see NOTICE.md

using System.Text.RegularExpressions;

namespace CppSnippetPad
{
    /// <summary>
    /// Every GUID literal ("{...}"_cry_guid) in your game Code folder (.h / .cpp, ThirdParty skipped), with the files it is in.
    /// The checker uses it to catch a GUID copied from another file of the project: two components, functions or signals
    /// with one GUID break the editor, but the two files are rarely checked together (svfire's NeedsComponent.h was a copy
    /// of GravityLiftComponent.h with the same component GUID). Re-read when a file is added, removed or saved
    /// (looked at most every 5 seconds). Never throws: no folder set = no project check.
    /// </summary>
    public static class GameGuids
    {
        private static readonly Regex GuidLiteral = new(
            @"""(\{[0-9A-Fa-f]{8}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{12}\})""_cry_guid", RegexOptions.Compiled);

        private static Dictionary<string, List<string>> _byGuid = new(StringComparer.OrdinalIgnoreCase);
        private static string _root, _stamp;
        private static DateTime _lastLook = DateTime.MinValue;
        private static readonly object _lock = new();

        /// <summary>Files (relative to the game Code folder) that contain this GUID literal. Empty when none, or no game folder is set.</summary>
        public static IReadOnlyList<string> FilesWith(string guid)
        {
            Refresh();
            lock (_lock)
                return _byGuid.TryGetValue(guid ?? "", out var list) ? list : (IReadOnlyList<string>)Array.Empty<string>();
        }

        private static void Refresh()
        {
            try
            {
                string root = SaveTargets.ReadGameSource;   // the real game when set (read only), else the save folder
                if (string.IsNullOrWhiteSpace(root) || !Directory.Exists(root))
                {
                    lock (_lock) { _byGuid = new(StringComparer.OrdinalIgnoreCase); _root = null; _stamp = null; }
                    return;
                }
                if (string.Equals(root, _root, StringComparison.OrdinalIgnoreCase) && (DateTime.Now - _lastLook).TotalSeconds < 5) return;
                _lastLook = DateTime.Now;

                var files = new List<string>();
                Collect(root, files);
                // file count + newest write time: notices a saved, added or deleted file
                string stamp = files.Count + "|" + (files.Count == 0 ? 0 : files.Max(f => File.GetLastWriteTimeUtc(f).Ticks));
                if (string.Equals(root, _root, StringComparison.OrdinalIgnoreCase) && stamp == _stamp) return;

                var byGuid = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
                foreach (var f in files)
                {
                    string text;
                    try { text = File.ReadAllText(f); } catch { continue; }
                    string rel = Path.GetRelativePath(root, f).Replace('\\', '/');
                    foreach (Match m in GuidLiteral.Matches(text))
                    {
                        if (!byGuid.TryGetValue(m.Groups[1].Value, out var list)) byGuid[m.Groups[1].Value] = list = new List<string>();
                        if (!list.Contains(rel, StringComparer.OrdinalIgnoreCase)) list.Add(rel);
                    }
                }
                lock (_lock) { _byGuid = byGuid; _root = root; _stamp = stamp; }
            }
            catch { /* the project check is extra: never break checking */ }
        }

        /// <summary>.h / .cpp files under the folder; ThirdParty and dot-folders are skipped.</summary>
        private static void Collect(string dir, List<string> files)
        {
            foreach (var f in Directory.EnumerateFiles(dir))
                if (f.EndsWith(".h", StringComparison.OrdinalIgnoreCase) || f.EndsWith(".cpp", StringComparison.OrdinalIgnoreCase))
                    files.Add(f);
            foreach (var d in Directory.EnumerateDirectories(dir))
            {
                string name = Path.GetFileName(d);
                if (name.Equals("ThirdParty", StringComparison.OrdinalIgnoreCase) || name.StartsWith(".")) continue;
                Collect(d, files);
            }
        }
    }
}
