// CinderCode Forge - Copyright (C) 2026 Gform
// SPDX-License-Identifier: GPL-3.0-or-later. Additional terms (keep the credit, mark changes): see NOTICE.md

using System.IO.Compression;
using System.Text;
using System.Text.RegularExpressions;

namespace CppSnippetPad
{
    /// <summary>
    /// Webster's dictionary skill (Dictionary\webster.tsv.gz next to the .exe, ~100,000 words).
    ///  - "define X" / "what does the word X mean" is answered straight from the dictionary (no model needed)
    ///  - unusual words in a question get a short meaning sent along, so the model doesn't misread them
    /// Loaded the first time it's used (about a second).
    /// </summary>
    public static class Webster
    {
        public sealed class Entry
        {
            public string Word;
            public string Pos;
            public string[] Definitions;
        }

        public static string FilePath => Path.Combine(AppContext.BaseDirectory, "Dictionary", "webster.tsv.gz");
        public static bool Available => File.Exists(FilePath);

        /// <summary>AI menu: send word meanings with questions (on by default).</summary>
        public static bool HelpTheModel = true;

        private static Dictionary<string, List<Entry>> _words;
        private static readonly object _lock = new();

        private static bool EnsureLoaded()
        {
            if (_words != null) return true;
            lock (_lock)
            {
                if (_words != null) return true;
                if (!Available) return false;
                var words = new Dictionary<string, List<Entry>>(StringComparer.OrdinalIgnoreCase);
                try
                {
                    using var fs = File.OpenRead(FilePath);
                    using var gz = new GZipStream(fs, CompressionMode.Decompress);
                    using var rd = new StreamReader(gz, Encoding.UTF8);
                    string line;
                    while ((line = rd.ReadLine()) != null)
                    {
                        var parts = line.Split('\t');
                        if (parts.Length < 3 || parts[0].Length == 0) continue;
                        var e = new Entry { Word = parts[0], Pos = parts[1], Definitions = parts[2].Split(" || ") };
                        if (!words.TryGetValue(e.Word, out var list)) words[e.Word] = list = new List<Entry>();
                        list.Add(e);
                    }
                }
                catch { return false; }
                _words = words;
                return true;
            }
        }

        /// <summary>Entries for a word, also trying simple endings (running -> run, boxes -> box, quickly -> quick).</summary>
        public static List<Entry> Lookup(string word)
        {
            word = (word ?? "").Trim().Trim('"', '\'', '`', '?', '.', ',', '!').ToLowerInvariant();
            if (word.Length == 0 || !EnsureLoaded()) return new List<Entry>();
            if (_words.TryGetValue(word, out var hit)) return hit;

            foreach (var stem in Stems(word))
                if (_words.TryGetValue(stem, out hit)) return hit;
            return new List<Entry>();
        }

        private static IEnumerable<string> Stems(string w)
        {
            if (w.EndsWith("ies") && w.Length > 4) yield return w[..^3] + "y";
            if (w.EndsWith("es") && w.Length > 3) yield return w[..^2];
            if (w.EndsWith("s") && w.Length > 2) yield return w[..^1];
            if (w.EndsWith("ied") && w.Length > 4) yield return w[..^3] + "y";
            if (w.EndsWith("ed") && w.Length > 3) { yield return w[..^2]; yield return w[..^1]; }
            if (w.EndsWith("ing") && w.Length > 4) { yield return w[..^3]; yield return w[..^3] + "e"; }
            if (w.EndsWith("ly") && w.Length > 3) yield return w[..^2];
            // doubled last letter: running -> run, stopped -> stop
            if (w.Length > 5 && (w.EndsWith("ing") || w.EndsWith("ed")))
            {
                string b = w.EndsWith("ing") ? w[..^3] : w[..^2];
                if (b.Length > 2 && b[^1] == b[^2]) yield return b[..^1];
            }
        }

        // ---- "define X" ----
        private static readonly Regex DefineRx = new(
            @"^\s*(?:define|definition\s+of|dictionary|dict|look\s*up|meaning\s+of(?:\s+the\s+word)?|what\s+does\s+the\s+word|what\s+is\s+the\s+meaning\s+of(?:\s+the\s+word)?)\s*:?\s*[""'`]?([A-Za-z][A-Za-z\-']*)[""'`]?\s*(?:mean)?\s*\??\s*$",
            RegexOptions.IgnoreCase);

