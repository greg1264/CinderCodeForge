// CinderCode Forge - Copyright (C) 2026 Gform
// SPDX-License-Identifier: GPL-3.0-or-later. Additional terms (keep the credit, mark changes): see NOTICE.md

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CppSnippetPad
{
    /// <summary>
    /// Splits a real component .h / .cpp into ordered blocks for Code Puzzle.
    /// Uses the file text as-is. Does not invent GUIDs or engine code.
    /// </summary>
    public static class ComponentSplitter
    {
        public sealed class Piece
        {
            public string Title;
            public string Tip;
            public string Code;
        }

        public static List<Piece> SplitHeader(string text, string fileName)
        {
            var lines = SplitLines(text);
            int inc = LastInclude(lines);
            if (inc < 0) return EvenSplit(lines, fileName, true);

            var pieces = new List<Piece>();
            pieces.Add(Make("Includes",
                "Top of the header. #pragma once and the includes this component needs.",
                Join(lines, 0, inc + 1)));

            int reflect = IndexOf(lines, "ReflectType", inc + 1);
            int members = IndexOf(lines, "AddMember", inc + 1);
            int process = IndexOf(lines, "ProcessEvent", inc + 1);

            if (reflect >= 0)
            {
                int reflectEnd = BraceEnd(lines, reflect);
                int classEnd = reflectEnd;
                if (members >= 0 && members < reflectEnd)
                {
                    pieces.Add(Make("Class + ReflectType",
                        "The class and how Schematyc learns it: GUID, category, label, flags.",
                        Join(lines, inc + 1, members)));
                    pieces.Add(Make("Editor members",
                        "AddMember lines. These are the fields the editor can edit. Closes ReflectType.",
                        Join(lines, members, reflectEnd + 1)));
                    classEnd = reflectEnd;
                }
                else
                {
                    pieces.Add(Make("Class + ReflectType",
                        "The class and ReflectType — how Schematyc sees this component.",
                        Join(lines, inc + 1, reflectEnd + 1)));
                    classEnd = reflectEnd;
                }

                if (process >= 0 && process > classEnd)
                {
                    int body = IndexOf(lines, "if (", process);
                    if (body < 0) body = IndexOf(lines, "if(", process);
                    int procEnd = BraceEnd(lines, process);
                    if (body > process && body < procEnd)
                    {
                        pieces.Add(Make("Events",
                            "Initialize, GetEventMask and the start of ProcessEvent. This is the hook that runs each frame.",
                            Join(lines, classEnd + 1, body)));
                        pieces.Add(Make("The work",
                            "What the component does on Update. Closes ProcessEvent.",
                            Join(lines, body, procEnd + 1)));
                        if (procEnd + 1 < lines.Count)
                            pieces.Add(Make("Setters and data",
                                "Public setters and the member data the rest of the class uses.",
                                Join(lines, procEnd + 1, lines.Count)));
                    }
                    else
                    {
                        pieces.Add(Make("Events and work",
                            "ProcessEvent and whatever the component does each frame.",
                            Join(lines, classEnd + 1, lines.Count)));
                    }
                }
                else if (classEnd + 1 < lines.Count)
                {
                    pieces.Add(Make("Rest of the class",
                        "Methods and data after ReflectType.",
                        Join(lines, classEnd + 1, lines.Count)));
                }
            }
            else
            {
                pieces.AddRange(EvenSplit(lines.Skip(inc + 1).ToList(), fileName, true));
            }

            return pieces.Where(p => !string.IsNullOrWhiteSpace(p.Code)).ToList();
        }

        public static List<Piece> SplitSource(string text, string fileName)
        {
            var lines = SplitLines(text);
            int inc = LastInclude(lines);
            if (inc < 0) return EvenSplit(lines, fileName, false);

            var pieces = new List<Piece>();
            pieces.Add(Make("Includes",
                "Top of the .cpp. The precompiled header and this component's header.",
                Join(lines, 0, inc + 1)));

            var funcStarts = new List<int>();
            for (int i = inc + 1; i < lines.Count; i++)
                if (lines[i].Contains("SCHEMATYC_MAKE_ENV_FUNCTION"))
                    funcStarts.Add(BlockStart(lines, i));

            if (funcStarts.Count == 0)
            {
                pieces.AddRange(EvenSplit(lines.Skip(inc + 1).ToList(), fileName, false));
                return pieces.Where(p => !string.IsNullOrWhiteSpace(p.Code)).ToList();
            }

            pieces.Add(Make("Register component",
                "Opens the registration function and registers the component type so Schematyc can create it.",
                Join(lines, inc + 1, funcStarts[0])));

            for (int f = 0; f < funcStarts.Count; f++)
            {
                int start = funcStarts[f];
                int end = BraceEnd(lines, start) + 1;
                string name = FunctionName(lines, start, end);
                pieces.Add(Make(name,
                    "A Schematyc function node. Its GUID is its own. BindInput uses the same short id as the header member.",
                    Join(lines, start, end)));
            }

            int after = BraceEnd(lines, funcStarts[funcStarts.Count - 1]) + 1;
            if (after < lines.Count)
                pieces.Add(Make("Auto-register",
                    "Closes the scopes and CRY_STATIC_AUTO_REGISTER_FUNCTION so the component appears when the game starts.",
                    Join(lines, after, lines.Count)));

            return pieces.Where(p => !string.IsNullOrWhiteSpace(p.Code)).ToList();
        }


        /// <summary>
        /// Splits a C# file into ordered blocks for Code Puzzle.
        /// Uses the file text as-is. Does not invent code.
        /// </summary>
        public static List<Piece> SplitCSharp(string text, string fileName)
        {
            var lines = SplitLines(text);
            if (lines.Count == 0) return new List<Piece>();

            var pieces = new List<Piece>();

            // top: usings and leading comments
            int usingEnd = -1;
            for (int i = 0; i < lines.Count; i++)
            {
                var t = lines[i].TrimStart();
                if (t.StartsWith("using ") || t.StartsWith("#nullable") || t.StartsWith("//") || t.Length == 0)
                    usingEnd = i;
                else
                    break;
            }
            if (usingEnd >= 0)
                pieces.Add(Make("Usings",
                    "Top of the file. using directives and leading comments.",
                    Join(lines, 0, usingEnd + 1)));

            int start = usingEnd + 1;

            // namespace wraps the types: keep it as its own piece, then split types inside it
            int ns = -1;
            for (int i = start; i < lines.Count; i++)
                if (lines[i].TrimStart().StartsWith("namespace ")) { ns = i; break; }

            int searchFrom = start;
            int searchTo = lines.Count;
            if (ns >= 0)
            {
                pieces.Add(Make("Namespace",
                    "The namespace that wraps the types in this file.",
                    Join(lines, start, ns + 1)));
                searchFrom = ns + 1;
                int nsEnd = BraceEnd(lines, ns);
                searchTo = nsEnd;   // don't include the closing brace of the namespace
            }

            var typeStarts = FindTypeStarts(lines, searchFrom, searchTo);

            if (typeStarts.Count == 0)
            {
                if (searchFrom < searchTo)
                    pieces.AddRange(EvenSplit(lines.GetRange(searchFrom, searchTo - searchFrom), fileName, false));
                if (ns >= 0 && searchTo < lines.Count)
                    pieces.Add(Make("Namespace end", "Closes the namespace.", Join(lines, searchTo, lines.Count)));
                return pieces.Where(p => !string.IsNullOrWhiteSpace(p.Code)).ToList();
            }

            for (int t = 0; t < typeStarts.Count; t++)
            {
                int from = typeStarts[t];
                int braceEnd = BraceEnd(lines, from);
                int to = braceEnd + 1;
                if (t + 1 < typeStarts.Count && typeStarts[t + 1] < to)
                    to = typeStarts[t + 1];

                string title = TypeName(lines, from);
                // large type: split its methods into their own blocks
                var methods = FindMethodStarts(lines, from + 1, to - 1);
                if (methods.Count >= 2)
                {
                    pieces.Add(Make(title + " start",
                        "The type declaration and anything before the first method.",
                        Join(lines, from, methods[0])));
                    for (int m = 0; m < methods.Count; m++)
                    {
                        int mFrom = methods[m];
                        int mTo = (m + 1 < methods.Count) ? methods[m + 1] : to;
                        int mEnd = BraceEnd(lines, mFrom);
                        if (mEnd + 1 < mTo) mTo = mEnd + 1;
                        pieces.Add(Make(MethodName(lines, mFrom),
                            "A method of " + title + ". Place it in order.",
                            Join(lines, mFrom, mTo)));
                    }
                    if (methods[methods.Count - 1] < to)
                    {
                        int after = BraceEnd(lines, methods[methods.Count - 1]) + 1;
                        if (after < to)
                            pieces.Add(Make(title + " end", "Closes " + title + ".", Join(lines, after, to)));
                    }
                }
                else
                {
                    pieces.Add(Make(title,
                        "Type declaration and its members. Place it in order.",
                        Join(lines, from, to)));
                }
            }

            if (ns >= 0 && searchTo < lines.Count)
                pieces.Add(Make("Namespace end", "Closes the namespace.", Join(lines, searchTo, lines.Count)));

            return pieces.Where(p => !string.IsNullOrWhiteSpace(p.Code)).ToList();
        }

        private static bool IsTypeLine(string t)
        {
            // strip modifiers so "public static class X" and "class X" both match
            var parts = t.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < parts.Length; i++)
            {
                string w = parts[i];
                if (w == "class" || w == "record" || w == "struct" || w == "interface" || w == "enum")
                    return i + 1 < parts.Length;
            }
            return false;
        }

        private static List<int> FindTypeStarts(List<string> lines, int from, int to)
        {
            var starts = new List<int>();
            int baseDepth = 0;
            // depth relative to the search range (0 = top of namespace body or file)
            int depth = 0;
            for (int i = from; i < to && i < lines.Count; i++)
            {
                string t = lines[i].TrimStart();
                if (depth == 0 && IsTypeLine(t))
                    starts.Add(i);
                foreach (char c in lines[i])
                {
                    if (c == '{') depth++;
                    else if (c == '}') depth--;
                }
                if (depth < 0) depth = 0;
            }
            return starts;
        }

        private static List<int> FindMethodStarts(List<string> lines, int from, int to)
        {
            var starts = new List<int>();
            int depth = 0;
            for (int i = from; i < to && i < lines.Count; i++)
            {
                string t = lines[i].TrimStart();
                // a method-ish line at depth 0 of the type body, followed later by a brace
                if (depth == 0 && LooksLikeMethod(t))
                    starts.Add(i);
                foreach (char c in lines[i])
                {
                    if (c == '{') depth++;
                    else if (c == '}') depth--;
                }
                if (depth < 0) depth = 0;
            }
            return starts;
        }

        private static bool LooksLikeMethod(string t)
        {
            if (t.Length == 0 || t.StartsWith("//") || t.StartsWith("[")) return false;
            if (t.Contains("=") && !t.Contains("(")) return false;   // field
            if (!t.Contains("(")) return false;
            // skip property accessors written as get/set on one line
            if (t.StartsWith("get ") || t.StartsWith("set ") || t == "get;" || t == "set;") return false;
            return true;
        }

        private static string MethodName(List<string> lines, int line)
        {
            string t = lines[line].Trim();
            int paren = t.IndexOf('(');
            if (paren <= 0) return "Method";
            string before = t.Substring(0, paren).Trim();
            var parts = before.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            return parts.Length == 0 ? "Method" : parts[parts.Length - 1];
        }

        private static string TypeName(List<string> lines, int line)
        {
            string t = lines[line].Trim();
            // grab the word after class/record/struct/interface/enum
            var parts = t.Split(new[] { ' ', '	', ':', '<', '(' }, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < parts.Length - 1; i++)
            {
                string w = parts[i];
                if (w == "class" || w == "record" || w == "struct" || w == "interface" || w == "enum")
                    return parts[i + 1];
            }
            return "Type";
        }

        private static Piece Make(string title, string tip, string code) =>
            new() { Title = title, Tip = tip, Code = code.TrimEnd() };

        private static List<string> SplitLines(string text) =>
            text.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n').ToList();

        private static string Join(List<string> lines, int from, int to)
        {
            from = Math.Max(0, from);
            to = Math.Min(lines.Count, to);
            if (to <= from) return "";
            return string.Join("\r\n", lines.GetRange(from, to - from));
        }

        private static int LastInclude(List<string> lines)
        {
            int last = -1;
            for (int i = 0; i < lines.Count; i++)
            {
                var t = lines[i].TrimStart();
                if (t.StartsWith("#include") || t.StartsWith("#pragma")) last = i;
                else if (last >= 0 && t.Length > 0 && !t.StartsWith("//")) break;
            }
            return last;
        }

        private static int IndexOf(List<string> lines, string needle, int from)
        {
            for (int i = from; i < lines.Count; i++)
                if (lines[i].Contains(needle)) return i;
            return -1;
        }

        private static int BraceEnd(List<string> lines, int from)
        {
            int depth = 0;
            bool seen = false;
            for (int i = from; i < lines.Count; i++)
            {
                foreach (char c in lines[i])
                {
                    if (c == '{') { depth++; seen = true; }
                    else if (c == '}') depth--;
                }
                if (seen && depth <= 0) return i;
            }
            return lines.Count - 1;
        }

        private static int BlockStart(List<string> lines, int funcLine)
        {
            for (int i = funcLine; i >= 0; i--)
                if (lines[i].TrimStart().StartsWith("{")) return i;
            return funcLine;
        }

        private static string FunctionName(List<string> lines, int from, int to)
        {
            for (int i = from; i < to && i < lines.Count; i++)
            {
                string line = lines[i];
                int q = line.LastIndexOf('"');
                if (q < 1) continue;
                int q2 = line.LastIndexOf('"', q - 1);
                if (q2 < 0 || q <= q2) continue;
                string name = line.Substring(q2 + 1, q - q2 - 1);
                if (name.Length > 0 && name.Length < 40 && !name.Contains(' ')) return name;
            }
            return "Function";
        }

        private static List<Piece> EvenSplit(List<string> lines, string fileName, bool header)
        {
            var nonEmpty = lines.Where(l => l.Trim().Length > 0).ToList();
            if (nonEmpty.Count == 0) return new List<Piece>();
            int parts = Math.Clamp(nonEmpty.Count / 8, 3, 6);
            int size = Math.Max(1, (int)Math.Ceiling(nonEmpty.Count / (double)parts));
            var pieces = new List<Piece>();
            for (int i = 0; i < nonEmpty.Count; i += size)
            {
                int n = pieces.Count + 1;
                pieces.Add(Make("Part " + n,
                    "Section " + n + " of " + fileName + ". Place it in order.",
                    string.Join("\r\n", nonEmpty.Skip(i).Take(size))));
            }
            return pieces;
        }
    }
}
