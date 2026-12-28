// CinderCode Forge - Copyright (C) 2026 Gform
// SPDX-License-Identifier: GPL-3.0-or-later. Additional terms (keep the credit, mark changes): see NOTICE.md

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace CppSnippetPad
{
    /// <summary>
    /// Dual mode: a second, small model (Qwen2.5-Coder 7B) runs on the CPU in its own llama-server and checks the big
    /// model's work: every agent step (in the background) and the final code (with the self-check). Only used when
    /// AI > Model > Dual mode is on AND "Deep reasoning" is ticked.
    ///
    /// A small model guesses wrong often, so nothing it says is trusted as it is:
    ///  - every finding must QUOTE the text it is about, and the quote must really be in that text;
    ///  - a "X has no Y" claim is dropped when the real SDK / engine index says X does have Y.
    /// What survives goes to the big model as a hint it has to check itself, never as an order.
    /// </summary>
    internal static class QwenMonitor
    {
        // ---------------------------------------------------------
        //  settings (%AppData%\CppSnippetPad\ai-monitor*.txt)
        // ---------------------------------------------------------
        private static string SettingsDir =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "CppSnippetPad");
        private static string Read(string name)
        {
            try { string f = Path.Combine(SettingsDir, name); return File.Exists(f) ? File.ReadAllText(f).Trim() : null; }
            catch { return null; }
        }
        private static void Write(string name, string value)
        {
            try { Directory.CreateDirectory(SettingsDir); File.WriteAllText(Path.Combine(SettingsDir, name), value ?? ""); }
            catch { /* not important */ }
        }

        /// <summary>AI > Model > Dual mode (the monitor only works when "Deep reasoning" is ticked too).</summary>
        public static bool Enabled
        {
            get => Read("ai-monitor.txt") == "on";
            set { Write("ai-monitor.txt", value ? "on" : "off"); if (!value) Stop(); }
        }

        /// <summary>The monitor's .gguf (default: the Qwen2.5-Coder 7B file of the model list).</summary>
        public static string ModelPath
        {
            get
            {
                string v = Read("ai-monitor-model.txt");
                if (!string.IsNullOrEmpty(v) && File.Exists(v)) return v;
                string listed = AiEngine.GetModelPath(AiEngine.Models[0]);
                if (!string.IsNullOrEmpty(listed) && File.Exists(listed)) return listed;
                string def = Path.Combine(AiEngine.DefaultModelFolder, AiEngine.Models[0].File);
                return File.Exists(def) ? def : null;
            }
            set { Write("ai-monitor-model.txt", value); Stop(); }
        }

        /// <summary>CPU threads for the monitor (the big model's experts use the CPU too: keep this small).</summary>
        public static int Threads
        {
            get => int.TryParse(Read("ai-monitor-threads.txt"), out int n) ? Math.Clamp(n, 1, 16) : 3;
            set { Write("ai-monitor-threads.txt", Math.Clamp(value, 1, 16).ToString()); Stop(); }
        }

        public const uint ContextSize = 8192;
        private const int StepMaterialChars = 6000;     // ~2000 tokens: a CPU model reads ~40-80 tokens/s
        private const int AnswerMaterialChars = 15000;  // ~5000 tokens
        private const int MaxKept = 5;

        // ---------------------------------------------------------
        //  the CPU server
        // ---------------------------------------------------------
        private static LlamaServer _server;
        private static readonly SemaphoreSlim _gate = new(1, 1);   // one request / start at a time

        public static bool IsRunning => _server != null && _server.IsReady && _server.IsRunning;
        public static string Status => _server == null ? "not started" : _server.IsReady ? "running on port " + _server.Port : "starting";

        /// <summary>Starts the monitor's llama-server on the CPU if it isn't running (about 10-30 s for a 7B file).</summary>
        public static async Task EnsureRunningAsync(IProgress<string> status, CancellationToken ct)
        {
            if (IsRunning) return;
            string model = ModelPath;
            if (model == null)
                throw new InvalidOperationException("the monitor model (Qwen2.5-Coder 7B .gguf) wasn't found: pick it in AI > Model > Monitor model file...");
            await _gate.WaitAsync(ct);
            try
            {
                if (IsRunning) return;
                _server?.Dispose();
                _server = new LlamaServer();
                await _server.StartAsync(new LlamaServer.StartOptions
                {
                    ModelPath = model,
                    ContextSize = ContextSize,
                    UseGpu = false,
                    Threads = Threads,
                    Plain = true,              // CPU only, no GPU device, no big-model options, any free port
                }, status, ct);
            }
            finally { _gate.Release(); }
        }

        public static void Stop()
        {
            try { _server?.Dispose(); } catch { }
            _server = null;
        }

        private static readonly LlamaServer.Sampling Calm = new() { Temperature = 0.2f, TopP = 0.9f, TopK = 40, MinP = 0.05f, RepeatPenalty = 1.05f };

        private static async Task<string> AskAsync(string system, string user, int maxTokens, CancellationToken ct)
        {
            await _gate.WaitAsync(ct);
            try
            {
                var server = _server;
                if (server == null || !server.IsReady) return "";
                var messages = new List<object>
                {
                    new Dictionary<string, object> { ["role"] = "system", ["content"] = system },
                    new Dictionary<string, object> { ["role"] = "user", ["content"] = user },
                };
                var sb = new StringBuilder();
                var state = new LlamaServer.AgentState();
                await foreach (var (_, text) in server.AgentStreamAsync(messages, null, Calm, maxTokens, state, ct))
                    sb.Append(text);
                return sb.ToString();
            }
            finally { _gate.Release(); }
        }

        // ---------------------------------------------------------
        //  what it is asked
        // ---------------------------------------------------------
        private const string Format =
            "Write each mistake on its own line, exactly like this:\n" +
            "MISTAKE: \"<words copied exactly from the text you check>\" -- <why it is wrong, one sentence>\n" +
            "Copy the quoted words character for character (a short piece is enough). At most 5 lines.\n" +
            "If nothing is clearly wrong, write only: NONE\n" +
            "Do not suggest style changes, renames or extra features. Do not repeat the code.";

        private const string StepSystem =
            "You check another AI's work, one step at a time. It is writing CRYENGINE 5.7 / Qt 5 C++ code and uses tools " +
            "to search and read the user's real files. Report only CLEAR mistakes in this step: a claim that contradicts " +
            "the tool results shown, a wrong file / class / function name compared with those results, or a plan that " +
            "ignores what the task asks. When unsure, it is not a mistake.\n" + Format;

        private const string AnswerSystem =
            "You check C++ code another AI wrote for CRYENGINE 5.7 (Sandbox editor plugins use Qt 5.12). Report only " +
            "mistakes that will not compile or that are wrong when it runs: a call to a function the class does not have, " +
            "a wrong type, a missing include, a deleted object used later, a widget deleted inside its own signal, a Qt " +
            "macro word (slots, signals, emit) used as a name, a variable used outside its scope. When unsure, it is not a mistake.\n" + Format;

        public sealed class Finding
        {
            public string Quote = "", Why = "";
            public string Dropped;     // why it was not kept (null = kept)
            public override string ToString() => "\"" + Quote + "\" -- " + Why;
        }

        /// <summary>One agent step: what the big model said, the tools it called and (the start of) what they returned.</summary>
        public static string StepMaterial(string task, int step, string said, IEnumerable<(string name, string args, string result)> calls)
        {
            var sb = new StringBuilder();
            sb.Append("TASK: ").Append(Cut(task, 600)).Append("\n\nSTEP ").Append(step).Append(" - the AI wrote:\n")
              .Append(string.IsNullOrWhiteSpace(said) ? "(nothing)" : Cut(said, 2000)).Append("\n");
            foreach (var c in calls)
            {
                sb.Append("\nTOOL ").Append(c.name).Append(' ').Append(Cut(c.args, 300)).Append("\nRESULT:\n").Append(Cut(c.result, 1200)).Append('\n');
                if (sb.Length > StepMaterialChars) break;
            }
            return Cut(sb.ToString(), StepMaterialChars);
        }

        /// <summary>Checks one agent step. The quotes must be in what the AI itself wrote (its text or tool arguments).</summary>
        public static async Task<List<Finding>> ReviewStepAsync(string material, string aiOwnText, CancellationToken ct)
        {
            string reply = await AskAsync(StepSystem, material, 400, ct);
            var found = Parse(reply);
            Verify(found, aiOwnText);
            return found;
        }

        /// <summary>Checks the final code. The quotes must be in that code.</summary>
        public static async Task<List<Finding>> ReviewAnswerAsync(string task, IReadOnlyList<(string name, string code)> files, CancellationToken ct)
        {
            var sb = new StringBuilder();
            sb.Append("TASK: ").Append(Cut(task ?? "", 600)).Append("\n\nTHE CODE:\n");
            foreach (var f in files) sb.Append("\n// ===== ").Append(f.name).Append(" =====\n").Append(f.code).Append('\n');
            string material = Cut(sb.ToString(), AnswerMaterialChars);
            string reply = await AskAsync(AnswerSystem, material, 500, ct);
            var found = Parse(reply);
            Verify(found, string.Join("\n", files.Select(f => f.code)));
            return found;
        }

        // ---------------------------------------------------------
        //  reading and checking what it says
        // ---------------------------------------------------------
        private static readonly Regex LineRx = new(@"^\s*[-*\d.)\s]*MISTAKE\s*:\s*[""“'`](.+?)[""”'`]\s*(?:--|—|–|:|-)\s*(.+)$",
                                                   RegexOptions.Multiline | RegexOptions.IgnoreCase);

        public static List<Finding> Parse(string reply)
        {
            var list = new List<Finding>();
            foreach (Match m in LineRx.Matches(reply ?? ""))
            {
                var f = new Finding { Quote = m.Groups[1].Value.Trim(), Why = m.Groups[2].Value.Trim() };
                if (!list.Any(x => x.Quote == f.Quote)) list.Add(f);
                if (list.Count >= 10) break;
            }
            return list;
        }

        private static readonly Regex MissingWords = new(@"\b(has no|have no|doesn'?t have|does not have|no member|not a member|doesn'?t exist|does not exist|no such|undefined|undeclared|unknown)\b",
                                                         RegexOptions.IgnoreCase);
        private static readonly Regex ScopedRx = new(@"\b([A-Z]\w*)\s*::\s*(\w+)");
        private static readonly Regex HasNoRx = new(@"\b([A-Z]\w*)\s+(?:has no|doesn'?t have|does not have)\s+(?:a |an |the )?(?:member |method |function )?[""'`]?(\w+)", RegexOptions.IgnoreCase);

        /// <summary>Marks findings that can't be trusted: quote not in the text, or a "has no" claim the real index disproves.</summary>
        public static void Verify(List<Finding> found, string text)
        {
            string hay = Squash(text);
            var api = ApiIndex.Current;
            int kept = 0;
            foreach (var f in found)
            {
                string q = Squash(f.Quote);
                if (q.Length < 6) { f.Dropped = "quote too short"; continue; }
                if (!hay.Contains(q, StringComparison.Ordinal)) { f.Dropped = "quote is not in the text"; continue; }
                if (api != null && MissingWords.IsMatch(f.Why))
                {
                    string both = f.Quote + " " + f.Why;
                    var pairs = ScopedRx.Matches(both).Select(m => (m.Groups[1].Value, m.Groups[2].Value))
                                .Concat(HasNoRx.Matches(both).Select(m => (m.Groups[1].Value, m.Groups[2].Value)));
                    foreach (var (cls, member) in pairs)
                    {
                        var r = api.Lookup(cls, member, true, null, out _, out var c, out _);
                        if (r == ApiIndex.LookupResult.Found) { f.Dropped = "the real headers say " + (c?.Name ?? cls) + " has " + member; break; }
                    }
                    if (f.Dropped != null) continue;
                }
                if (kept >= MaxKept) { f.Dropped = "more than " + MaxKept; continue; }
                kept++;
            }
        }

        /// <summary>Is the quote in the text (whitespace and backticks don't count)?</summary>
        public static bool QuoteIn(string quote, string text) => Squash(text).Contains(Squash(quote), StringComparison.Ordinal);

        /// <summary>Same text, ignoring whitespace and backticks.</summary>
        public static bool SameText(string a, string b) => Squash(a) == Squash(b);

        /// <summary>Whitespace and backticks don't count when matching a quote.</summary>
        private static string Squash(string s) => Regex.Replace((s ?? "").Replace("`", ""), @"\s+", " ").Trim();

        private static string Cut(string s, int max)
        {
            s ??= "";
            return s.Length <= max ? s : s.Substring(0, max) + "\n...(cut)";
        }
    }
}
