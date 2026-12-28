// CinderCode Forge - Copyright (C) 2026 Gform
// SPDX-License-Identifier: GPL-3.0-or-later. Additional terms (keep the credit, mark changes): see NOTICE.md

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace CppSnippetPad
{
    /// <summary>
    /// Writes each AI question to a plain-text log, for diagnosing answers:
    ///   %AppData%\CppSnippetPad\logs\ai-YYYY-MM-DD.log  (one file per day, kept 30 days)
    /// One block per question: header (time, model, server, thinking level), the app's notes in order,
    /// then THINKING and ANSWER for every round (first answer, self-check fix, edit fix...), then a finish line.
    /// "Log full prompt" (off by default) also writes what was sent to the model (question + code + guide).
    /// Pictures are logged by name only. Everything here runs on the UI thread; the lock is only a safety net.
    /// </summary>
    internal static class AiLog
    {
        public const int KeepDays = 30;

        private static string AppFolder =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "CppSnippetPad");

        public static string Folder => Path.Combine(AppFolder, "logs");

        /// <summary>AI > Model > Log answers to file (on by default).</summary>
        public static bool Enabled
        {
            get => ReadSetting("ai-log.txt") != "off";
            set => WriteSetting("ai-log.txt", value ? "on" : "off");
        }

        /// <summary>AI > Model > Log full prompt (off by default: big files, and your code would be in them).</summary>
        public static bool FullPrompt
        {
            get => ReadSetting("ai-log-full.txt") == "on";
            set => WriteSetting("ai-log-full.txt", value ? "on" : "off");
        }

        private enum Kind { Note, Thinking, Answer, Prompt }

        private sealed class Part
        {
            public Kind Kind;
            public string Title;
            public readonly StringBuilder Text = new();
        }

        private static readonly object _lock = new();
        private static List<Part> _parts;          // null = no question being logged
        private static string _header;
        private static DateTime _started;
        private static string _round = "answer";
        private static bool _cleanedUp;

        public static bool Active { get { lock (_lock) return _parts != null; } }

        /// <summary>Starts the block for one question (an unfinished earlier block is written first).</summary>
        public static void Start(string question, string header)
        {
            if (!Enabled) return;
            if (Active) Finish("(not finished: a new question started)");
            lock (_lock)
            {
                _parts = new List<Part>();
                _started = DateTime.Now;
                _round = "answer";
                var sb = new StringBuilder();
                sb.Append('#', 72).Append('\n');
                sb.Append(_started.ToString("yyyy-MM-dd HH:mm:ss")).Append("  |  CinderCode Forge v").Append(MainForm.AppVersion).Append('\n');
                if (!string.IsNullOrWhiteSpace(header)) sb.Append(header.TrimEnd()).Append('\n');
                sb.Append("Question: ").Append((question ?? "").Trim()).Append('\n');
                sb.Append('#', 72).Append('\n');
                _header = sb.ToString();
            }
        }

        /// <summary>A new round of the model answering (the first answer, a self-check fix, an edit fix...).</summary>
        public static void Round(string title)
        {
            lock (_lock) { if (_parts != null) _round = title; }
        }

        public static void Note(string text) => Add(Kind.Note, null, text);

        public static void Thinking(string text) => Add(Kind.Thinking, _round, text);

        public static void Answer(string text) => Add(Kind.Answer, _round, text);

        /// <summary>What was sent to the model (only when Log full prompt is on).</summary>
        public static void Prompt(string title, string text)
        {
            if (!FullPrompt) return;
            Add(Kind.Prompt, title, text);
        }

        private static void Add(Kind kind, string title, string text)
        {
            if (string.IsNullOrEmpty(text)) return;
            lock (_lock)
            {
                if (_parts == null) return;
                var last = _parts.Count > 0 ? _parts[^1] : null;
                if (last != null && last.Kind == kind && last.Title == title && kind != Kind.Prompt)
                    last.Text.Append(text);   // same kind, same round: join
                else
                {
                    var p = new Part { Kind = kind, Title = title };
                    p.Text.Append(text);
                    _parts.Add(p);
                }
            }
        }

        /// <summary>
        /// Writes the block to today's file and ends it. status: "answered", "stopped", ...
        /// Returns null when written (or nothing to write), else why it couldn't be written.
        /// </summary>
        public static string Finish(string status)
        {
            string text;
            lock (_lock)
            {
                if (_parts == null) return null;
                var sb = new StringBuilder();
                sb.Append('\n').Append(_header);
                int thinkWords = 0, answerWords = 0;
                foreach (var p in _parts)
                {
                    string body = p.Text.ToString().Replace("\r\n", "\n").Trim('\n', ' ');
                    if (body.Length == 0) continue;
                    if (p.Kind == Kind.Thinking) thinkWords += Words(body);
                    if (p.Kind == Kind.Answer) answerWords += Words(body);
                    switch (p.Kind)
                    {
                        case Kind.Note: sb.Append("\n----- app -----\n"); break;
                        case Kind.Thinking: sb.Append("\n===== THINKING (").Append(p.Title).Append(") =====\n"); break;
                        case Kind.Answer: sb.Append("\n===== ANSWER (").Append(p.Title).Append(") =====\n"); break;
                        case Kind.Prompt: sb.Append("\n===== SENT TO THE MODEL: ").Append(p.Title).Append(" =====\n"); break;
                    }
                    sb.Append(body).Append('\n');
                }
                double secs = (DateTime.Now - _started).TotalSeconds;
                sb.Append("\n----- finished: ").Append(status).Append(", ").Append(secs.ToString("0.0")).Append(" s, thinking ")
                  .Append(thinkWords).Append(" words, answer ").Append(answerWords).Append(" words -----\n");
                text = sb.ToString();
                _parts = null;
            }
            try
            {
                Directory.CreateDirectory(Folder);
                CleanUpOnce();
                File.AppendAllText(Path.Combine(Folder, "ai-" + DateTime.Now.ToString("yyyy-MM-dd") + ".log"),
                                   text.Replace("\n", Environment.NewLine), new UTF8Encoding(false));
                return null;
            }
            catch (Exception ex) { return ex.Message; }
        }

        /// <summary>Deletes ai-*.log files older than KeepDays (once per run).</summary>
        private static void CleanUpOnce()
        {
            if (_cleanedUp) return;
            _cleanedUp = true;
            try
            {
                var cutoff = DateTime.Now.AddDays(-KeepDays);
                foreach (var f in Directory.GetFiles(Folder, "ai-*.log"))
                    if (File.GetLastWriteTime(f) < cutoff) File.Delete(f);
            }
            catch { /* old logs staying is harmless */ }
        }

        private static int Words(string text) =>
            string.IsNullOrEmpty(text) ? 0 : text.Split(new[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries).Length;

        private static string ReadSetting(string name)
        {
            try { string f = Path.Combine(AppFolder, name); return File.Exists(f) ? File.ReadAllText(f).Trim() : ""; }
            catch { return ""; }
        }

        private static void WriteSetting(string name, string value)
        {
            try { Directory.CreateDirectory(AppFolder); File.WriteAllText(Path.Combine(AppFolder, name), value); }
            catch { /* the setting just isn't remembered */ }
        }
    }
}
