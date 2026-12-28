// CinderCode Forge - Copyright (C) 2026 Gform
// SPDX-License-Identifier: GPL-3.0-or-later. Additional terms (keep the credit, mark changes): see NOTICE.md

using System.Diagnostics;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;

namespace CppSnippetPad
{
    /// <summary>
    /// Runs llama.cpp's own llama-server.exe hidden in the background and talks to it over localhost.
    /// Used for models LLamaSharp can't load yet (Qwen4): a newer llama-server.exe = new models, no app change.
    /// The server is tied to the app with a Windows "job": if the app closes or crashes, the server closes too.
    /// </summary>
    public sealed class LlamaServer : IDisposable
    {
        /// <summary>First llama.cpp build that knows the Qwen4 model type (ggml-org/llama.cpp#33626).</summary>
        public const int MinBuildQwen4 = 12969;

        // ---------------------------------------------------------
        //  settings (%AppData%\CppSnippetPad\ai-server-*.txt)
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

        /// <summary>Where "Download newest llama.cpp" unpacks to (one folder per build, e.g. ...\llama.cpp\b13016).</summary>
        public static string InstallRoot =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "CppSnippetPad", "llama.cpp");

        /// <summary>Full path of llama-server.exe (null = not set up yet).</summary>
        public static string ExePath
        {
            get => Read("ai-server-exe.txt");
            set => Write("ai-server-exe.txt", value);
        }

        /// <summary>Your own extra options, added at the END of the command line (a later option wins over an earlier one).</summary>
        public static string ExtraOptions
        {
            get => Read("ai-server-extra.txt") ?? "";
            set => Write("ai-server-extra.txt", value);
        }

        public static readonly string[] EffortLevels = { "xhigh", "high", "low", "off" };

        /// <summary>How hard Qwen4 thinks before answering: xhigh / high (default) / low / off.</summary>
        public static string ReasoningEffort
        {
            get { string v = Read("ai-server-effort.txt"); return EffortLevels.Contains(v) ? v : "high"; }
            set => Write("ai-server-effort.txt", EffortLevels.Contains(value) ? value : "high");
        }

        /// <summary>MTP: the model guesses 2 words ahead and checks them (about 1.2-1.35x faster). Off by default.</summary>
        public static bool UseMtp
        {
            get => Read("ai-server-mtp.txt") == "on";
            set => Write("ai-server-mtp.txt", value ? "on" : "off");
        }

        /// <summary>
        /// Fill the card automatically: llama.cpp measures the free graphics memory and puts as much as fits on it
        /// (dense parts first, then experts), the rest in RAM ("--fit on"). Off = the AI tab's "Experts on GPU" number.
        /// </summary>
        public static bool AutoFit
        {
            get => Read("ai-server-autofit.txt") != "off";
            set => Write("ai-server-autofit.txt", value ? "on" : "off");
        }

        /// <summary>Graphics memory (MB) the automatic fill leaves free for Windows and the screen. Default 512.</summary>
        public static int FitMarginMb
        {
            get => int.TryParse(Read("ai-server-fitmargin.txt"), out int n) ? Math.Clamp(n, 128, 4096) : 512;
            set => Write("ai-server-fitmargin.txt", Math.Clamp(value, 128, 4096).ToString());
        }

        /// <summary>
        /// Picture input: load the model's vision part (an mmproj*.gguf file) so it can look at images (~0.9 GB more).
        /// Off = "--no-mmproj", like before. Changing it restarts the server on the next question.
        /// </summary>
        public static bool PictureInput
        {
            get => Read("ai-server-vision.txt") == "on";
            set => Write("ai-server-vision.txt", value ? "on" : "off");
        }

        public static readonly uint[] ContextChoices = { 32768, 65536, 131072 };

        /// <summary>
        /// Tokens the model can see at once (question + files + thinking + answer). 32K is enough for normal questions;
        /// the Agent (and Visual Studio's Copilot agent) read files step by step and need 64K or more.
        /// More = more graphics memory for the context, so with automatic fill a few more experts go to RAM (a bit slower).
        /// </summary>
        public static uint ContextTokens
        {
            get => uint.TryParse(Read("ai-server-context.txt"), out uint n) && ContextChoices.Contains(n) ? n : 32768;
            set => Write("ai-server-context.txt", (ContextChoices.Contains(value) ? value : 32768).ToString());
        }

        public const int DefaultPort = 8884;

        /// <summary>
        /// Port the server listens on, so other programs (VS Code, Visual Studio 2026) can use the same running model at
        /// http://127.0.0.1:PORT/v1. 0 = a free port picked at each start (the old way). Default 8884.
        /// </summary>
        public static int FixedPort
        {
            get
            {
                string v = Read("ai-server-port.txt");
                if (string.IsNullOrEmpty(v)) return DefaultPort;
                return int.TryParse(v, out int n) && (n == 0 || (n >= 1024 && n <= 65535)) ? n : DefaultPort;
            }
            set => Write("ai-server-port.txt", (value == 0 || (value >= 1024 && value <= 65535) ? value : DefaultPort).ToString());
        }

        /// <summary>The address other programs use (OpenAI-style API), with the port the server runs on now (or will use).</summary>
        public string ApiAddress => "http://127.0.0.1:" + (IsRunning ? Port : FixedPort == 0 ? 0 : FixedPort) + "/v1";

