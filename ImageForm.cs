// CinderCode Forge - Copyright (C) 2026 Gform
// SPDX-License-Identifier: GPL-3.0-or-later. Additional terms (keep the credit, mark changes): see NOTICE.md

using System.Drawing;
using System.Windows.Forms;

namespace CppSnippetPad
{
    /// <summary>
    /// Simple dialog for Qwen-Image-2.1 generation. Opened from AI menu.
    /// </summary>
    public sealed class ImageForm : Form
    {
        private readonly TextBox _prompt = new()
        {
            Multiline = true,
            Height = 100,
            Width = 640,
            ScrollBars = ScrollBars.Vertical,
            Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top
        };
        private readonly NumericUpDown _width = new() { Minimum = 512, Maximum = 2048, Value = 768, Increment = 64, Width = 70 };
        private readonly NumericUpDown _height = new() { Minimum = 512, Maximum = 2048, Value = 768, Increment = 64, Width = 70 };
        private readonly NumericUpDown _steps = new() { Minimum = 4, Maximum = 50, Value = 25, Width = 60 };
        private readonly NumericUpDown _cfg = new() { Minimum = 1, Maximum = 10, DecimalPlaces = 1, Increment = 0.5m, Value = 3.5m, Width = 60 };
        private readonly NumericUpDown _seed = new() { Minimum = -1, Maximum = 999999999, Value = -1, Width = 90 };
        private readonly CheckBox _offload = new() { Text = "Offload to RAM (lower GPU use)", Checked = true, AutoSize = true };
        private readonly Button _downloadModels = new() { Text = "Download models (Q4+Q8)", AutoSize = true };
        private readonly Button _downloadBin = new() { Text = "Download sd-cli", AutoSize = true };
        private readonly Button _generate = new() { Text = "Generate", AutoSize = true };
        private readonly Button _diffuse = new() { Text = "Make Diffuse", AutoSize = true };
        private readonly Button _cancel = new() { Text = "Cancel", AutoSize = true, Enabled = false };
        private readonly Button _killAll = new() { Text = "Kill stuck sd-cli", AutoSize = true };
        private readonly Button _downloadUpscale = new() { Text = "Download ESRGAN x4", AutoSize = true };
        private readonly Button _upscale = new() { Text = "Upscale last (x4)", AutoSize = true };
        private string _lastOutput;
        private readonly PictureBox _preview = new() { Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.Black };
        private readonly Label _status = new() { Dock = DockStyle.Bottom, Height = 24, Text = "Ready." };
        private CancellationTokenSource _cts;

        public ImageForm()
        {
            Text = "Qwen-Image-2.1 (offline)";
            Size = new Size(720, 680);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.Sizable;
            MinimumSize = new Size(600, 500);

            var top = new Panel { Dock = DockStyle.Top, Height = 220, Padding = new Padding(8) };

            var promptLabel = new Label { Text = "Prompt: (8 GB GPU: use 768 or 1024, keep Offload checked)", AutoSize = true, Location = new Point(8, 8) };
            _prompt.Location = new Point(8, 28);
            _prompt.Width = top.ClientSize.Width - 16;
            _prompt.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top;

            var rowY = 140;
            var wLabel = new Label { Text = "Width:", AutoSize = true, Location = new Point(8, rowY) };
            _width.Location = new Point(55, rowY - 2);
            var hLabel = new Label { Text = "Height:", AutoSize = true, Location = new Point(140, rowY) };
            _height.Location = new Point(190, rowY - 2);
            var sLabel = new Label { Text = "Steps:", AutoSize = true, Location = new Point(280, rowY) };
            _steps.Location = new Point(325, rowY - 2);
            var cLabel = new Label { Text = "CFG:", AutoSize = true, Location = new Point(400, rowY) };
            _cfg.Location = new Point(435, rowY - 2);
            var seedLabel = new Label { Text = "Seed:", AutoSize = true, Location = new Point(510, rowY) };
            _seed.Location = new Point(550, rowY - 2);
            _offload.Location = new Point(650, rowY - 2);

            _downloadModels.Location = new Point(8, 175);
            _downloadBin.Location = new Point(200, 175);
            _generate.Location = new Point(340, 175);
            _diffuse.Location = new Point(420, 175);
            _cancel.Location = new Point(530, 175);
            _killAll.Location = new Point(510, 175);
            _downloadUpscale.Location = new Point(8, 205);
            _upscale.Location = new Point(200, 205);

            top.Controls.AddRange(new Control[]
            {
                promptLabel, _prompt,
                wLabel, _width, hLabel, _height, sLabel, _steps, cLabel, _cfg, seedLabel, _seed, _offload,
                _downloadModels, _downloadBin, _generate, _diffuse, _cancel, _killAll, _downloadUpscale, _upscale
            });

            Controls.Add(top);
            Controls.Add(_preview);
            Controls.Add(_status);

            _downloadModels.Click += async (s, e) => await DoDownloadModels();
            _downloadBin.Click += async (s, e) => await DoDownloadBin();
            _generate.Click += async (s, e) => await DoGenerate();
            _diffuse.Click += async (s, e) => await DoDiffuse();
            _cancel.Click += (s, e) =>
            {
                _cts?.Cancel();
                ImageEngine.KillAllSdCli();
            };
            _killAll.Click += (s, e) =>
            {
                ImageEngine.KillAllSdCli();
                _status.Text = "Killed any stuck sd-cli processes.";
            };
            _downloadUpscale.Click += async (s, e) => await DoDownloadUpscale();
            _upscale.Click += async (s, e) => await DoUpscale();

            UpdateStatus();
        }

