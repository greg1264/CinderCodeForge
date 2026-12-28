// CinderCode Forge - Copyright (C) 2026 Gform
// SPDX-License-Identifier: GPL-3.0-or-later. Additional terms (keep the credit, mark changes): see NOTICE.md

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace CppSnippetPad
{
    /// <summary>
    /// An answer that was cut off at the length limit goes on in a next part (2.46). Pure text work: where the first part really ends
    /// (its last whole line, inside which file), what to ask, and how the next part joins on. Models like to start a next part with
    /// a new ``` line, with the last lines again, or with the whole file again: all three are handled.
    /// </summary>
    internal sealed class AnswerParts
    {
        public const int MaxParts = 8;
        private const int HeadLines = 14;      // the start of a part is held back this long, to see how it begins

        private static readonly Regex FenceRx = new(@"^\s*```\s*([\w+#.-]*)");

        /// <summary>The whole lines so far.</summary>
        public string Text { get; private set; } = "";
        /// <summary>The first line of the file block it stopped in ("// player.js"), null when it stopped between blocks.</summary>
        public string OpenFile { get; private set; }
        public bool InBlock { get; private set; }
        private int _blockStart;               // where the code of the open block starts in Text

        private readonly StringBuilder _head = new();
        private bool _joined = true;

        public AnswerParts(string firstPart) { Text = WholeLines(firstPart ?? ""); Look(); }

        /// <summary>The text up to its last line end: a line that was cut in the middle is written again by the next part.</summary>
        private static string WholeLines(string s)
        {
            s = s.Replace("\r\n", "\n");
            int nl = s.LastIndexOf('\n');
            return nl < 0 ? "" : s.Substring(0, nl + 1);
        }

        private void Look()
        {
            InBlock = false; OpenFile = null; _blockStart = 0;
            int at = 0;
            foreach (string line in Text.Split('\n'))
            {
                int next = Math.Min(Text.Length, at + line.Length + 1);
                if (FenceRx.IsMatch(line)) { InBlock = !InBlock; _blockStart = next; OpenFile = null; }
                else if (InBlock && OpenFile == null && line.Trim().Length > 0) OpenFile = line.Trim();
                at = next;
            }
            if (!InBlock) OpenFile = null;
        }

        /// <summary>What the model is told: go on from the last whole line.</summary>
        public string Ask()
        {
            var last = Text.TrimEnd('\n').Split('\n').Reverse().Take(4).Reverse();
            var sb = new StringBuilder("Your answer was cut off at the length limit. Everything up to its last whole line is KEPT, so go on from exactly there. ");
            if (InBlock)
                sb.Append("You are in the middle of the code block that starts with \"").Append(OpenFile ?? "").Append("\". The block is still open: don't write a new ``` line and don't start the file again. ")
                  .Append("The kept text ends with these lines:\n").Append(string.Join("\n", last))
                  .Append("\nYour first line is the line that comes right after them. Finish this file, close the block with ```, then write the files that are still missing.");
            else
                sb.Append("The kept text ends with these lines:\n").Append(string.Join("\n", last)).Append("\nWrite what is still missing.");
            return sb.Append(" No introduction, no tool calls, nothing twice.").ToString();
        }

        public void StartPart() { _head.Clear(); _joined = false; }

        /// <summary>A piece of the next part. Returns the text to show (empty while its start is still held back).</summary>
        public string Add(string piece)
        {
            if (_joined) { Text += piece; return piece; }
            _head.Append(piece);
            return _head.ToString().Count(c => c == '\n') >= HeadLines ? Join() : "";
        }

        /// <summary>The part is over. cut: at the length limit again. Returns the text still to show.</summary>
        public string EndPart(bool cut)
        {
            string show = _joined ? "" : Join();
            Text = Text.Replace("\r\n", "\n");
            if (cut) Text = WholeLines(Text);
            Look();
            if (!cut && InBlock) { string end = (Text.EndsWith("\n") ? "" : "\n") + "```\n"; Text += end; show += end; Look(); }
            return show;
        }

        private string Join()
        {
            _joined = true;
            string head = _head.ToString().Replace("\r\n", "\n");
            _head.Clear();
            var lines = head.Split('\n').ToList();
            string show = "";

            if (DropRepeat(lines, 2)) { }
            else if (InBlock)
            {
                int fence = lines.FindIndex(l => FenceRx.IsMatch(l));
                bool opens = fence >= 0 && FenceRx.Match(lines[fence]).Groups[1].Length > 0;                 // ```js, not the ``` that closes the file
                string After(int i) => lines.Skip(i + 1).FirstOrDefault(l => l.Trim().Length > 0)?.Trim();
                if (opens && LooksLikeTalk(lines.Take(fence)))
                {
                    string first = After(fence);
                    lines.RemoveRange(0, fence + 1);                                                          // a new ``` line in an open block (and "Continuing:" above it)
                    if (OpenFile != null && first != OpenFile && IsNameLine(first) && IsNameLine(OpenFile))   // the next file already: close this one
                        lines.InsertRange(0, new[] { "```", "", "```" + FenceTag(head) });
                }
                else if (fence < 0 || !opens)
                {
                    // "```" as the very first line and code after it: a new block without a language, not the end of this one
                    int f = lines.FindIndex(l => l.Trim().Length > 0);
                    if (f >= 0 && f == fence && f + 1 < lines.Count && (After(f) == OpenFile || LooksLikeCode(lines[f + 1]))) lines.RemoveRange(0, f + 1);
                }
                string top = lines.FirstOrDefault(l => l.Trim().Length > 0)?.Trim();
                if (OpenFile != null && top == OpenFile && IsNameLine(OpenFile))
                {
                    // the whole file again: this copy replaces the unfinished one
                    Text = Text.Substring(0, _blockStart);
                    while (lines.Count > 0 && lines[0].Trim().Length == 0) lines.RemoveAt(0);
                    show = "```\n\n```\n";                                                                    // on the screen the unfinished copy is already there
                    string whole = string.Join("\n", lines);
                    Text += whole;
                    return show + whole;
                }
            }
            DropRepeat(lines, 1);
            string rest = string.Join("\n", lines);
            Text += rest;
            return show + rest;
        }

        /// <summary>The last lines again at the start of the part: left out.</summary>
        private bool DropRepeat(List<string> lines, int atLeast)
        {
            var have = Text.TrimEnd('\n').Split('\n');
            int skip = lines.TakeWhile(l => l.Trim().Length == 0).Count();
            for (int k = Math.Min(have.Length, lines.Count - skip - 1); k >= atLeast; k--)
            {
                bool same = true, real = false;
                for (int i = 0; i < k && same; i++)
                {
                    string a = have[have.Length - k + i].TrimEnd(), b = lines[skip + i].TrimEnd();
                    same = a == b;
                    if (a.Count(char.IsLetterOrDigit) >= 3) real = true;       // "}" after "}" is just code
                }
                if (same && !real) real = k > 1 && have.Skip(have.Length - k).Select(l => l.TrimEnd()).Distinct().Count() > 1;   // "    }", "}": closing twice in the same way is a repeat
                if (!same || !real) continue;
                lines.RemoveRange(0, skip + k);
                for (int blank = Text.Length - Text.TrimEnd('\n').Length - 1; blank > 0 && lines.Count > 1 && lines[0].Trim().Length == 0; blank--) lines.RemoveAt(0);
                return true;
            }
            return false;
        }

        private static string FenceTag(string head) => head.Split('\n').Select(l => FenceRx.Match(l)).First(m => m.Success).Groups[1].Value;
        private static bool IsNameLine(string l) => l != null && Regex.IsMatch(l, @"^(?://|#|--|<!--|/\*)\s*[\w][\w\-./\\ ]*\.\w{1,8}\s*(?:-->|\*/)?$");
        private static bool LooksLikeCode(string l) => l.Trim().Length > 0 && !l.TrimStart().StartsWith("```") && (char.IsWhiteSpace(l[0]) || Regex.IsMatch(l.TrimEnd(), @"[;{},(]$|^[}\])]"));
        private static bool LooksLikeTalk(IEnumerable<string> before) => before.All(l => l.Trim().Length == 0 || Regex.IsMatch(l.Trim(), @"^[A-Z*#(].*[:.)*…]$") && !l.Contains(';') && !l.Contains('{'));
    }
}
