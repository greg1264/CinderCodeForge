// CinderCode Forge - Copyright (C) 2026 Gform
// SPDX-License-Identifier: GPL-3.0-or-later. Additional terms (keep the credit, mark changes): see NOTICE.md

using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace CppSnippetPad
{
    /// <summary>
    /// Reads llama-server's log lines (wording of build b13023) and says what the server is doing,
    /// for the AI tab's status line: Starting the server..., Loading model..., Cindering... 74%, ...
    /// A line it doesn't know returns null (the status stays as it is).
    /// </summary>
    internal static class ServerProgress
    {
        public enum Phase { Starting, LoadingModel, LoadingVision, WarmingUp, Ready, CinderStart, Cindering, Generating, Released, Stopped }

        public sealed class Update
        {
            public Phase Phase;
            public double Progress;        // Cindering: 0..1 of the question read in
            public double Seconds;         // Cindering: seconds so far (the server's own count)
            public int Tokens;             // Cindering: tokens read so far / Generating: tokens written
            public double TokensPerSecond;
        }

        private static readonly Regex PromptLine = new(
            @"prompt processing, n_tokens =\s*(\d+), progress =\s*([\d.]+), t =\s*([\d.]+) s / ([\d.]+) tokens per second",
            RegexOptions.Compiled);
        private static readonly Regex GenLine = new(@"n_gen =\s*(\d+), tg =\s*([\d.]+) t/s", RegexOptions.Compiled);

        public static Update Parse(string line)
        {
            if (string.IsNullOrEmpty(line)) return null;
            if (line.StartsWith("> ", StringComparison.Ordinal) || line.Contains("llama_server: initializing"))
                return new Update { Phase = Phase.Starting };
            if (line.Contains("[llama-server stopped]")) return new Update { Phase = Phase.Stopped };
            if (line.Contains("load_model: loading model")) return new Update { Phase = Phase.LoadingModel };
            // the picture reader (mmproj) is loaded between these lines and "loaded multimodal model"
            if (line.Contains("load_hparams:") || line.Contains("clip_model_loader")) return new Update { Phase = Phase.LoadingVision };
            if (line.Contains("loaded multimodal model") || line.Contains("load_model: initializing")) return new Update { Phase = Phase.WarmingUp };
            if (line.Contains("server_run_i: model loaded") || line.Contains("listening on http")) return new Update { Phase = Phase.Ready };
            if (line.Contains("| processing task")) return new Update { Phase = Phase.CinderStart };
            var m = PromptLine.Match(line);
            if (m.Success)
                return new Update
                {
                    Phase = Phase.Cindering,
                    Tokens = int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture),
                    Progress = Num(m.Groups[2].Value),
                    Seconds = Num(m.Groups[3].Value),
                    TokensPerSecond = Num(m.Groups[4].Value),
                };
            m = GenLine.Match(line);
            if (m.Success)
                return new Update
                {
                    Phase = Phase.Generating,
                    Tokens = int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture),
                    TokensPerSecond = Num(m.Groups[2].Value),
                };
            if (line.Contains("| stop processing")) return new Update { Phase = Phase.Released };
            return null;
        }

        private static double Num(string s) =>
            double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out double d) ? d : 0;

        /// <summary>"about 40 s left" / "about 2 min left" from the server's own progress and time, or "" when it can't tell yet.</summary>
        public static string TimeLeft(double progress, double seconds)
        {
            if (progress <= 0.02 || progress >= 1.0 || seconds <= 0) return "";
            double left = seconds * (1.0 - progress) / progress;
            if (left < 5) return "almost done";
            if (left < 90) return "about " + (int)Math.Round(left / 5.0) * 5 + " s left";
            return "about " + (int)Math.Round(left / 60.0) + " min left";
        }

        public static string Clock(double seconds)
        {
            int s = Math.Max(0, (int)seconds);
            return s < 60 ? s + " s" : (s / 60) + ":" + (s % 60).ToString("00");
        }
    }
}
