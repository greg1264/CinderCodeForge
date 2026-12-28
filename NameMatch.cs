// CinderCode Forge - Copyright (C) 2026 Gform
// SPDX-License-Identifier: GPL-3.0-or-later. Additional terms (keep the credit, mark changes): see NOTICE.md

using System.Text.RegularExpressions;

namespace CppSnippetPad
{
    /// <summary>
    /// Matches the words of a question to file names, also with typos:
    /// "gravity lift", "GravityLiftComponent", "gravliftcomponent", "gravitylfit" -> GravityLiftComponent.h/.cpp.
    /// 1 to 3 question words are joined ("gravity lift" -> "gravitylift") and compared with the file name,
    /// with and without its "Component" ending.
    /// Exact: 8+ letters, or "component" right next to it ("door component").
    /// Close (typo): 8+ letters on both sides, same first 3 letters, and either at most 2 letters different,
    /// or one is the other with letters left out (at least 70% of it).
    /// </summary>
    public static class NameMatch
    {
        public sealed class Candidate
        {
            public string Text;       // joined, lower case: "gravliftcomponent"
            public string Original;   // as typed: "gravliftcomponent", "grav lift"
            public bool NearComponent;
        }

        public static List<Candidate> Candidates(string question)
        {
            var ms = Regex.Matches(question ?? "", @"[A-Za-z0-9_]+").Cast<Match>().ToList();
            var words = ms.Select(m => m.Value.ToLowerInvariant()).ToList();
            var list = new List<Candidate>();
            for (int i = 0; i < words.Count; i++)
                for (int n = 1; n <= 3 && i + n <= words.Count; n++)
                {
                    bool before = i > 0 && words[i - 1].StartsWith("component");
                    bool after = i + n < words.Count && words[i + n].StartsWith("component");
                    list.Add(new Candidate
                    {
                        Text = string.Concat(words.Skip(i).Take(n)),
                        Original = string.Join(" ", ms.Skip(i).Take(n).Select(m => m.Value)),
                        NearComponent = before || after,
                    });
                }
            return list;
        }

        /// <summary>
        /// The question words that name this file (fileBase = name without extension), or null.
        /// exact = false when it was a close (typo) match.
        /// </summary>
        public static string Find(List<Candidate> cands, string fileBase, out bool exact)
        {
            exact = false;
            string b = (fileBase ?? "").ToLowerInvariant();
            if (b.Length == 0) return null;
            string shortName = b.EndsWith("component") && b.Length > 9 ? b.Substring(0, b.Length - 9) : null;
            var targets = shortName != null ? new[] { b, shortName } : new[] { b };

            foreach (var c in cands)
                foreach (var t in targets)
                    if (c.Text == t && (t.Length >= 8 || c.NearComponent)) { exact = true; return c.Original; }

            // close: of all the close ones, the nearest ("vehicle drive" rather than "vehicle drive faster")
            Candidate best = null;
            int bestDist = int.MaxValue;
            foreach (var c in cands)
            {
                if (c.Text.Length < 8) continue;
                foreach (var t in targets)
                {
                    if (t.Length < 8 || !Close(c.Text, t)) continue;
                    int d = Distance(c.Text, t);
                    if (d < bestDist) { bestDist = d; best = c; }
                }
            }
            return best?.Original;
        }

        public static bool Close(string a, string b)
        {
            if (a.Length < 3 || b.Length < 3 || a.Substring(0, 3) != b.Substring(0, 3)) return false;
            if (Math.Abs(a.Length - b.Length) <= 2 && Distance(a, b) <= 2) return true;
            // letters left out in the middle ("gravlift" for "gravitylift"); a plain start of a longer name
            // ("animation" for "AnimationSet") is an ordinary word, not a typo
            if (a.Length <= b.Length && !b.StartsWith(a) && Subsequence(a, b) && a.Length >= 0.7 * b.Length) return true;
            if (b.Length < a.Length && !a.StartsWith(b) && Subsequence(b, a) && b.Length >= 0.7 * a.Length) return true;
            return false;
        }

        /// <summary>True if every letter of small is in big, in order (letters left out of big).</summary>
        private static bool Subsequence(string small, string big)
        {
            int j = 0;
            for (int i = 0; i < big.Length && j < small.Length; i++)
                if (big[i] == small[j]) j++;
            return j == small.Length;
        }

        /// <summary>Letters to change, add or remove to turn a into b.</summary>
        internal static int Distance(string a, string b)
        {
            var prev = new int[b.Length + 1];
            var cur = new int[b.Length + 1];
            for (int j = 0; j <= b.Length; j++) prev[j] = j;
            for (int i = 1; i <= a.Length; i++)
            {
                cur[0] = i;
                for (int j = 1; j <= b.Length; j++)
                    cur[j] = Math.Min(Math.Min(cur[j - 1] + 1, prev[j] + 1), prev[j - 1] + (a[i - 1] == b[j - 1] ? 0 : 1));
                (prev, cur) = (cur, prev);
            }
            return prev[b.Length];
        }
    }
}
