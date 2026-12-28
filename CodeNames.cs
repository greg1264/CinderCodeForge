// CinderCode Forge - Copyright (C) 2026 Gform
// SPDX-License-Identifier: GPL-3.0-or-later. Additional terms (keep the credit, mark changes): see NOTICE.md
using System.Text.RegularExpressions;

namespace CppSnippetPad
{
    /// <summary>
    /// Finds the names of types and functions in a piece of C++, C# or Lua by how they are written, so the editor can colour them (its own
    /// lexer only knows keywords). A guess from the text, not a compiler: the editor drops the hits that are in comments and strings.
    /// </summary>
    internal static class CodeNames
    {
        public readonly record struct Hit(int Start, int Length, bool IsType);

        private static readonly TimeSpan Most = TimeSpan.FromMilliseconds(60);   // colours are not worth waiting for: very odd text stays plain

        private static readonly Regex Word = new(@"[A-Za-z_]\w*", RegexOptions.Compiled, Most);
        // "class Foo", "new Foo", "namespace Foo", "struct Foo"
        private static readonly Regex Named = new(@"\b(?:class|struct|enum(?:\s+class)?|interface|record|new|namespace|typename|is|as)\s+([A-Za-z_]\w*)", RegexOptions.Compiled, Most);
        // "Button hiButton", "List<Foo> list", "const Vec3& v", "Foo* p", "Foo[] all": a capital, then the name of a variable or function
        private static readonly Regex Declared = new(@"(?<![\w.>])([A-Z]\w*)(?=(?:<[^;(){}\n]{0,80}>)?(?:\s*[*&]\s*|&&\s*|\*\*\s*|\s*\??(?:\[\s*,*\s*\])\s*|\??\s+)(?:const\s+)?[A-Za-z_]\w*\s*(?:[;=,(){\[:]|\bin\b|$))", RegexOptions.Compiled | RegexOptions.Multiline, Most);
        // "Foo::Bar", "Console.WriteLine(", "Color.FromArgb("
        private static readonly Regex Owner = new(@"(?<![\w.])(?:[A-Z]\w*\.)*?([A-Z]\w*)(?=::|\.[A-Z]\w*\s*\()", RegexOptions.Compiled, Most);
        // "class Foo : Bar, IBaz", "class Foo : public Bar"
        private static readonly Regex Bases = new(@"\b(?:class|struct|interface|record)\s+\w+(?:\s+final)?\s*(?:<[^>{\n]*>)?\s*:\s*([^{;\n]+)", RegexOptions.Compiled, Most);
        // inside < >: "List<Foo>", "unique_ptr<Foo>"
        private static readonly Regex Generic = new(@"<\s*(?:const\s+)?([A-Z]\w*)(?=\s*[*&,>\[?])", RegexOptions.Compiled, Most);
        private static readonly Regex Called = new(@"([A-Za-z_]\w*)(?=\s*(?:<[\w\s:,.*&\[\]?]{1,60}>)?\()", RegexOptions.Compiled, Most);

        /// <summary>Hits in order, never overlapping. A name that looks like both ("new Foo(") is a type.</summary>
        public static List<Hit> Find(string text)
        {
            var found = new SortedDictionary<int, Hit>();
            if (string.IsNullOrEmpty(text)) return new List<Hit>();
            void Add(Group g, bool type)
            {
                if (!g.Success || g.Length == 0) return;
                if (found.TryGetValue(g.Index, out var old) && (old.IsType || !type)) return;
                found[g.Index] = new Hit(g.Index, g.Length, type);
            }
            try
            {
                foreach (Match m in Called.Matches(text)) Add(m.Groups[1], false);
                foreach (Match m in Named.Matches(text)) Add(m.Groups[1], true);
                foreach (Match m in Declared.Matches(text)) Add(m.Groups[1], true);
                foreach (Match m in Owner.Matches(text)) Add(m.Groups[1], true);
                foreach (Match m in Generic.Matches(text)) Add(m.Groups[1], true);
                foreach (Match m in Bases.Matches(text))
                    foreach (Match w in Word.Matches(m.Groups[1].Value))
                        if (char.IsUpper(w.Value[0])) found[m.Groups[1].Index + w.Index] = new Hit(m.Groups[1].Index + w.Index, w.Length, true);
            }
            catch (RegexMatchTimeoutException) { /* what was found so far is fine */ }
            return found.Values.ToList();
        }
    }
}