        private void UpdateStatus()
        {
            string m = ImageEngine.ModelsReady ? "Models: ready" : "Models: missing";
            string b = ImageEngine.ExeReady ? "Binary: ready" : "Binary: missing";
            _status.Text = m + " | " + b;
        }

        private async Task DoDownloadModels()
        {
            _downloadModels.Enabled = false;
            _cts = new CancellationTokenSource();
            try
            {
                var prog = new Progress<string>(t => _status.Text = t);
                await ImageEngine.DownloadModelsAsync(prog, _cts.Token);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Download models"); }
            finally { _downloadModels.Enabled = true; UpdateStatus(); }
        }

        private async Task DoDownloadBin()
        {
            _downloadBin.Enabled = false;
            _cts = new CancellationTokenSource();
            try
            {
                var prog = new Progress<string>(t => _status.Text = t);
                await ImageEngine.DownloadBinaryAsync(prog, _cts.Token);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Download binary"); }
            finally { _downloadBin.Enabled = true; UpdateStatus(); }
        }

        private async Task DoDiffuse()
        {
            // Force a flat albedo-style prompt suitable for CryEngine terrain layers
            string basePrompt = string.IsNullOrWhiteSpace(_prompt.Text)
                ? "grass terrain"
                : _prompt.Text.Trim();
            _prompt.Text = basePrompt + ", seamless tileable diffuse albedo texture, flat lighting, no shadows, no highlights, top-down, natural color variation, soft edge blend, not noisy";
            await DoGenerate();
        }

        private async Task DoGenerate()
        {
            if (string.IsNullOrWhiteSpace(_prompt.Text)) { MessageBox.Show("Enter a prompt."); return; }
            _generate.Enabled = false;
            _cancel.Enabled = true;
            _cts = new CancellationTokenSource();
            try
            {
                string outDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyPictures), "CinderCodeForge");
                Directory.CreateDirectory(outDir);
                string outPath = Path.Combine(outDir, "qwen-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".png");
                var prog = new Progress<string>(t => _status.Text = t);
                string result = await ImageEngine.GenerateAsync(
                    _prompt.Text.Trim(),
                    (int)_width.Value, (int)_height.Value, (int)_steps.Value, (float)_cfg.Value, (int)_seed.Value,
                    _offload.Checked, outPath, prog, _cts.Token);
                _preview.Image?.Dispose();
                _preview.Image = Image.FromFile(result);
                _lastOutput = result;
                _status.Text = "Saved: " + result;
            }
            catch (OperationCanceledException)
            {
                _status.Text = "Cancelled.";
            }
            catch (Exception ex)
            {
                string msg = ex.Message;
                if (msg.Contains("allocate") || msg.Contains("memory") || msg.Contains("OutOf") || msg.Contains("prompt encoding") || msg.Contains("precheck"))
                    msg += "\n\nText encoder is forced to CPU when Offload is checked. If the DiT still fails the VRAM precheck, try a smaller resolution (1024 or 768) or uncheck Offload and close other GPU apps.";
                MessageBox.Show(msg, "Generate");
                _status.Text = "Failed — see message.";
            }
            finally
            {
                _generate.Enabled = true;
                _cancel.Enabled = false;
            }
        }

        private async Task DoDownloadUpscale()
        {
            _cts = new CancellationTokenSource();
            try
            {
                var prog = new Progress<string>(t => _status.Text = t);
                await ImageEngine.DownloadUpscaleAsync(prog, _cts.Token);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Download upscaler"); }
        }

        private async Task DoUpscale()
        {
            if (string.IsNullOrEmpty(_lastOutput) || !File.Exists(_lastOutput))
            {
                MessageBox.Show("Generate an image first.", "Upscale");
                return;
            }
            _cts = new CancellationTokenSource();
            _upscale.Enabled = false;
            _cancel.Enabled = true;
            try
            {
                string outPath = Path.Combine(Path.GetDirectoryName(_lastOutput),
                    Path.GetFileNameWithoutExtension(_lastOutput) + "-x4.png");
                var prog = new Progress<string>(t => _status.Text = t);
                string result = await ImageEngine.UpscaleAsync(_lastOutput, 1, outPath, prog, _cts.Token);
                _preview.Image?.Dispose();
                _preview.Image = Image.FromFile(result);
                _lastOutput = result;
                _status.Text = "Upscaled: " + result;
            }
            catch (OperationCanceledException) { _status.Text = "Cancelled."; }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Upscale"); _status.Text = "Upscale failed."; }
            finally { _upscale.Enabled = true; _cancel.Enabled = false; }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _cts?.Cancel();
            ImageEngine.KillAllSdCli();
            _preview.Image?.Dispose();
            base.OnFormClosing(e);
        }
    }
}
