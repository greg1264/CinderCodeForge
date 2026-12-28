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
    /// "Is this Qt class really #included?" checked against the REAL headers: each answer file's #include chain is followed
    /// through the answer's own files, the engine's Sandbox headers (EditorCommon.h pulls in a lot) and the engine's Qt SDK,
    /// all read from disk. A Qt class the file uses whose defining header never turns up in that chain doesn't compile
    /// ("QTextStream: undeclared identifier"). An include that can't be found makes the result a warning instead of an
    /// error (it might bring the header in).
    /// </summary>
    internal static class IncludeCheck
    {
        public sealed class Missing
        {
            public int File, Pos, Len;
            public string Cls = "", Include = "";
            public bool Sure;          // every include in the chain was found
        }

        private static readonly object _lock = new();
        private static string _builtFor;
        private static Dictionary<string, List<string>> _byName = new(StringComparer.OrdinalIgnoreCase);
        private static readonly Dictionary<string, (DateTime stamp, List<(string inc, bool quoted)> list)> _incCache =
            new(StringComparer.OrdinalIgnoreCase);
        private static readonly Regex IncRx = new(@"^[ \t]*#[ \t]*include[ \t]*([<""])([^>""\r\n]+)[>""]", RegexOptions.Multiline);
        private static readonly Regex QTok = new(@"\bQ[A-Z][A-Za-z0-9]+\b");
        private const int MaxFiles = 6000;

        /// <summary>Where #include &lt;...&gt; / "..." are looked for (after the including file's own folder).</summary>
        private static List<string> SearchDirs(string eng)
        {
            var l = new List<string>();
            string qt = ApiIndex.QtInclude;
            if (qt != null)
            {
                l.Add(qt);
                foreach (var m in ApiIndex.QtModules) l.Add(Path.Combine(qt, m));   // <QTextStream>, "qobject.h" inside Qt
            }
            if (eng != null)
                foreach (var rel in new[] { @"Sandbox\Plugins\EditorCommon", @"Sandbox\EditorInterface", @"Sandbox\Libs\CryQt",
                                            @"Sandbox\Libs", @"Sandbox", @"CryEngine\CryCommon", @"CryEngine", "" })
                {
                    string d = Path.Combine(eng, rel.Replace('\\', Path.DirectorySeparatorChar));
                    if (Directory.Exists(d)) l.Add(d);
                }
            return l;
        }

        /// <summary>Every .h under Code\Sandbox by file name (last resort for "Name.h" includes from other folders).</summary>
        private static void EnsureNameIndex(string eng)
        {
            lock (_lock)
            {
                if (_builtFor == (eng ?? "")) return;
                _builtFor = eng ?? "";
                _byName = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
                if (eng == null) return;
                string sb = Path.Combine(eng, "Sandbox");
                if (!Directory.Exists(sb)) return;
                try
                {
                    foreach (var f in Directory.EnumerateFiles(sb, "*.h", SearchOption.AllDirectories))
                    {
                        string n = Path.GetFileName(f);
                        if (!_byName.TryGetValue(n, out var list)) _byName[n] = list = new List<string>();
                        list.Add(Path.GetFullPath(f));
                    }
                }
                catch { /* a folder we can't read: fewer names */ }
            }
        }

        private static List<(string inc, bool quoted)> IncludesOf(string path)
        {
            try
            {
                var stamp = File.GetLastWriteTimeUtc(path);
                lock (_lock)
                    if (_incCache.TryGetValue(path, out var c) && c.stamp == stamp) return c.list;
                var list = new List<(string, bool)>();
                var fi = new FileInfo(path);
                if (fi.Length < 4_000_000)
                    foreach (Match m in IncRx.Matches(File.ReadAllText(path)))
                        list.Add((m.Groups[2].Value.Trim(), m.Groups[1].Value == "\""));
                lock (_lock) _incCache[path] = (stamp, list);
                return list;
            }
            catch { return new List<(string, bool)>(); }
        }

        private static List<string> Resolve(string inc, bool quoted, string fromDir, List<string> dirs, ApiIndex api)
        {
            string rel = inc.Replace('/', Path.DirectorySeparatorChar).Replace('\\', Path.DirectorySeparatorChar);
            try
            {
                if (quoted && fromDir != null)
                {
                    string p = Path.Combine(fromDir, rel);
                    if (File.Exists(p)) return new List<string> { Path.GetFullPath(p) };
                }
                foreach (var d in dirs)
                {
                    string p = Path.Combine(d, rel);
                    if (File.Exists(p)) return new List<string> { Path.GetFullPath(p) };
                }
                // Windows file names ignore case (<QDrag.h> finds qdrag.h): do the same on any disk
                string lowerRel = Path.Combine(Path.GetDirectoryName(rel) ?? "", Path.GetFileName(rel).ToLowerInvariant());
                if (lowerRel != rel)
                    foreach (var d in dirs)
                    {
                        string p = Path.Combine(d, lowerRel);
                        if (File.Exists(p)) return new List<string> { Path.GetFullPath(p) };
                    }
                if (_byName.TryGetValue(Path.GetFileName(rel), out var byName)) return byName;
                // <QLabel> / <QtWidgets/QLabel>: the class-named Qt header only forwards to qlabel.h, which the index knows
                string last = Path.GetFileName(rel);
                if (api != null && ApiIndex.QtInclude != null && Regex.IsMatch(last, @"^Q[A-Z]\w+$"))
                {
                    var c = api.FindClass(last);
                    if (c != null && ApiIndex.QtModules.Any(mod => c.File.StartsWith(mod + "/", StringComparison.Ordinal)))
                    {
                        string p = Path.Combine(ApiIndex.QtInclude, c.File.Replace('/', Path.DirectorySeparatorChar));
                        if (File.Exists(p)) return new List<string> { Path.GetFullPath(p) };
                    }
                }
            }
            catch { }
            return new List<string>();
        }

        private static readonly HashSet<string> MacOnly = new(StringComparer.OrdinalIgnoreCase)
            { "Availability.h", "AvailabilityMacros.h", "TargetConditionals.h", "CoreFoundation", "Foundation", "AppKit", "UIKit",
              "AudioToolbox", "AVFoundation", "CoreAudio", "AudioUnit", "CoreServices", "IOKit", "Carbon", "SLES" };   // Mac / Android only

        /// <summary>An include whose loss can't hide a Qt header: C/C++/Windows headers and engine (Cry...) headers.</summary>
        private static bool CantBringQt(string inc)
        {
            string first = inc.Replace('\\', '/').Split('/')[0];
            if (first.Length == 0) return true;
            if (char.IsLower(first[0])) return true;                               // <vector>, <windows.h>, <stdio.h>
            if (MacOnly.Contains(first)) return true;                             // Qt includes these only on a Mac
            return first.StartsWith("Cry", StringComparison.Ordinal) && !first.StartsWith("CryQt", StringComparison.Ordinal)
                   && !first.StartsWith("CryIcon", StringComparison.Ordinal);
        }

        /// <summary>All header files reachable from answer file fi (full paths), and the includes that couldn't be found.</summary>
        private static (HashSet<string> files, List<string> lost) Closure(int fi, IList<(string name, string code)> files, List<string> dirs, ApiIndex api)
        {
            var r = ClosureFull(fi, files, dirs, api);
            return (r.files, r.lost);
        }

        /// <summary>Closure plus every #include name met on the way (lower case, '/' slashes) and the quoted includes that
        /// couldn't be found (a project header we can't see may bring in anything).</summary>
        private static (HashSet<string> files, List<string> lost, HashSet<string> names, List<string> lostQuoted)
            ClosureFull(int fi, IList<(string name, string code)> files, List<string> dirs, ApiIndex api)
        {
            var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var lostQuoted = new List<string>();
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var answerSeen = new HashSet<int>();
            var lost = new List<string>();
            var queue = new Queue<string>();

            void Handle(string inc, bool quoted, string dir)
            {
                names.Add(inc.Replace('\\', '/').Trim());
                string fn = Path.GetFileName(inc.Replace('\\', '/'));
                int ai = -1;
                for (int i = 0; i < files.Count; i++)
                    if (string.Equals(Path.GetFileName((files[i].name ?? "").Replace('\\', '/')), fn, StringComparison.OrdinalIgnoreCase)) { ai = i; break; }
                if (ai >= 0)
                {
                    // the answer's own file wins over a copy on disk (StdAfx.h, the pane's .h)
                    if (answerSeen.Add(ai))
                        foreach (Match m in IncRx.Matches(files[ai].code ?? "")) Handle(m.Groups[2].Value.Trim(), m.Groups[1].Value == "\"", dir);
                    return;
                }
                var found = Resolve(inc, quoted, dir, dirs, api);
                if (found.Count == 0)
                {
                    if (!CantBringQt(inc)) lost.Add(inc);
                    if (quoted) lostQuoted.Add(inc);
                    return;
                }
                foreach (var p in found)
                    if (seen.Count < MaxFiles && seen.Add(p)) queue.Enqueue(p);
            }

            answerSeen.Add(fi);
            foreach (Match m in IncRx.Matches(files[fi].code ?? "")) Handle(m.Groups[2].Value.Trim(), m.Groups[1].Value == "\"", null);
            while (queue.Count > 0)
            {
                string p = queue.Dequeue();
                string dir = Path.GetDirectoryName(p);
                foreach (var (inc, quoted) in IncludesOf(p)) Handle(inc, quoted, dir);
            }
            return (seen, lost, names, lostQuoted);
        }

        /// <summary>
        /// Every #include name reached from answer file fi through the real headers (e.g. "functional", "QtCore/qglobal.h"),
        /// and whether the chain was complete (no quoted include went missing). Null when the engine folder isn't known.
        /// </summary>
        public static (HashSet<string> names, bool sure)? IncludeNames(int fi, IList<(string name, string code)> files, ApiIndex api)
        {
            string eng = ApiIndex.EngineCodeFolder;
            if (api == null || eng == null || fi < 0 || fi >= files.Count) return null;
            EnsureNameIndex(eng);
            var r = ClosureFull(fi, files, SearchDirs(eng), api);
            return (r.names, r.lostQuoted.Count == 0);
        }

        /// <summary>
        /// files: (name, code with comments AND strings blanked, so names in text don't count). The raw code is not needed:
        /// #include lines survive blanking. Only runs when the engine's Qt SDK was found.
        /// </summary>
        public static List<Missing> Check(IList<(string name, string code)> files, ApiIndex api)
        {
            var result = new List<Missing>();
            string qt = ApiIndex.QtInclude;
            if (api == null || qt == null || files.Count == 0) return result;
            string eng = ApiIndex.EngineCodeFolder;
            EnsureNameIndex(eng);
            var dirs = SearchDirs(eng);

            for (int fi = 0; fi < files.Count; fi++)
            {
                string code = files[fi].code ?? "";
                if (!QTok.IsMatch(code)) continue;
                // what the file uses: everything but the #include / #define lines
                string body = Regex.Replace(code, @"^[ \t]*#.*$", m => new string(' ', m.Length), RegexOptions.Multiline);
                var firstUse = new Dictionary<string, Match>(StringComparer.Ordinal);
                foreach (Match m in QTok.Matches(body))
                    if (!firstUse.ContainsKey(m.Value)) firstUse[m.Value] = m;
                if (firstUse.Count == 0) continue;

                (HashSet<string> reach, List<string> lost)? closure = null;
                foreach (var (name, m) in firstUse)
                {
                    var cls = api.FindClass(name);
                    if (cls == null || cls.FromGame || !ApiIndex.QtModules.Any(mod => cls.File.StartsWith(mod + "/", StringComparison.Ordinal)))
                        continue;   // not a Qt class the index knows
                    if (OnlyPointers(body, name)) continue;   // QX* / QX& / class QX; need no definition
                    closure ??= Closure(fi, files, dirs, api);
                    string header = Path.GetFullPath(Path.Combine(qt, cls.File.Replace('/', Path.DirectorySeparatorChar)));
                    if (closure.Value.reach.Contains(header)) continue;
                    string module = cls.File.Split('/')[0];
                    string include = File.Exists(Path.Combine(qt, module, name)) ? name : cls.File;
                    result.Add(new Missing
                    {
                        File = fi, Pos = m.Index, Len = m.Length, Cls = name, Include = include,
                        Sure = closure.Value.lost.Count == 0,
                    });
                }
            }
            return result;
        }

        /// <summary>Every use is "QX*" / "QX&" or a "class QX;" forward declaration: no full definition needed.</summary>
        private static bool OnlyPointers(string body, string name)
        {
            foreach (Match m in Regex.Matches(body, @"\b" + name + @"\b"))
            {
                int i = m.Index + m.Length;
                while (i < body.Length && (body[i] == ' ' || body[i] == '\t')) i++;
                char next = i < body.Length ? body[i] : ' ';
                if (next == '*' || next == '&') continue;
                if (next == ';' && Regex.IsMatch(body.Substring(Math.Max(0, m.Index - 7), Math.Min(7, m.Index)), @"class\s+$")) continue;
                return false;
            }
            return true;
        }
    }
}
