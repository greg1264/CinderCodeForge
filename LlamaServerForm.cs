// CinderCode Forge - Copyright (C) 2026 Gform
// SPDX-License-Identifier: GPL-3.0-or-later. Additional terms (keep the credit, mark changes): see NOTICE.md

using System.Diagnostics;

namespace CppSnippetPad
{
    /// <summary>
    /// AI > llama-server (Qwen4)...: everything about the background llama-server in one window.
    /// Which llama-server.exe, download the newest llama.cpp, thinking level, MTP, your own extra options,
    /// Start / Stop / Restart, the exact command line, and the server's live log.
    /// </summary>
    public sealed class LlamaServerForm : Form
    {
        private readonly AiEngine _ai;
        private readonly Func<Task> _start;          // the app's normal load (same settings as the AI tab)
        private readonly Action _stop;
        private readonly Func<bool> _busy;           // AI is answering: no stop/restart
        private readonly Func<bool> _serverModelPicked;
        private readonly Action _settingsChanged;     // tells the AI tab (Experts on GPU box: auto or not)
        private readonly CheckBox _fitBox = new() { Text = "Fill the graphics card automatically, then RAM", AutoSize = true };
        private readonly Label _marginLabel = new() { Text = "leave free (MB):", AutoSize = true, Margin = new Padding(12, 7, 2, 3) };
        private readonly NumericUpDown _marginBox = new() { Minimum = 128, Maximum = 4096, Increment = 128, Width = 60 };