        /// <summary>Vision file picked by hand (null/empty = look for mmproj*.gguf in the model's folder).</summary>
        public static string MmprojPath
        {
            get => Read("ai-server-mmproj.txt");
            set => Write("ai-server-mmproj.txt", value ?? "");
        }

        /// <summary>Qwen4's vision file. F16, not BF16: BF16 can be slow or unsupported on older cards in Vulkan.</summary>
        public const string MmprojFile = "mmproj-F16.gguf";
        /// <summary>Not checked by hand yet: if it gives 404, download it from the model page and use "Pick file...".</summary>
        public const string MmprojUrl = "https://huggingface.co/unsloth/Qwen4-35B-A3B-GGUF/resolve/main/mmproj-F16.gguf";

        /// <summary>The vision file for this model: the one you picked, else an mmproj*.gguf next to the model (null = none).</summary>
        public static string FindMmproj(string modelPath)
        {
            string picked = MmprojPath;
            if (!string.IsNullOrEmpty(picked) && File.Exists(picked)) return picked;
            try
            {
                string dir = string.IsNullOrEmpty(modelPath) ? null : Path.GetDirectoryName(modelPath);
                if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir)) return null;
                return Directory.GetFiles(dir, "mmproj*.gguf")
                    .OrderBy(f => Path.GetFileName(f).Equals(MmprojFile, StringComparison.OrdinalIgnoreCase) ? 0 : 1)
                    .ThenBy(f => f, StringComparer.OrdinalIgnoreCase)
                    .FirstOrDefault();
            }
            catch { return null; }
        }

        // ---------------------------------------------------------
        //  running state
        // ---------------------------------------------------------
        private Process _proc;
        public int Port { get; private set; }
        public string BaseUrl => "http://127.0.0.1:" + Port;
        public bool IsRunning { get { try { return _proc != null && !_proc.HasExited; } catch { return false; } } }
        public bool IsReady { get; private set; }
        public bool IsStarting { get; private set; }
        public string CommandLine { get; private set; } = "";
        public uint ContextSize { get; private set; }
        public int RunningBuild { get; private set; }
        public DateTime StartedAt { get; private set; }
        /// <summary>The settings the running server was started with; when they change, the next question restarts it.</summary>
        public string StartedSignature { get; private set; } = "";
        public static string CurrentSignature => ExePath + "|" + ReasoningEffort + "|" + UseMtp + "|" + AutoFit + "|" + FitMarginMb + "|" + ExtraOptions.Trim()
                                                 + "|" + PictureInput + "|" + (MmprojPath ?? "") + "|" + FixedPort + "|" + ContextTokens;
        /// <summary>The vision file the running server loaded (null = started without picture input).</summary>
        public string VisionFile { get; private set; }
        /// <summary>The running server can take images.</summary>
        public bool HasVision => VisionFile != null && IsRunning && IsReady;

        private readonly object _logLock = new();
        private readonly LinkedList<string> _log = new();
        private const int MaxLogLines = 600;
        /// <summary>Every line the server prints (called from a background thread).</summary>
        public event Action<string> LogLine;

        /// <summary>What the server is doing while it loads, read from its log (Loading model, Loading the picture reader...).</summary>
        public volatile string LoadStage = "Starting the server";

        private static readonly HttpClient Http = new() { Timeout = Timeout.InfiniteTimeSpan };

        public string[] LogLines() { lock (_logLock) return _log.ToArray(); }
        public string LastLog(int n) { lock (_logLock) return string.Join("\n", _log.Skip(Math.Max(0, _log.Count - n))); }

        private void AddLog(string line)
        {
            if (line == null) return;
            lock (_logLock)
            {
                _log.AddLast(line);
                while (_log.Count > MaxLogLines) _log.RemoveFirst();
            }
            var stage = ServerProgress.Parse(line)?.Phase;
            if (stage == ServerProgress.Phase.Starting) LoadStage = "Starting the server";
            else if (stage == ServerProgress.Phase.LoadingModel) LoadStage = "Loading model";
            else if (stage == ServerProgress.Phase.LoadingVision) LoadStage = "Loading the picture reader";
            else if (stage == ServerProgress.Phase.WarmingUp) LoadStage = "Warming up";
            try { LogLine?.Invoke(line); } catch { /* window closed */ }
        }

        // ---------------------------------------------------------
        //  version: "llama-server --version" -> "version: 13016 (74e7f44)"
        // ---------------------------------------------------------
        public static async Task<(int build, string text)> GetVersionAsync(string exe)
        {
            if (string.IsNullOrEmpty(exe) || !File.Exists(exe)) return (0, "llama-server.exe not found");
            try
            {
                var psi = new ProcessStartInfo(exe, "--version")
                {
                    UseShellExecute = false, CreateNoWindow = true,
                    RedirectStandardOutput = true, RedirectStandardError = true,
                    WorkingDirectory = Path.GetDirectoryName(exe),
                };
                using var p = Process.Start(psi);
                var o = p.StandardOutput.ReadToEndAsync();
                var e = p.StandardError.ReadToEndAsync();
                var done = Task.WhenAll(o, e);
                if (await Task.WhenAny(done, Task.Delay(20000)) != done) { try { p.Kill(true); } catch { } return (0, "no answer to --version"); }
                string text = (o.Result + "\n" + e.Result).Trim();
                return (ParseBuild(text, exe), text);
            }
            catch (Exception ex) { return (0, ex.Message); }
        }

        /// <summary>
        /// The build number (13023). Newer llama.cpp prints "version: 1.1.1 ..." with the build somewhere else, so:
        /// a "b13023" or a 4+ digit number in the text, else the folder name ("...\llama.cpp\b13023\llama-server.exe").
        /// </summary>
        public static int ParseBuild(string text, string exe)
        {
            var rx = System.Text.RegularExpressions.Regex.Match(text ?? "", @"\bb(\d{4,})\b");
            if (!rx.Success) rx = System.Text.RegularExpressions.Regex.Match(text ?? "", @"(?<![\d.])(\d{4,})(?![\d.])");
            if (rx.Success) return int.Parse(rx.Groups[1].Value);
            for (var d = new DirectoryInfo(Path.GetDirectoryName(exe) ?? ""); d != null; d = d.Parent)
            {
                var f = System.Text.RegularExpressions.Regex.Match(d.Name, @"^b(\d{4,})$");
                if (f.Success) return int.Parse(f.Groups[1].Value);
            }
            return 0;
        }

        // ---------------------------------------------------------
        //  start / stop
        // ---------------------------------------------------------
        public sealed class StartOptions
        {
            public string ModelPath;
            public uint ContextSize = 32768;
            public bool UseGpu = true;
            public int CpuMoeLayers;      // --n-cpu-moe: the first N layers keep their experts in RAM (0 = none)
            public int Threads = 4;
            public bool AutoFit;          // leave GPU placement to llama.cpp (--fit on), CpuMoeLayers is not used
            public int FitMarginMb = 512;
            public string MmprojPath;     // vision file (null = no picture input: "--no-mmproj")
            public bool NoSystemPrompt;   // DeepSeek-R1 distills: send the system text at the top of the first user message instead
            public bool AllowMtp;         // the model has MTP layers (Qwen4); Qwen3.6 has none and llama-server quits if MTP is asked for
            public bool Plain;            // a small helper model (the dual-mode monitor): CPU only, plain options, any free port
        }

        /// <summary>The arguments the app passes (your extra options come after these).</summary>
        public static string BuildArguments(StartOptions o, int port)
        {
            if (o.Plain)
            {
                // dual-mode monitor: all on the CPU and no graphics device at all (--device none), so the big model keeps
                // the whole card; none of the big model's options (reasoning, MTP, fit, your extra options)
                return string.Join(" ", new[]
                {
                    "-m \"" + o.ModelPath + "\"",
                    "--host 127.0.0.1 --port " + port,
                    "-c " + o.ContextSize,
                    "-np 1",
                    "--jinja",
                    "-ngl 0 --device none",
                    "-t " + o.Threads,
                    "-fa on",
                });
            }
            var a = new List<string>
            {
                "-m \"" + o.ModelPath + "\"",
                "--host 127.0.0.1 --port " + port,
                "-c " + o.ContextSize,
                "-np 1",                                    // one conversation at a time
                "--jinja",                                  // the model's own chat template
            };
            bool auto = o.UseGpu && o.AutoFit;
            if (auto)
                // no -ngl / --n-cpu-moe / -ot: llama.cpp only fits what you didn't set yourself
                a.Add("--fit on --fit-target " + o.FitMarginMb);
            else
            {
                a.Add("-ngl " + (o.UseGpu ? 99 : 0) + " --fit off");
                if (o.UseGpu && o.CpuMoeLayers > 0) a.Add("--n-cpu-moe " + o.CpuMoeLayers);
            }
            a.Add("-t " + o.Threads);
            a.Add("-fa on -ctk q8_0 -ctv q8_0");            // flash attention + 8-bit context memory (half the size)
            if (!string.IsNullOrEmpty(o.MmprojPath))
                a.Add("--mmproj \"" + o.MmprojPath + "\"");   // picture input on: the model can look at images
            else
                a.Add("--no-mmproj");                       // no picture input: saves ~0.9 GB
            // Qwen4's ~20B "n-gram table": read from disk when needed (it is an input table, so it stays off the card)
            a.Add("--load-mode mmap --lazy-mode on");
            if (!auto) a.Add("-ot per_layer_token_embd=CPU");
            a.Add("--reasoning-format deepseek");           // thinking comes back separately from the answer
            string effort = ReasoningEffort;
            a.Add(effort == "off" ? "--reasoning off" : "--reasoning-effort " + effort);
            if (UseMtp && o.AllowMtp) a.Add("--spec-type draft-mtp --spec-draft-n-max 2");
            string extra = ExtraOptions.Replace("\r", " ").Replace("\n", " ").Trim();
            if (extra.Length > 0) a.Add(extra);
            return string.Join(" ", a);
        }

        /// <summary>
        /// Starts llama-server and waits until the model is loaded (GET /health = 200).
        /// status gets short progress texts. Throws with the server's last lines if it stops or fails.
        /// </summary>
        /// <summary>The running model wants no system prompt (set from StartOptions.NoSystemPrompt).</summary>
        public bool NoSystemPrompt { get; private set; }

        /// <summary>
        /// The first two messages of a chat. Normally system + user; for a model trained without a system prompt
        /// (DeepSeek-R1 distills) the system text goes at the top of the user message, as DeepSeek's card asks.
        /// </summary>
        public List<object> FirstMessages(string system, string user, IReadOnlyList<string> imageDataUrls = null)
        {
            if (NoSystemPrompt && !string.IsNullOrWhiteSpace(system))
                return new List<object>
                {
                    new Dictionary<string, object> { ["role"] = "user", ["content"] = UserContent(system.TrimEnd() + "\n\n----- QUESTION -----\n\n" + user, imageDataUrls) },
                };
            return new List<object>
            {
                new Dictionary<string, object> { ["role"] = "system", ["content"] = system ?? "" },
                new Dictionary<string, object> { ["role"] = "user", ["content"] = UserContent(user, imageDataUrls) },
            };
        }

        public async Task StartAsync(StartOptions o, IProgress<string> status, CancellationToken ct)
        {
            Stop();
            NoSystemPrompt = o.NoSystemPrompt;
            string exe = ExePath;
            if (string.IsNullOrEmpty(exe) || !File.Exists(exe))
                throw new InvalidOperationException("llama-server isn't set up yet. Open AI > llama-server (Qwen4)... and click \"Download newest llama.cpp\".");

            status?.Report("Checking llama-server version...");
            var (build, _) = await GetVersionAsync(exe);
            RunningBuild = build;

            // fixed port (for VS Code / Visual Studio) unless another program already has it
            string portNote = null;
            int wanted = o.Plain ? 0 : FixedPort;   // the monitor never takes the fixed port (VS / VS Code use that one)
            if (wanted > 0 && PortIsFree(wanted)) Port = wanted;
            else
            {
                Port = FreePort();
                if (wanted > 0) portNote = "[port " + wanted + " is used by another program, so this start uses " + Port +
                                           ". Close that program, or pick another port in AI > llama-server (Qwen4)...]";
            }
            ContextSize = o.ContextSize;
            string args = BuildArguments(o, Port);
            CommandLine = "\"" + exe + "\" " + args;
            StartedSignature = CurrentSignature;
            VisionFile = string.IsNullOrEmpty(o.MmprojPath) ? null : o.MmprojPath;
            lock (_logLock) _log.Clear();
            if (portNote != null) AddLog(portNote);
            AddLog("> " + CommandLine);

            var psi = new ProcessStartInfo(exe, args)
            {
                UseShellExecute = false, CreateNoWindow = true,
                RedirectStandardOutput = true, RedirectStandardError = true,
                StandardOutputEncoding = Encoding.UTF8, StandardErrorEncoding = Encoding.UTF8,
                WorkingDirectory = Path.GetDirectoryName(exe),
            };
            var p = new Process { StartInfo = psi, EnableRaisingEvents = true };
            p.OutputDataReceived += (s, e) => AddLog(e.Data);
            p.ErrorDataReceived += (s, e) => AddLog(e.Data);
            p.Exited += (s, e) => { IsReady = false; AddLog("[llama-server stopped]"); };
            if (!p.Start()) throw new InvalidOperationException("llama-server.exe would not start.");
            _proc = p;
            KillWithApp.Add(p);
            p.BeginOutputReadLine();
            p.BeginErrorReadLine();
            StartedAt = DateTime.Now;
            IsStarting = true;

            try
            {
                var deadline = DateTime.Now.AddMinutes(20);
                while (true)
                {
                    ct.ThrowIfCancellationRequested();
                    if (!IsRunning)
                        throw new InvalidOperationException("llama-server stopped while loading. Its last lines:\n" + LastLog(25));
                    if (DateTime.Now > deadline)
                        throw new InvalidOperationException("llama-server took over 20 minutes to load. Its last lines:\n" + LastLog(15));
                    try
                    {
                        using var r = await Http.GetAsync(BaseUrl + "/health", ct);
                        if (r.StatusCode == HttpStatusCode.OK) break;
                    }
                    catch (HttpRequestException) { /* not listening yet */ }
                    int secs = (int)(DateTime.Now - StartedAt).TotalSeconds;
                    status?.Report(LoadStage + "... " + (secs < 60 ? secs + " s" : secs / 60 + ":" + (secs % 60).ToString("00")));
                    await Task.Delay(700, ct);
                }
                IsReady = true;
            }
            catch
            {
                Stop();
                throw;
            }
            finally { IsStarting = false; }
        }

        /// <summary>What llama.cpp says it put where: its fit lines and the memory buffer sizes, from the log.</summary>
        public string PlacementSummary()
        {
            var keep = LogLines().Where(l =>
                    (l.Contains("fit", StringComparison.OrdinalIgnoreCase) && (l.Contains("params_fit") || l.Contains("fit_params") || l.Contains("projected") || l.Contains("layers")))
                    || l.Contains("buffer size", StringComparison.OrdinalIgnoreCase))
                .Select(l => l.Trim())
                .Distinct()
                .ToList();
            return string.Join("\n", keep.Skip(Math.Max(0, keep.Count - 14)));
        }

        /// <summary>True when the log says the automatic fill gave up (then llama.cpp's own defaults are used).</summary>
        public bool FitFailed() => LogLines().Any(l =>
            l.Contains("failed to fit", StringComparison.OrdinalIgnoreCase) || (l.Contains("fit") && l.Contains("abort", StringComparison.OrdinalIgnoreCase)));

        public void Stop()
        {
            IsReady = false;
            var p = _proc;
            _proc = null;
            if (p == null) return;
            try { if (!p.HasExited) { p.Kill(true); p.WaitForExit(8000); } } catch { }
            try { p.Dispose(); } catch { }
        }

        public void Dispose() => Stop();

        /// <summary>True when nothing on this PC listens on the port yet.</summary>
        private static bool PortIsFree(int port)
        {
            try
            {
                var l = new TcpListener(IPAddress.Loopback, port);
                l.Start();
                l.Stop();
                return true;
            }
            catch (SocketException) { return false; }
        }

        private static int FreePort()
        {
            var l = new TcpListener(IPAddress.Loopback, 0);
            l.Start();
            int port = ((IPEndPoint)l.LocalEndpoint).Port;
            l.Stop();
            return port;
        }

        // ---------------------------------------------------------
        //  asking
        // ---------------------------------------------------------
        /// <summary>Tokens in a text (the server's own count). Falls back to a guess if the server doesn't answer.</summary>
        public async Task<int> CountTokensAsync(string text, CancellationToken ct)
        {
            try
            {
                string body = JsonSerializer.Serialize(new Dictionary<string, object> { ["content"] = text });
                using var r = await Http.PostAsync(BaseUrl + "/tokenize", new StringContent(body, Encoding.UTF8, "application/json"), ct);
                if (r.IsSuccessStatusCode)
                {
                    using var doc = JsonDocument.Parse(await r.Content.ReadAsStringAsync(ct));
                    if (doc.RootElement.TryGetProperty("tokens", out var t) && t.ValueKind == JsonValueKind.Array)
                        return t.GetArrayLength();
                }
            }
            catch (OperationCanceledException) { throw; }
            catch { /* guess below */ }
            return text.Length / 3;
        }

        /// <summary>Plain text, or text + pictures as OpenAI-style content parts (what llama-server reads for images).</summary>
        public static object UserContent(string text, IReadOnlyList<string> imageDataUrls)
        {
            if (imageDataUrls == null || imageDataUrls.Count == 0) return text;
            var parts = new List<object> { new Dictionary<string, object> { ["type"] = "text", ["text"] = text } };
            foreach (var url in imageDataUrls)
                parts.Add(new Dictionary<string, object>
                {
                    ["type"] = "image_url",
                    ["image_url"] = new Dictionary<string, object> { ["url"] = url },
                });
            return parts;
        }

        public sealed class Sampling
        {
            public float Temperature = 1.0f, TopP = 0.95f, MinP = 0f, PresencePenalty = 0f, RepeatPenalty = 1.0f;
            public int TopK = 20;
        }

        public sealed class StreamState
        {
            public bool HitLength;          // stopped at max_tokens (not finished)
            public string FinishReason;
        }

        /// <summary>
        /// Streams one answer: each item is (thinking piece, answer piece), either can be empty.
        /// Breaking out of the loop closes the connection, and the server stops writing.
        /// noThinking: ask the model not to think (used for "that is enough thinking, answer now").
        /// imageDataUrls: pictures ("data:image/png;base64,...") sent with the question; needs Picture input (HasVision).
        /// effort: thinking level for this question only (e.g. "low"); null = the server's setting.
        /// </summary>
        public async IAsyncEnumerable<(string reasoning, string content)> ChatStreamAsync(
            string system, string user, Sampling s, int maxTokens, bool noThinking, StreamState state,
            [EnumeratorCancellation] CancellationToken ct = default, IReadOnlyList<string> imageDataUrls = null, string effort = null)
        {
            if (!IsRunning) throw new InvalidOperationException("llama-server is not running (it may have closed). Ask again to restart it. Last lines:\n" + LastLog(15));

            var req = new Dictionary<string, object>
            {
                ["messages"] = FirstMessages(system, user, imageDataUrls),
                ["stream"] = true,
                ["max_tokens"] = maxTokens,
                ["temperature"] = s.Temperature,
                ["top_p"] = s.TopP,
                ["top_k"] = s.TopK,
                ["min_p"] = s.MinP,
                ["presence_penalty"] = s.PresencePenalty,
                ["repeat_penalty"] = s.RepeatPenalty,
                ["cache_prompt"] = true,
            };
            if (noThinking)
                req["chat_template_kwargs"] = new Dictionary<string, object> { ["enable_thinking"] = false, ["reasoning_effort"] = "off" };
            else if (!string.IsNullOrEmpty(effort))
                req["chat_template_kwargs"] = new Dictionary<string, object> { ["reasoning_effort"] = effort };   // this question only

            var msg = new HttpRequestMessage(HttpMethod.Post, BaseUrl + "/v1/chat/completions")
            {
                Content = new StringContent(JsonSerializer.Serialize(req), Encoding.UTF8, "application/json"),
            };
            using var resp = await Http.SendAsync(msg, HttpCompletionOption.ResponseHeadersRead, ct);
            if (!resp.IsSuccessStatusCode)
            {
                string err = await resp.Content.ReadAsStringAsync(ct);
                throw new InvalidOperationException("llama-server said (" + (int)resp.StatusCode + "): " + ShortError(err));
            }

            await using var stream = await resp.Content.ReadAsStreamAsync(ct);
            using var reader = new StreamReader(stream, Encoding.UTF8);
            while (!ct.IsCancellationRequested)
            {
                string line = await reader.ReadLineAsync(ct);
                if (line == null) break;
                if (!line.StartsWith("data:", StringComparison.Ordinal)) continue;
                string data = line.Substring(5).Trim();
                if (data == "[DONE]") break;

                string reasoning = "", content = "";
                using (var doc = JsonDocument.Parse(data))
                {
                    var root = doc.RootElement;
                    if (root.TryGetProperty("error", out var e))
                        throw new InvalidOperationException("llama-server error: " + ShortError(e.ToString()));
                    if (!root.TryGetProperty("choices", out var choices) || choices.GetArrayLength() == 0) continue;
                    var c0 = choices[0];
                    if (c0.TryGetProperty("delta", out var delta))
                    {
                        if (delta.TryGetProperty("reasoning_content", out var rc) && rc.ValueKind == JsonValueKind.String) reasoning = rc.GetString();
                        if (delta.TryGetProperty("content", out var cc) && cc.ValueKind == JsonValueKind.String) content = cc.GetString();
                    }
                    if (c0.TryGetProperty("finish_reason", out var fr) && fr.ValueKind == JsonValueKind.String)
                    {
                        state.FinishReason = fr.GetString();
                        if (state.FinishReason == "length") state.HitLength = true;
                    }
                }
                if (reasoning.Length > 0 || content.Length > 0) yield return (reasoning, content);
            }
        }

        // ---------------------------------------------------------
        //  Agent: chat with tools (OpenAI-style tool calling, needs --jinja)
        // ---------------------------------------------------------
        public sealed class ToolCall
        {
            public string Id = "", Name = "";
            public readonly StringBuilder Arguments = new();   // JSON text, streamed in pieces
        }

        public sealed class AgentState
        {
            public bool HitLength;
            public string FinishReason;
            public readonly List<ToolCall> ToolCalls = new();
            public int PromptTokens;        // how much of the context the conversation used (from the server's usage line)
            public int CompletionTokens;
        }

        /// <summary>
        /// One agent step: the whole conversation so far (messages as JSON-ready dictionaries) plus the tool list.
        /// Streams (thinking piece, answer piece); the tool calls the model makes are collected in state.ToolCalls.
        /// </summary>
        public async IAsyncEnumerable<(string reasoning, string content)> AgentStreamAsync(
            IReadOnlyList<object> messages, IReadOnlyList<object> tools, Sampling s, int maxTokens, AgentState state,
            [EnumeratorCancellation] CancellationToken ct = default, string effort = null, bool noThinking = false)
        {
            if (!IsRunning) throw new InvalidOperationException("llama-server is not running (it may have closed). Ask again to restart it. Last lines:\n" + LastLog(15));

            var req = new Dictionary<string, object>
            {
                ["messages"] = messages,
                ["stream"] = true,
                ["stream_options"] = new Dictionary<string, object> { ["include_usage"] = true },
                ["max_tokens"] = maxTokens,
                ["temperature"] = s.Temperature,
                ["top_p"] = s.TopP,
                ["top_k"] = s.TopK,
                ["min_p"] = s.MinP,
                ["presence_penalty"] = s.PresencePenalty,
                ["repeat_penalty"] = s.RepeatPenalty,
                ["cache_prompt"] = true,
            };
            if (tools != null && tools.Count > 0)   // null = no tools this step (the "answer now" step)
            {
                req["tools"] = tools;
                req["tool_choice"] = "auto";
                req["parallel_tool_calls"] = true;
            }
            if (noThinking)
                req["chat_template_kwargs"] = new Dictionary<string, object> { ["enable_thinking"] = false, ["reasoning_effort"] = "off" };
            else if (!string.IsNullOrEmpty(effort))
                req["chat_template_kwargs"] = new Dictionary<string, object> { ["reasoning_effort"] = effort };

            var msg = new HttpRequestMessage(HttpMethod.Post, BaseUrl + "/v1/chat/completions")
            {
                Content = new StringContent(JsonSerializer.Serialize(req), Encoding.UTF8, "application/json"),
            };
            using var resp = await Http.SendAsync(msg, HttpCompletionOption.ResponseHeadersRead, ct);
            if (!resp.IsSuccessStatusCode)
            {
                string err = await resp.Content.ReadAsStringAsync(ct);
                throw new InvalidOperationException("llama-server said (" + (int)resp.StatusCode + "): " + ShortError(err));
            }

            var byIndex = new Dictionary<int, ToolCall>();
            await using var stream = await resp.Content.ReadAsStreamAsync(ct);
            using var reader = new StreamReader(stream, Encoding.UTF8);
            while (!ct.IsCancellationRequested)
            {
                string line = await reader.ReadLineAsync(ct);
                if (line == null) break;
                if (!line.StartsWith("data:", StringComparison.Ordinal)) continue;
                string data = line.Substring(5).Trim();
                if (data == "[DONE]") break;

                string reasoning = "", content = "";
                using (var doc = JsonDocument.Parse(data))
                {
                    var root = doc.RootElement;
                    if (root.TryGetProperty("error", out var e))
                        throw new InvalidOperationException("llama-server error: " + ShortError(e.ToString()));
                    if (root.TryGetProperty("usage", out var usage) && usage.ValueKind == JsonValueKind.Object)
                    {
                        if (usage.TryGetProperty("prompt_tokens", out var pt) && pt.ValueKind == JsonValueKind.Number) state.PromptTokens = pt.GetInt32();
                        if (usage.TryGetProperty("completion_tokens", out var ctk) && ctk.ValueKind == JsonValueKind.Number) state.CompletionTokens = ctk.GetInt32();
                    }
                    if (!root.TryGetProperty("choices", out var choices) || choices.ValueKind != JsonValueKind.Array || choices.GetArrayLength() == 0) continue;
                    var c0 = choices[0];
                    if (c0.TryGetProperty("delta", out var delta) && delta.ValueKind == JsonValueKind.Object)
                    {
                        if (delta.TryGetProperty("reasoning_content", out var rc) && rc.ValueKind == JsonValueKind.String) reasoning = rc.GetString();
                        if (delta.TryGetProperty("content", out var cc) && cc.ValueKind == JsonValueKind.String) content = cc.GetString();
                        if (delta.TryGetProperty("tool_calls", out var tcs) && tcs.ValueKind == JsonValueKind.Array)
                        {
                            foreach (var tc in tcs.EnumerateArray())
                            {
                                int idx = tc.TryGetProperty("index", out var ix) && ix.ValueKind == JsonValueKind.Number ? ix.GetInt32() : byIndex.Count;
                                if (!byIndex.TryGetValue(idx, out var call))
                                {
                                    call = new ToolCall();
                                    byIndex[idx] = call;
                                    state.ToolCalls.Add(call);
                                }
                                if (tc.TryGetProperty("id", out var id) && id.ValueKind == JsonValueKind.String && id.GetString().Length > 0) call.Id = id.GetString();
                                if (tc.TryGetProperty("function", out var fn) && fn.ValueKind == JsonValueKind.Object)
                                {
                                    if (fn.TryGetProperty("name", out var nm) && nm.ValueKind == JsonValueKind.String) call.Name += nm.GetString();
                                    if (fn.TryGetProperty("arguments", out var ar) && ar.ValueKind == JsonValueKind.String) call.Arguments.Append(ar.GetString());
                                }
                            }
                        }
                    }
                    if (c0.TryGetProperty("finish_reason", out var fr) && fr.ValueKind == JsonValueKind.String)
                    {
                        state.FinishReason = fr.GetString();
                        if (state.FinishReason == "length") state.HitLength = true;
                    }
                }
                if (reasoning.Length > 0 || content.Length > 0) yield return (reasoning, content);
            }
            for (int i = 0; i < state.ToolCalls.Count; i++)
                if (string.IsNullOrEmpty(state.ToolCalls[i].Id)) state.ToolCalls[i].Id = "call_" + i;
        }

        private static string ShortError(string json)
        {
            try
            {
                using var doc = JsonDocument.Parse(json);
                var r = doc.RootElement;
                if (r.TryGetProperty("error", out var e)) r = e;
                if (r.ValueKind == JsonValueKind.Object && r.TryGetProperty("message", out var m)) return m.GetString();
            }
            catch { }
            return json.Length > 400 ? json.Substring(0, 400) + "..." : json;
        }

        // ---------------------------------------------------------
        //  download the newest llama.cpp Windows Vulkan build from GitHub
        // ---------------------------------------------------------
        /// <summary>Downloads + unpacks the newest release; sets ExePath. Returns (build tag, exe path).</summary>
        public static async Task<(string tag, string exe)> DownloadLatestAsync(IProgress<string> status, CancellationToken ct)
        {
            status?.Report("Asking GitHub for the newest llama.cpp...");
            // "latest" can be a release with no binaries (v1.1.1 had only nightly-tag.txt): look through the
            // recent releases (newest first) and take the first one with a Windows Vulkan zip.
            var req = new HttpRequestMessage(HttpMethod.Get, "https://api.github.com/repos/ggml-org/llama.cpp/releases?per_page=40");
            req.Headers.UserAgent.ParseAdd("CppSnippetPad/1.0");
            req.Headers.Accept.ParseAdd("application/vnd.github+json");
            using var resp = await Http.SendAsync(req, ct);
            string json = await resp.Content.ReadAsStringAsync(ct);
            if (!resp.IsSuccessStatusCode) throw new InvalidOperationException("GitHub said " + (int)resp.StatusCode + ": " + ShortError(json));

            string tag = null, url = null, name = null;
            var looked = new List<string>();
            using (var doc = JsonDocument.Parse(json))
            {
                var releases = doc.RootElement.EnumerateArray()
                    .Where(r => !(r.TryGetProperty("draft", out var d) && d.ValueKind == JsonValueKind.True))
                    .OrderByDescending(r => r.TryGetProperty("published_at", out var p) && p.ValueKind == JsonValueKind.String ? p.GetString() : "");
                foreach (var rel in releases)
                {
                    string t = rel.GetProperty("tag_name").GetString();
                    looked.Add(t);
                    foreach (var a in rel.GetProperty("assets").EnumerateArray())
                    {
                        string n = a.GetProperty("name").GetString();
                        if (n.Contains("bin-win-vulkan-x64", StringComparison.OrdinalIgnoreCase) && n.EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
                        {
                            tag = t;
                            name = n;
                            url = a.GetProperty("browser_download_url").GetString();
                            break;
                        }
                    }
                    if (url != null) break;
                }
            }
            if (url == null)
            {
                // the v1.x releases only carry nightly-tag.txt ("b13016"): the build with the zips. Follow it.
                status?.Report("Following the release's nightly-tag.txt...");
                string nightly = await NightlyTagAsync(ct);
                if (nightly != null)
                {
                    tag = nightly;
                    name = "llama-" + nightly + "-bin-win-vulkan-x64.zip";
                    url = "https://github.com/ggml-org/llama.cpp/releases/download/" + nightly + "/" + name;
                }
            }
            if (url == null)
                throw new InvalidOperationException("None of the newest releases has a Windows Vulkan zip. Looked at: " + string.Join(", ", looked.Take(15)));
            int buildNo = int.TryParse(tag.TrimStart('b', 'B'), out int bn) ? bn : 0;
            if (buildNo > 0 && buildNo < MinBuildQwen4)
                status?.Report("Note: " + tag + " is older than b" + MinBuildQwen4 + " (Qwen4 needs that).");

            string folder = Path.Combine(InstallRoot, tag);
            string zip = Path.Combine(InstallRoot, name);
            var progress = new Progress<(long done, long total)>(p =>
                status?.Report($"Downloading {name}... {p.done / 1048576.0:0} MB" + (p.total > 0 ? $" of {p.total / 1048576.0:0} MB" : "")));
            await AiEngine.DownloadAsync(url, zip, progress, ct);

            status?.Report("Unpacking " + name + "...");
            await Task.Run(() =>
            {
                if (Directory.Exists(folder)) Directory.Delete(folder, true);
                System.IO.Compression.ZipFile.ExtractToDirectory(zip, folder);
                File.Delete(zip);
            }, ct);

            string exe = Directory.GetFiles(folder, "llama-server.exe", SearchOption.AllDirectories).FirstOrDefault();
            if (exe == null) throw new InvalidOperationException("The zip has no llama-server.exe (unpacked to " + folder + ").");
            ExePath = exe;
            return (tag, exe);
        }

        /// <summary>The build tag in the latest release's nightly-tag.txt (null if there is none).</summary>
        private static async Task<string> NightlyTagAsync(CancellationToken ct)
        {
            try
            {
                var req = new HttpRequestMessage(HttpMethod.Get, "https://github.com/ggml-org/llama.cpp/releases/latest/download/nightly-tag.txt");
                req.Headers.UserAgent.ParseAdd("CppSnippetPad/1.0");
                using var r = await Http.SendAsync(req, ct);
                if (!r.IsSuccessStatusCode) return null;
                string t = (await r.Content.ReadAsStringAsync(ct)).Trim();
                return System.Text.RegularExpressions.Regex.IsMatch(t, @"^b\d+$") ? t : null;
            }
            catch (OperationCanceledException) { throw; }
            catch { return null; }
        }

        // ---------------------------------------------------------
        //  Windows "job": every process in it is closed when the app closes (also on a crash)
        // ---------------------------------------------------------
        private static class KillWithApp
        {
            private static IntPtr _job = IntPtr.Zero;
            private static readonly object _lock = new();

            public static void Add(Process p)
            {
                try
                {
                    lock (_lock)
                    {
                        if (_job == IntPtr.Zero)
                        {
                            _job = CreateJobObject(IntPtr.Zero, null);
                            var info = new JOBOBJECT_EXTENDED_LIMIT_INFORMATION();
                            info.BasicLimitInformation.LimitFlags = 0x2000;   // JOB_OBJECT_LIMIT_KILL_ON_JOB_CLOSE
                            int len = Marshal.SizeOf<JOBOBJECT_EXTENDED_LIMIT_INFORMATION>();
                            IntPtr ptr = Marshal.AllocHGlobal(len);
                            try
                            {
                                Marshal.StructureToPtr(info, ptr, false);
                                SetInformationJobObject(_job, 9, ptr, (uint)len);   // JobObjectExtendedLimitInformation
                            }
                            finally { Marshal.FreeHGlobal(ptr); }
                        }
                        AssignProcessToJobObject(_job, p.Handle);
                    }
                }
                catch { /* then it is only closed by Stop() / app close */ }
            }

            [StructLayout(LayoutKind.Sequential)]
            private struct JOBOBJECT_BASIC_LIMIT_INFORMATION
            {
                public long PerProcessUserTimeLimit;
                public long PerJobUserTimeLimit;
                public uint LimitFlags;
                public UIntPtr MinimumWorkingSetSize;
                public UIntPtr MaximumWorkingSetSize;
                public uint ActiveProcessLimit;
                public UIntPtr Affinity;
                public uint PriorityClass;
                public uint SchedulingClass;
            }

            [StructLayout(LayoutKind.Sequential)]
            private struct IO_COUNTERS
            {
                public ulong ReadOperationCount, WriteOperationCount, OtherOperationCount;
                public ulong ReadTransferCount, WriteTransferCount, OtherTransferCount;
            }

            [StructLayout(LayoutKind.Sequential)]
            private struct JOBOBJECT_EXTENDED_LIMIT_INFORMATION
            {
                public JOBOBJECT_BASIC_LIMIT_INFORMATION BasicLimitInformation;
                public IO_COUNTERS IoInfo;
                public UIntPtr ProcessMemoryLimit;
                public UIntPtr JobMemoryLimit;
                public UIntPtr PeakProcessMemoryUsed;
                public UIntPtr PeakJobMemoryUsed;
            }

            [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
            private static extern IntPtr CreateJobObject(IntPtr attributes, string name);
            [DllImport("kernel32.dll")]
            private static extern bool SetInformationJobObject(IntPtr job, int infoClass, IntPtr info, uint length);
            [DllImport("kernel32.dll")]
            private static extern bool AssignProcessToJobObject(IntPtr job, IntPtr process);
        }
    }
}
