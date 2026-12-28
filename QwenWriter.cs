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
    /// Dual mode (2.09): Qwen4 plans, Qwen2.5 writes.
    ///  1. Qwen4 (GPU, the agent) researches with the tools and answers with a BUILD PLAN, not code.
    ///  2. Qwen2.5-Coder 7B, in its own llama-server on the CPU, writes every file from that plan (this class).
    ///  3. Qwen4 reviews the code twice against the guide, the knowledge and the checker results and fixes it itself
    ///     (MainForm.WriteAndReview).
    /// Replaces the 2.00 monitor (Qwen2.5 checking Qwen4). Same settings files, so the model path carries over.
    /// </summary>
    internal static class QwenWriter
    {
        // ---------------------------------------------------------
        //  settings (%AppData%\CppSnippetPad\ai-monitor*.txt: the old monitor's files, so nothing has to be picked again)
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

        /// <summary>AI > Model > Dual mode: Qwen4 plans, Qwen2.5 writes.</summary>
        public static bool Enabled
        {
            get => Read("ai-monitor.txt") == "on";
            set { Write("ai-monitor.txt", value ? "on" : "off"); if (!value) Stop(); }
        }

        /// <summary>The writer's .gguf (default: the Qwen2.5-Coder 7B file of the model list).</summary>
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

        /// <summary>CPU threads for the writer. Qwen4 waits while Qwen2.5 writes, so it may use all 6 cores.</summary>
        public static int Threads
        {
            get => int.TryParse(Read("ai-writer-threads.txt"), out int n) ? Math.Clamp(n, 1, 32) : Math.Clamp(Environment.ProcessorCount / 2, 2, 8);
            set { Write("ai-writer-threads.txt", Math.Clamp(value, 1, 32).ToString()); Stop(); }
        }

        /// <summary>Plan (~3-4K tokens) + all files (~5-7K tokens) must fit.</summary>
        public const uint ContextSize = 16384;
        public const int MaxWriteTokens = 9000;
        private const int MaxPlanChars = 24000;

        // ---------------------------------------------------------
        //  the CPU server
        // ---------------------------------------------------------
        private static LlamaServer _server;
        private static readonly SemaphoreSlim _gate = new(1, 1);

        public static bool IsRunning => _server != null && _server.IsReady && _server.IsRunning;
        public static string Status => _server == null ? "not started" : _server.IsReady ? "running on port " + _server.Port : "starting";

        /// <summary>Starts the writer's llama-server on the CPU if it isn't running (about 10-30 s for a 7B file).</summary>
        public static async Task EnsureRunningAsync(IProgress<string> status, CancellationToken ct)
        {
            if (IsRunning) return;
            string model = ModelPath;
            if (model == null)
                throw new InvalidOperationException("the writer model (Qwen2.5-Coder 7B .gguf) wasn't found: pick it in AI > Model > Writer model file...");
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

        // low temperature: copy the plan, don't invent
        private static readonly LlamaServer.Sampling Calm = new() { Temperature = 0.2f, TopP = 0.9f, TopK = 40, MinP = 0.05f, RepeatPenalty = 1.05f };

        public const string WriterSystem =
            "You are a careful C++ coder. A senior AI looked through the user's real CRYENGINE 5.7 engine, guide and samples " +
            "and wrote the PLAN below. Your job: write the files the plan lists, exactly as the plan says.\n" +
            "- Use the plan's file names, class names, function names, members, #includes and macros exactly.\n" +
            "- Code the plan shows in ``` blocks is copied word for word (macros, CMakeLists.txt, data formats, sample code).\n" +
            "- Every function the plan describes gets a real body that does what the plan says. No TODOs, no placeholders.\n" +
            "- Don't add files, features, classes or Qt calls the plan doesn't ask for. If the plan doesn't say, keep it simple.\n" +
            "- Output ONLY the files: each in its own ``` block (```cpp, or ```cmake for CMakeLists.txt) whose first line is " +
            "// FileName (# CMakeLists.txt for CMake). Every file complete, first line to last. No explanations.";

        /// <summary>The user message for the writer: the task and Qwen4's plan.</summary>
        public static string WriterUser(string task, string plan)
        {
            string p = (plan ?? "").Trim();
            if (p.Length > MaxPlanChars) p = p.Substring(0, MaxPlanChars) + "\n[... plan cut ...]";
            return "THE USER'S TASK:\n" + (task ?? "").Trim() + "\n\nTHE PLAN:\n" + p +
                   "\n\nNow write every file of the plan, each complete in its own ``` block with its // FileName line.";
        }

        /// <summary>
        /// Qwen2.5 writes the files from the plan. Streams the text through piece (call it from any thread);
        /// returns the whole answer. Throws if the server isn't running.
        /// </summary>
        public static async Task<string> WriteAsync(string task, string plan, Action<string> piece, CancellationToken ct)
        {
            await _gate.WaitAsync(ct);
            try
            {
                var server = _server;
                if (server == null || !server.IsReady) throw new InvalidOperationException("the writer (Qwen2.5) isn't running");
                var messages = server.FirstMessages(WriterSystem, WriterUser(task, plan));
                var sb = new StringBuilder();
                var state = new LlamaServer.AgentState();
                await foreach (var (_, text) in server.AgentStreamAsync(messages, null, Calm, MaxWriteTokens, state, ct))
                {
                    if (string.IsNullOrEmpty(text)) continue;
                    sb.Append(text);
                    piece?.Invoke(text);
                }
                LastHitLimit = state.HitLength || state.FinishReason == "length";
                return sb.ToString();
            }
            finally { _gate.Release(); }
        }

        /// <summary>The last WriteAsync stopped at MaxWriteTokens (files may be cut off).</summary>
        public static bool LastHitLimit { get; private set; }

        // ---------------------------------------------------------
        //  Qwen4's review rounds (prompt only; MainForm runs them)
        // ---------------------------------------------------------
        public const string NoChange = "NO CHANGE";

        /// <summary>The prompt for review round n (1 or 2): Qwen4 compares the code with the rules and fixes it itself.</summary>
        public static string ReviewPrompt(int round, string task, string plan, IReadOnlyList<string> files,
                                          string checker, string guide, string knowledge)
        {
            var sb = new StringBuilder();
            sb.Append("REVIEW ROUND ").Append(round).Append(" of 2.\n");
            sb.Append(round == 1
                ? "A smaller coder model (Qwen2.5-Coder 7B) wrote the files below from YOUR plan. It can't see the engine, so expect mistakes.\n"
                : "These are the files after your round-1 fixes. Check them once more, just as carefully.\n");
            sb.Append("The user's task: ").Append((task ?? "").Trim()).Append("\n\n");
            sb.Append("Compare the code, line by line, with:\n")
              .Append("1. your plan (below): every file, class, function and exact line it asked for;\n")
              .Append("2. the CRYENGINE guide rules below (registration macros, CMake, paths, file formats, Qt rules);\n")
              .Append("3. the knowledge notes below (lessons from earlier mistakes);\n")
              .Append("4. the app's checker results below (they come from the real engine and Qt headers: trust them);\n")
              .Append("5. C++ / Qt 5.12 itself: will it compile, and does it do what the task asks when it runs?\n\n");
            sb.Append("Then answer:\n")
              .Append("- First a short list of the mistakes you found (one line each).\n")
              .Append("- Then EVERY file that needs a change, complete, each in its own ```cpp block (```cmake for CMakeLists.txt) whose first line is " +
                      "// FileName (# CMakeLists.txt). Files that are fine: don't send them.\n")
              .Append("- If nothing needs to change, reply with exactly: ").Append(NoChange).Append('\n')
              .Append("You fix the code yourself here: the coder model isn't asked again.\n");

            string p = (plan ?? "").Trim();
            if (p.Length > MaxPlanChars) p = p.Substring(0, MaxPlanChars) + "\n[... plan cut ...]";
            sb.Append("\n===== YOUR PLAN =====\n").Append(p).Append('\n');
            sb.Append("\n===== CHECKER RESULTS =====\n").Append(string.IsNullOrWhiteSpace(checker) ? "(no mistakes found by the checkers)" : checker.Trim()).Append('\n');
            if (!string.IsNullOrWhiteSpace(guide)) sb.Append("\n===== CRYENGINE GUIDE RULES =====\n").Append(guide.Trim()).Append('\n');
            if (!string.IsNullOrWhiteSpace(knowledge)) sb.Append("\n===== KNOWLEDGE =====\n").Append(knowledge.Trim()).Append('\n');
            sb.Append("\n===== THE CODE =====\n");
            foreach (var f in files) sb.Append("\n```cpp\n").Append(f.TrimEnd()).Append("\n```\n");
            return sb.ToString();
        }

        // a file's name line on its own: // MaterialPane.cpp, # CMakeLists.txt (not #include / #pragma: those have more words)
        private static readonly Regex FileHeaderRx = new(
            @"^[ \t]*(?://|#)[ \t]*([A-Za-z0-9_][\w\-./\\]*\.(?:h|hpp|cpp|c|inl|cxx|cc)|CMakeLists\.txt)[ \t]*$",
            RegexOptions.Multiline | RegexOptions.IgnoreCase);
        private static readonly Regex FenceRx = new(@"^[ \t]*```[ \t]*([A-Za-z+#]*)[^\n]*\n([\s\S]*?)^[ \t]*```[ \t]*$", RegexOptions.Multiline);

        /// <summary>
        /// One ``` block per file. Qwen2.5 sometimes puts all 7 files in ONE block with their // Name lines inside
        /// (seen 2026-12-22): that block would be saved / reviewed / replaced as one file named after its first line.
        /// Splits such blocks at each name line; a CMakeLists.txt part gets ```cmake and a "# CMakeLists.txt" first line
        /// (a "//" line breaks CMake). Text outside the blocks is kept.
        /// </summary>
        public static string SplitFiles(string answer)
        {
            if (string.IsNullOrEmpty(answer)) return answer ?? "";
            string text = answer.Replace("\r\n", "\n");
            return FenceRx.Replace(text, m =>
            {
                string lang = m.Groups[1].Value, code = m.Groups[2].Value;
                var heads = FileHeaderRx.Matches(code);
                bool cmakeOnly = heads.Count == 1 && heads[0].Groups[1].Value.Equals("CMakeLists.txt", StringComparison.OrdinalIgnoreCase);
                if (heads.Count < 2 && !cmakeOnly) return m.Value;
                // everything before the first name line belongs to the first file (e.g. a stray blank line)
                var sb = new StringBuilder();
                for (int i = 0; i < heads.Count; i++)
                {
                    int start = i == 0 ? 0 : heads[i].Index;
                    int end = i + 1 < heads.Count ? heads[i + 1].Index : code.Length;
                    string part = code.Substring(start, end - start).Trim('\n');
                    string name = heads[i].Groups[1].Value;
                    bool cmake = name.EndsWith("CMakeLists.txt", StringComparison.OrdinalIgnoreCase);
                    if (cmake) part = FileHeaderRx.Replace(part, "# CMakeLists.txt", 1);
                    if (part.Trim().Length == 0) continue;
                    if (sb.Length > 0) sb.Append("\n\n");
                    sb.Append("```").Append(cmake ? "cmake" : (lang == "" || lang == "cmake" ? "cpp" : lang)).Append('\n')
                      .Append(part.TrimEnd()).Append("\n```");
                }
                return sb.ToString();
            });
        }

        /// <summary>The reply says NO CHANGE and has no code.</summary>
        public static bool IsNoChange(string reply) =>
            !string.IsNullOrWhiteSpace(reply) && !reply.Contains("```") &&
            Regex.IsMatch(reply, @"\bNO\s+CHANGE\b", RegexOptions.IgnoreCase);

        /// <summary>Class / function names worth a knowledge lookup: QTableWidget, CDockableWidget, REGISTER_VIEWPANE_FACTORY...</summary>
        public static string KnowledgeWords(IEnumerable<string> files)
        {
            var words = new List<string>();
            foreach (var f in files)
                foreach (Match m in Regex.Matches(f ?? "", @"\b(?:Q[A-Z]\w+|C[A-Z][a-z]\w+|I[A-Z][a-z]\w+|[A-Z][A-Z0-9]+(?:_[A-Z0-9]+){1,})\b"))
                    if (!words.Contains(m.Value)) words.Add(m.Value);
            return string.Join(" ", words.Take(40));
        }
    }
}