        private readonly TextBox _exeBox = new() { ReadOnly = true, Dock = DockStyle.Fill };
        private readonly Button _browseBtn = new() { Text = "Browse...", AutoSize = true };
        private readonly Button _downloadBtn = new() { Text = "Download newest llama.cpp (Vulkan)", AutoSize = true };
        private readonly Label _versionLabel = new() { AutoSize = true, Margin = new Padding(3, 6, 3, 3) };
        private readonly ComboBox _effortBox = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 80 };
        private readonly CheckBox _mtpBox = new() { Text = "MTP (guess ahead, a bit faster)", AutoSize = true };
        private readonly ComboBox _contextBox = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 70 };
        private readonly Label _contextLabel = new() { Text = "Context:", AutoSize = true, Margin = new Padding(16, 7, 3, 3) };
        private readonly TextBox _extraBox = new() { Dock = DockStyle.Fill };
        private readonly CheckBox _visionBox = new() { Text = "Picture input (the model can look at images, ~0.9 GB more)", AutoSize = true };
        private readonly Label _visionFileLabel = new() { AutoSize = true, Margin = new Padding(12, 7, 6, 3) };
        private readonly Button _visionPickBtn = new() { Text = "Pick file...", AutoSize = true };
        private readonly Button _visionDownloadBtn = new() { Text = "Download vision file", AutoSize = true };
        private CancellationTokenSource _visionCts;
        private readonly CheckBox _portBox = new() { Text = "Fixed port, so VS Code / Visual Studio can use this model:", AutoSize = true };
        private readonly NumericUpDown _portNum = new() { Minimum = 1024, Maximum = 65535, Width = 70 };
        private readonly Label _apiLabel = new() { AutoSize = true, Margin = new Padding(8, 7, 6, 3), ForeColor = Color.DimGray };
        private readonly Button _copyApiBtn = new() { Text = "Copy address", AutoSize = true };
        private readonly Label _statusLabel = new() { AutoSize = true, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), Margin = new Padding(3, 8, 12, 3) };
        private readonly Button _startBtn = new() { Text = "Start", AutoSize = true };
        private readonly Button _stopBtn = new() { Text = "Stop", AutoSize = true };
        private readonly Button _restartBtn = new() { Text = "Restart", AutoSize = true };
        private readonly Button _copyCmdBtn = new() { Text = "Copy command line", AutoSize = true };
        private readonly Button _folderBtn = new() { Text = "Open llama.cpp folder", AutoSize = true };
        private readonly TextBox _cmdBox = new() { ReadOnly = true, Multiline = true, Dock = DockStyle.Fill, ScrollBars = ScrollBars.Vertical, Height = 52 };
        private readonly TextBox _logBox = new() { ReadOnly = true, Multiline = true, Dock = DockStyle.Fill, ScrollBars = ScrollBars.Both, WordWrap = false };
        private readonly System.Windows.Forms.Timer _timer = new() { Interval = 1000 };
        private readonly ToolTip _tip = new();
        private CancellationTokenSource _dlCts;
        private readonly List<string> _pendingLog = new();
        private bool _changedWhileRunning;

        public LlamaServerForm(AiEngine ai, Func<Task> start, Action stop, Func<bool> busy, Func<bool> serverModelPicked, Action settingsChanged)
        {
            _ai = ai; _start = start; _stop = stop; _busy = busy; _serverModelPicked = serverModelPicked; _settingsChanged = settingsChanged;
            Text = "llama-server (Qwen4)";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(900, 640);
            MinimumSize = new Size(640, 420);
            Font = new Font("Segoe UI", 9f);

            var t = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(8) };
            t.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            Label L(string s) => new() { Text = s, AutoSize = true, Margin = new Padding(3, 7, 6, 3) };
            FlowLayoutPanel Row(params Control[] cs)
            {
                var f = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill, WrapContents = true, Margin = new Padding(0) };
                f.Controls.AddRange(cs);
                return f;
            }

            // row 0: exe
            var exeRow = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, AutoSize = true, Margin = new Padding(0) };
            exeRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            exeRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            exeRow.Controls.Add(_exeBox, 0, 0);
            exeRow.Controls.Add(_browseBtn, 1, 0);
            t.Controls.Add(L("llama-server.exe:"), 0, 0);
            t.Controls.Add(exeRow, 1, 0);

            // row 1: version + download
            t.Controls.Add(L("Version:"), 0, 1);
            t.Controls.Add(Row(_versionLabel, _downloadBtn), 1, 1);

            // row 2: thinking + MTP
            foreach (var e in LlamaServer.EffortLevels) _effortBox.Items.Add(e);
            _effortBox.SelectedItem = LlamaServer.ReasoningEffort;
            _mtpBox.Checked = LlamaServer.UseMtp;
            _mtpBox.Margin = new Padding(16, 6, 3, 3);
            t.Controls.Add(L("Thinking:"), 0, 2);
            foreach (var c in LlamaServer.ContextChoices) _contextBox.Items.Add(c / 1024 + "K");
            _contextBox.SelectedItem = LlamaServer.ContextTokens / 1024 + "K";
            t.Controls.Add(Row(_effortBox, _mtpBox, _contextLabel, _contextBox), 1, 2);

            // row 3: graphics memory
            _fitBox.Checked = LlamaServer.AutoFit;
            _fitBox.Margin = new Padding(3, 6, 3, 3);
            _marginBox.Value = LlamaServer.FitMarginMb;
            _marginBox.Margin = new Padding(2, 4, 3, 3);
            t.Controls.Add(L("Graphics card:"), 0, 3);
            t.Controls.Add(Row(_fitBox, _marginLabel, _marginBox), 1, 3);

            // row 4: picture input (vision file)
            _visionBox.Checked = LlamaServer.PictureInput;
            _visionBox.Margin = new Padding(3, 6, 3, 3);
            t.Controls.Add(L("Pictures:"), 0, 4);
            t.Controls.Add(Row(_visionBox, _visionFileLabel, _visionPickBtn, _visionDownloadBtn), 1, 4);

            // row 5: port (other programs)
            int fixedPort = LlamaServer.FixedPort;
            _portBox.Checked = fixedPort > 0;
            _portBox.Margin = new Padding(3, 6, 3, 3);
            _portNum.Value = fixedPort > 0 ? fixedPort : LlamaServer.DefaultPort;
            _portNum.Margin = new Padding(2, 4, 3, 3);
            _portNum.Enabled = _portBox.Checked;
            t.Controls.Add(L("Port:"), 0, 5);
            t.Controls.Add(Row(_portBox, _portNum, _apiLabel, _copyApiBtn), 1, 5);

            // row 6: extra options
            _extraBox.Text = LlamaServer.ExtraOptions;
            t.Controls.Add(L("Extra options:"), 0, 6);
            t.Controls.Add(_extraBox, 1, 6);

            // row 7: status + buttons
            t.Controls.Add(L("Server:"), 0, 7);
            t.Controls.Add(Row(_statusLabel, _startBtn, _stopBtn, _restartBtn, _copyCmdBtn, _folderBtn), 1, 7);

            // row 8: command line
            t.Controls.Add(L("Command line:"), 0, 8);
            t.Controls.Add(_cmdBox, 1, 8);

            // row 9: log
            _logBox.Font = new Font("Consolas", 8.5f);
            _logBox.BackColor = Color.FromArgb(250, 250, 250);
            t.Controls.Add(L("Log:"), 0, 9);
            t.Controls.Add(_logBox, 1, 9);
            for (int i = 0; i < 9; i++) t.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            t.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            Controls.Add(t);

            _tip.SetToolTip(_effortBox, "How hard Qwen4 thinks before answering.\n" +
                "high = default (good for code), xhigh = longest, low = quicker, off = no thinking (fastest, weaker).\n" +
                "Changing it restarts the server on the next question.");
            _tip.SetToolTip(_mtpBox, "Multi-token prediction: the model guesses 2 words ahead and checks them (about 1.2-1.35x faster).\n" +
                "If the server won't start with this on, turn it off (the model file may not have the MTP part).");
            _tip.SetToolTip(_fitBox, "On: llama.cpp measures the free graphics memory and puts as much of the model on the card as fits\n" +
                "(the parts used for every word first, then experts); the rest stays in RAM. The AI tab's Experts on GPU / GPU limit aren't used.\n" +
                "Off: the AI tab's Experts on GPU number decides.");
            _tip.SetToolTip(_marginBox, "Graphics memory left free for Windows and the screen.\n" +
                "Lower = more of the model on the card (faster, less RAM). Driver crash or stutter: raise it (768 or 1024).");
            _tip.SetToolTip(_extraBox, "Your own llama-server options, added at the END of the command line.\n" +
                "A later option wins over an earlier one, e.g. \"-c 16384\" or \"--n-cpu-moe 34\" or \"--moe-cache-mib 1024\".\n" +
                "Used on the next start.");
            _tip.SetToolTip(_visionBox, "On: loads the model's vision part (mmproj file), so it can look at images. Uses about 0.9 GB more.\n" +
                "Off: \"--no-mmproj\" (text only, like before).\n" +
                "To keep the vision part in RAM instead of on the card, add \"--no-mmproj-offload\" to Extra options.\n" +
                "Changing it restarts the server on the next question.");
            _tip.SetToolTip(_portBox, "On: the server always uses this port (default " + LlamaServer.DefaultPort + "), so VS Code (Custom Endpoint / Continue)\n" +
                "or Visual Studio 2026 (Bring Your Own Model) can connect to the same running model.\n" +
                "Off: a free port is picked at each start (nothing else can find it).\n" +
                "Only this PC can connect (127.0.0.1). The server runs only while CinderCode Forge is open.\n" +
                "One question at a time: if another program asks while this app answers, it waits.");
            _tip.SetToolTip(_copyApiBtn, "Copies the address to paste into VS Code / Visual Studio as the endpoint (base URL).\nNo API key is needed: type anything if a tool insists.");
            _tip.SetToolTip(_visionPickBtn, "Pick the vision file (mmproj*.gguf) by hand.\nNot picked = the app looks for mmproj*.gguf in the Qwen4 model's folder.");
            _tip.SetToolTip(_visionDownloadBtn, "Downloads " + LlamaServer.MmprojFile + " (about 0.9 GB) into the Qwen4 model's folder.\n" + LlamaServer.MmprojUrl);
            _tip.SetToolTip(_downloadBtn, "Gets the newest Windows Vulkan build (works on AMD cards) from github.com/ggml-org/llama.cpp\n" +
                "and unpacks it to " + LlamaServer.InstallRoot + ". New model types need a new llama.cpp: click this.");

            _browseBtn.Click += (s, e) => BrowseExe();
            _downloadBtn.Click += async (s, e) => await DownloadOrCancel();
            _effortBox.SelectedIndexChanged += (s, e) => { LlamaServer.ReasoningEffort = (string)_effortBox.SelectedItem; SettingChanged(); };
            _mtpBox.CheckedChanged += (s, e) => { LlamaServer.UseMtp = _mtpBox.Checked; SettingChanged(); };
            _contextBox.SelectedIndexChanged += (s, e) =>
            {
                if (_contextBox.SelectedIndex >= 0) LlamaServer.ContextTokens = LlamaServer.ContextChoices[_contextBox.SelectedIndex];
                SettingChanged();
            };
            _tip.SetToolTip(_contextBox, "How much the model can see at once (question + files + thinking + answer).\n" +
                "32K = normal questions. 64K or 128K for the Agent and for Visual Studio's Copilot agent (they read files step by step).\n" +
                "More takes more graphics memory, so a few more experts go to RAM (a bit slower). Restarts the server on the next question.");
            _extraBox.Leave += (s, e) => SaveExtra();
            _visionBox.CheckedChanged += (s, e) => { LlamaServer.PictureInput = _visionBox.Checked; SettingChanged(); };
            _visionPickBtn.Click += (s, e) => PickVisionFile();
            _portBox.CheckedChanged += (s, e) => { _portNum.Enabled = _portBox.Checked; SavePort(); };
            _portNum.ValueChanged += (s, e) => SavePort();
            _copyApiBtn.Click += (s, e) => Clipboard.SetText(_ai.Server.ApiAddress);
            _visionDownloadBtn.Click += async (s, e) => await DownloadVisionOrCancel();
            _fitBox.CheckedChanged += (s, e) => { LlamaServer.AutoFit = _fitBox.Checked; _marginBox.Enabled = _fitBox.Checked; SettingChanged(); };
            _marginBox.ValueChanged += (s, e) => { LlamaServer.FitMarginMb = (int)_marginBox.Value; SettingChanged(); };
            _marginBox.Enabled = _fitBox.Checked;
            _startBtn.Click += async (s, e) => { SaveExtra(); await RunStart(); };
            _stopBtn.Click += (s, e) => { _stop(); _changedWhileRunning = false; RefreshState(); };
            _restartBtn.Click += async (s, e) => { SaveExtra(); _stop(); await RunStart(); };
            _copyCmdBtn.Click += (s, e) => { if (_cmdBox.Text.Length > 0) Clipboard.SetText(_cmdBox.Text); };
            _folderBtn.Click += (s, e) =>
            {
                string exe = LlamaServer.ExePath;
                string dir = !string.IsNullOrEmpty(exe) && File.Exists(exe) ? Path.GetDirectoryName(exe) : LlamaServer.InstallRoot;
                Directory.CreateDirectory(dir);
                Process.Start(new ProcessStartInfo("explorer.exe", "\"" + dir + "\"") { UseShellExecute = true });
            };

            // live log
            foreach (var line in _ai.Server.LogLines()) _logBox.AppendText(line + Environment.NewLine);
            _ai.Server.LogLine += OnLogLine;
            FormClosed += (s, e) => { _ai.Server.LogLine -= OnLogLine; _timer.Stop(); SaveExtra(); _visionCts?.Cancel(); };
            _timer.Tick += (s, e) => { FlushLog(); RefreshState(); };
            _timer.Start();

            Shown += async (s, e) => await RefreshVersion();
            RefreshState();
        }

        private void OnLogLine(string line) { lock (_pendingLog) _pendingLog.Add(line); }

        private void FlushLog()
        {
            string[] lines;
            lock (_pendingLog) { if (_pendingLog.Count == 0) return; lines = _pendingLog.ToArray(); _pendingLog.Clear(); }
            if (_logBox.TextLength > 400_000) _logBox.Text = _logBox.Text.Substring(200_000);
            _logBox.AppendText(string.Join(Environment.NewLine, lines) + Environment.NewLine);
        }

        private void SavePort()
        {
            int port = _portBox.Checked ? (int)_portNum.Value : 0;
            if (port == LlamaServer.FixedPort) return;
            LlamaServer.FixedPort = port;
            SettingChanged();
        }

        private void SaveExtra()
        {
            if (_extraBox.Text.Trim() == LlamaServer.ExtraOptions.Trim()) return;
            LlamaServer.ExtraOptions = _extraBox.Text.Trim();
            SettingChanged();
        }

        private void SettingChanged()
        {
            if (_ai.Server.IsRunning) _changedWhileRunning = true;
            try { _settingsChanged?.Invoke(); } catch { }
            RefreshState();
        }

        private void RefreshState()
        {
            var srv = _ai.Server;
            bool busy = _busy();
            string exe = LlamaServer.ExePath ?? "";
            if (_exeBox.Text != exe) _exeBox.Text = exe;
            _cmdBox.Text = srv.CommandLine;

            if (srv.IsStarting) { _statusLabel.Text = "Loading the model..."; _statusLabel.ForeColor = Color.DarkOrange; }
            else if (srv.IsReady && srv.IsRunning)
            {
                _statusLabel.Text = "Running (port " + srv.Port + ")" + (_changedWhileRunning ? " - your changes are used after Restart (or on the next question)" : "");
                _statusLabel.ForeColor = _changedWhileRunning ? Color.DarkOrange : Color.Green;
            }
            else { _statusLabel.Text = "Stopped"; _statusLabel.ForeColor = Color.DimGray; }

            RefreshVision();
            string api = _ai.Server.IsRunning || LlamaServer.FixedPort > 0 ? _ai.Server.ApiAddress : "(port picked at start)";
            if (_apiLabel.Text != api) _apiLabel.Text = api;
            _copyApiBtn.Enabled = _ai.Server.IsRunning || LlamaServer.FixedPort > 0;

            bool picked = _serverModelPicked();
            bool haveExe = File.Exists(exe);
            _startBtn.Enabled = !busy && picked && haveExe && !srv.IsRunning && _dlCts == null;
            _stopBtn.Enabled = !busy && srv.IsRunning;
            _restartBtn.Enabled = !busy && picked && haveExe && srv.IsRunning && _dlCts == null;
            _tip.SetToolTip(_startBtn, picked ? "Start the server with the AI tab's settings (Use GPU, Experts on GPU, CPU threads, GPU limit)."
                                              : "Pick \"Qwen4 35B\" in the AI tab's model list first.");
        }

        private async Task RunStart()
        {
            if (!_serverModelPicked())
            {
                MessageBox.Show(this, "Pick \"Qwen4 35B\" in the AI tab's model list first.", Text);
                return;
            }
            _changedWhileRunning = false;
            _startBtn.Enabled = _restartBtn.Enabled = false;
            _statusLabel.Text = "Loading the model...";
            _statusLabel.ForeColor = Color.DarkOrange;
            await _start();
            RefreshState();
        }

        // ---------------------------------------------------------
        //  picture input (vision file)
        // ---------------------------------------------------------
        /// <summary>Where the Qwen4 model file is (null = not set up yet).</summary>
        private static string ServerModelPath()
        {
            var m = AiEngine.Models.FirstOrDefault(x => x.UsesServer);
            return m == null ? null : AiEngine.GetModelPath(m);
        }

        private void RefreshVision()
        {
            if (_visionCts != null) return;   // the label shows the download progress
            string found = LlamaServer.FindMmproj(ServerModelPath());
            string text;
            Color color;
            if (found != null)
            {
                bool loaded = _ai.Server.HasVision && string.Equals(_ai.Server.VisionFile, found, StringComparison.OrdinalIgnoreCase);
                text = Path.GetFileName(found) + (loaded ? " (loaded)" : "");
                color = loaded ? Color.Green : Color.DimGray;
            }
            else
            {
                text = "no vision file yet";
                color = _visionBox.Checked ? Color.DarkOrange : Color.DimGray;
            }
            if (_visionFileLabel.Text != text) _visionFileLabel.Text = text;
            _visionFileLabel.ForeColor = color;
            _tip.SetToolTip(_visionFileLabel, found ?? "Looks for mmproj*.gguf in the Qwen4 model's folder.");
        }

        private void PickVisionFile()
        {
            using var dlg = new OpenFileDialog { Filter = "Vision file (mmproj*.gguf)|mmproj*.gguf|GGUF files (*.gguf)|*.gguf", Title = "Pick the vision file (mmproj)" };
            string cur = LlamaServer.FindMmproj(ServerModelPath()) ?? ServerModelPath();
            if (!string.IsNullOrEmpty(cur) && File.Exists(cur)) dlg.InitialDirectory = Path.GetDirectoryName(cur);
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            LlamaServer.MmprojPath = dlg.FileName;
            SettingChanged();
        }

        private async Task DownloadVisionOrCancel()
        {
            if (_visionCts != null) { _visionCts.Cancel(); return; }
            string model = ServerModelPath();
            string folder = !string.IsNullOrEmpty(model) && File.Exists(model) ? Path.GetDirectoryName(model) : AiEngine.DefaultModelFolder;
            string target = Path.Combine(folder, LlamaServer.MmprojFile);
            if (File.Exists(target) &&
                MessageBox.Show(this, LlamaServer.MmprojFile + " is already in\n" + folder + "\n\nDownload it again?", Text,
                                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            _visionCts = new CancellationTokenSource();
            _visionDownloadBtn.Text = "Cancel download";
            _visionFileLabel.ForeColor = Color.DimGray;
            var progress = new Progress<(long done, long total)>(p =>
                _visionFileLabel.Text = p.total > 0
                    ? $"downloading... {p.done / 1048576} / {p.total / 1048576} MB"
                    : $"downloading... {p.done / 1048576} MB");
            try
            {
                await AiEngine.DownloadAsync(LlamaServer.MmprojUrl, target, progress, _visionCts.Token);
                // found by itself next to the model, unless a file was picked by hand somewhere else
                string picked = LlamaServer.MmprojPath;
                if (!string.IsNullOrEmpty(picked) && !string.Equals(picked, target, StringComparison.OrdinalIgnoreCase))
                    LlamaServer.MmprojPath = target;
                SettingChanged();
                if (!IsDisposed)
                    MessageBox.Show(this, "Vision file ready:\n" + target +
                        (_visionBox.Checked ? "" : "\n\nTick \"Picture input\" to use it."), Text);
            }
            catch (OperationCanceledException) { }
            catch (Exception ex)
            {
                if (!IsDisposed)
                    MessageBox.Show(this, "Download failed:\n" + ex.Message +
                        "\n\nIf it says 404, the file has another name on the model page: download it by hand from\n" +
                        "huggingface.co/unsloth/Qwen4-35B-A3B-GGUF and use \"Pick file...\".", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                _visionCts.Dispose();
                _visionCts = null;
                if (!IsDisposed)
                {
                    _visionDownloadBtn.Text = "Download vision file";
                    RefreshVision();
                }
            }
        }

        private void BrowseExe()
        {
            using var dlg = new OpenFileDialog { Filter = "llama-server.exe|llama-server.exe|Programs (*.exe)|*.exe", Title = "Pick llama-server.exe" };
            string cur = LlamaServer.ExePath;
            if (!string.IsNullOrEmpty(cur) && File.Exists(cur)) dlg.InitialDirectory = Path.GetDirectoryName(cur);
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            LlamaServer.ExePath = dlg.FileName;
            SettingChanged();
            _ = RefreshVersion();
        }

        private async Task RefreshVersion()
        {
            string exe = LlamaServer.ExePath;
            if (string.IsNullOrEmpty(exe) || !File.Exists(exe))
            {
                _versionLabel.Text = "not set up yet - click Download";
                _versionLabel.ForeColor = Color.DarkOrange;
                return;
            }
            _versionLabel.Text = "checking...";
            _versionLabel.ForeColor = Color.DimGray;
            var (build, text) = await LlamaServer.GetVersionAsync(exe);
            if (IsDisposed) return;
            if (build == 0)
            {
                _versionLabel.Text = "unknown (" + text.Split('\n')[0].Trim() + ")";
                _versionLabel.ForeColor = Color.DarkOrange;
            }
            else if (build < LlamaServer.MinBuildQwen4)
            {
                _versionLabel.Text = "build " + build + " - too old for Qwen4 (needs " + LlamaServer.MinBuildQwen4 + "+)";
                _versionLabel.ForeColor = Color.Red;
            }
            else
            {
                _versionLabel.Text = "build " + build + " - OK for Qwen4";
                _versionLabel.ForeColor = Color.Green;
            }
        }

        private async Task DownloadOrCancel()
        {
            if (_dlCts != null) { _dlCts.Cancel(); return; }
            if (_ai.Server.IsRunning && _busy())
            {
                MessageBox.Show(this, "Wait until the AI has finished answering.", Text);
                return;
            }
            _dlCts = new CancellationTokenSource();
            _downloadBtn.Text = "Cancel download";
            RefreshState();
            var progress = new Progress<string>(s => _versionLabel.Text = s);
            _versionLabel.ForeColor = Color.DimGray;
            try
            {
                var (tag, exe) = await LlamaServer.DownloadLatestAsync(progress, _dlCts.Token);
                _changedWhileRunning = _ai.Server.IsRunning;
                await RefreshVersion();
                MessageBox.Show(this, "llama.cpp " + tag + " is ready:\n" + exe +
                    (_ai.Server.IsRunning ? "\n\nThe server still runs the old one: click Restart to use it." : ""), Text);
            }
            catch (OperationCanceledException) { await RefreshVersion(); }
            catch (Exception ex)
            {
                await RefreshVersion();
                MessageBox.Show(this, "Download failed:\n" + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                _dlCts.Dispose();
                _dlCts = null;
                _downloadBtn.Text = "Download newest llama.cpp (Vulkan)";
                RefreshState();
            }
        }
    }
}