        /// <summary>The word, when the question is just a dictionary request like "define ephemeral". Else null.</summary>
        public static string DefineRequest(string question)
        {
            var m = DefineRx.Match(question ?? "");
            return m.Success ? m.Groups[1].Value : null;
        }

        /// <summary>Readable text for the AI tab: every meaning (up to 3 entries, 4 definitions each).</summary>
        public static string Format(string word, List<Entry> entries)
        {
            if (entries.Count == 0) return "\"" + word + "\" is not in Webster's dictionary (1913).";
            var sb = new StringBuilder();
            foreach (var e in entries.Take(3))
            {
                sb.Append(e.Word.ToUpperInvariant());
                if (e.Pos.Length > 0) sb.Append("  (").Append(e.Pos).Append(')');
                sb.Append('\n');
                int n = 1;
                foreach (var d in e.Definitions.Take(4)) sb.Append("  ").Append(n++).Append(". ").Append(d).Append('\n');
            }
            if (entries.Count > 3) sb.Append("(").Append(entries.Count - 3).Append(" more meanings not shown)\n");
            return sb.ToString().TrimEnd();
        }

        // ---- meanings sent along with a question ----
        // long everyday and programming words that never need a meaning
        private static readonly HashSet<string> Skip = new(StringComparer.OrdinalIgnoreCase)
        {
            "something","anything","everything","nothing","because","without","between","through","another","different","example",
            "already","instead","however","another","actually","probably","possible","possibly","everyone","sometimes","together",
            "function","functions","variable","variables","component","components","compile","compiler","compiled","compiling",
            "plugin","plugins","project","projects","program","programs","pointer","pointers","include","includes","included",
            "texture","textures","convert","converts","converted","converting","folder","folders","install","installed",
            "element","elements","parameter","parameters","argument","arguments","property","properties","template","templates",
            "register","registered","registration","schematyc","cryengine","sandbox","editor","entity","entities","physics",
            "message","messages","character","characters","material","materials","animation","animations","particle","particles",
            "position","rotation","direction","distance","velocity","collision","character","controller","keyboard","settings",
            "default","defaults","version","windows","generate","generated","creates","created","creating","writing","written",
            "working","doesn't","didn't","couldn't","wouldn't","shouldn't","there's","what's","question","answer","problem",
            "problems","correct","correctly","another","exactly","structure","definition","declaration","implementation",
            "interface","interfaces","constructor","destructor","namespace","namespaces","virtual","override","constant",
            "integer","boolean","character","string","strings","vector","vectors","container","containers","library","libraries",
            "solution","visual","studio","because","whatever","everything","understand","explain","explanation","simple",
            "missing","outside","inside","another","previous","following","current","currently","multiple","separate",
            "transform","physical","rendering","renderer","shader","shaders","geometry","network","server","client",
        };

        /// <summary>
        /// Short meanings for up to 3 unusual words in the question (long English words found in the dictionary),
        /// or "" when there are none. Code (``` blocks, names with _ :: or CamelCase) is left out.
        /// </summary>
        public static string HelpFor(string question)
        {
            if (!HelpTheModel || string.IsNullOrWhiteSpace(question)) return "";
            string prose = Regex.Replace(question, @"```[\s\S]*?(```|$)", " ");
            var picked = new List<string>();
            foreach (Match m in Regex.Matches(prose, @"(?<![\w:./\\])[a-z][a-z'\-]{6,}(?![\w:(./\\])"))
            {
                string w = m.Value.Trim('\'', '-');
                if (w.Length < 7 || Skip.Contains(w) || picked.Contains(w, StringComparer.OrdinalIgnoreCase)) continue;
                picked.Add(w);
            }
            if (picked.Count == 0 || !EnsureLoaded()) return "";

            var sb = new StringBuilder();
            int n = 0;
            foreach (var w in picked)
            {
                var e = Lookup(w).FirstOrDefault();
                if (e == null) continue;
                string d = e.Definitions.FirstOrDefault() ?? "";
                if (d.Length > 160) d = d[..157].TrimEnd() + "...";
                sb.Append("- ").Append(w).Append(e.Pos.Length > 0 ? " (" + e.Pos + ")" : "").Append(": ").Append(d).Append('\n');
                if (++n == 3) break;
            }
            return n == 0 ? "" : "WORD MEANINGS (Webster's dictionary, only in case a word in my question is unclear):\n" + sb.ToString().TrimEnd();
        }
    }
}
