// CinderCode Forge - Copyright (C) 2026 Gform
// SPDX-License-Identifier: GPL-3.0-or-later. Additional terms (keep the credit, mark changes): see NOTICE.md

using System.Diagnostics;
using System.Net.Http;
using System.Text;
using System.Collections.Concurrent;

namespace CppSnippetPad
{
    /// <summary>
    /// Local image generation with Qwen-Image-2.1 (Q4 DiT + Q8 text encoder) via stable-diffusion.cpp.
    /// Offline once the three model files and the sd-cli binary are downloaded.
    /// GPU limit + RAM spillover via --offload-to-cpu and --vae-tiling.
    /// </summary>
    public sealed class ImageEngine : IDisposable
    {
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

        public static string ModelsFolder =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "CppSnippetPad", "models");

        // Q4 DiT + Q8 encoder + VAE (original preferred combo that worked the first time)
        public const string DitFile = "qwen-image-2.1-Q4_K_M.gguf";
        public const string DitUrl = "https://huggingface.co/unsloth/Qwen-Image-2.1-GGUF/resolve/main/qwen-image-2.1-Q4_K_M.gguf";
        public const string EncoderFile = "Qwen3VL-8B-Instruct-Q8_0.gguf";
        public const string EncoderUrl = "https://huggingface.co/Qwen/Qwen3-VL-8B-Instruct-GGUF/resolve/main/Qwen3VL-8B-Instruct-Q8_0.gguf";
        public const string VaeFile = "qwen_image_2.1_vae_bf16.safetensors";
        public const string VaeUrl = "https://huggingface.co/Comfy-Org/Qwen-Image-2.1/resolve/main/vae/qwen_image_2.1_vae_bf16.safetensors";

        public static string DitPath => Path.Combine(ModelsFolder, DitFile);
        public static string EncoderPath => Path.Combine(ModelsFolder, EncoderFile);
        public static string VaePath => Path.Combine(ModelsFolder, VaeFile);

        public static bool ModelsReady =>
            File.Exists(DitPath) && File.Exists(EncoderPath) && File.Exists(VaePath);

        /// <summary>Path to sd-cli.exe (null = not set up).</summary>
        public static string ExePath
        {
            get => Read("image-sd-exe.txt");
            set => Write("image-sd-exe.txt", value);
        }

        public static bool ExeReady => !string.IsNullOrEmpty(ExePath) && File.Exists(ExePath);

        /// <summary>Download the three model files if missing. Progress reports "Downloading X...".</summary>
        public static async Task DownloadModelsAsync(IProgress<string> status, CancellationToken ct)
        {
            Directory.CreateDirectory(ModelsFolder);
            await DownloadOne(DitUrl, DitPath, DitFile, status, ct);
            await DownloadOne(EncoderUrl, EncoderPath, EncoderFile, status, ct);
            await DownloadOne(VaeUrl, VaePath, VaeFile, status, ct);
            status?.Report("Models ready.");
        }

        private static async Task DownloadOne(string url, string path, string name, IProgress<string> status, CancellationToken ct)
        {
            if (File.Exists(path)) { status?.Report(name + " already present."); return; }
            status?.Report("Downloading " + name + "...");
            var progress = new Progress<(long done, long total)>(p =>
                status?.Report($"Downloading {name}... {p.done / 1048576.0:0} MB" + (p.total > 0 ? $" of {p.total / 1048576.0:0} MB" : "")));
            await AiEngine.DownloadAsync(url, path, progress, ct);
        }

        /// <summary>Download a Windows Vulkan build of stable-diffusion.cpp (sd-cli.exe). Sets ExePath.</summary>
        public static async Task DownloadBinaryAsync(IProgress<string> status, CancellationToken ct)
        {
            status?.Report("Asking GitHub for newest stable-diffusion.cpp...");
            var req = new HttpRequestMessage(HttpMethod.Get, "https://api.github.com/repos/leejet/stable-diffusion.cpp/releases?per_page=20");
            req.Headers.UserAgent.ParseAdd("CppSnippetPad/1.0");
            req.Headers.Accept.ParseAdd("application/vnd.github+json");
            using var resp = await new HttpClient().SendAsync(req, ct);
            string json = await resp.Content.ReadAsStringAsync(ct);
            if (!resp.IsSuccessStatusCode) throw new InvalidOperationException("GitHub said " + (int)resp.StatusCode);

            string url = null, name = null, tag = null;
            using (var doc = System.Text.Json.JsonDocument.Parse(json))
            {
                foreach (var rel in doc.RootElement.EnumerateArray())
                {
                    if (rel.TryGetProperty("draft", out var d) && d.ValueKind == System.Text.Json.JsonValueKind.True) continue;
                    tag = rel.GetProperty("tag_name").GetString();
                    foreach (var a in rel.GetProperty("assets").EnumerateArray())
                    {
                        string n = a.GetProperty("name").GetString();
                        if (n.Contains("bin-win-vulkan-x64", StringComparison.OrdinalIgnoreCase) && n.EndsWith(".zip"))
                        {
                            name = n;
                            url = a.GetProperty("browser_download_url").GetString();
                            break;
                        }
                    }
                    if (url != null) break;
                }
            }
            if (url == null) throw new InvalidOperationException("No Windows Vulkan zip found in recent releases.");

            string installRoot = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "CppSnippetPad", "sd.cpp");
            Directory.CreateDirectory(installRoot);
            string zip = Path.Combine(installRoot, name);
            var progress = new Progress<(long done, long total)>(p =>
                status?.Report($"Downloading {name}... {p.done / 1048576.0:0} MB" + (p.total > 0 ? $" of {p.total / 1048576.0:0} MB" : "")));
            await AiEngine.DownloadAsync(url, zip, progress, ct);

            status?.Report("Unpacking...");
            string folder = Path.Combine(installRoot, tag);
            if (Directory.Exists(folder)) Directory.Delete(folder, true);
            System.IO.Compression.ZipFile.ExtractToDirectory(zip, folder);
            File.Delete(zip);

            // find sd-cli.exe
            string exe = Directory.GetFiles(folder, "sd-cli.exe", SearchOption.AllDirectories).FirstOrDefault();
            if (exe == null) throw new InvalidOperationException("sd-cli.exe not found after unpack.");
            ExePath = exe;
            status?.Report("sd-cli ready: " + exe);
        }

        /// <summary>Generate one image. Returns the output PNG path, or throws with the last log lines.</summary>
        public static async Task<string> GenerateAsync(
            string prompt, int width, int height, int steps, float cfg, int seed, bool offloadToCpu, string outputPath,
            IProgress<string> status, CancellationToken ct)
        {
            if (!ExeReady) throw new InvalidOperationException("sd-cli not set up. Use Download binary first.");
            if (!ModelsReady) throw new InvalidOperationException("Models not downloaded yet.");

            var args = new StringBuilder();
            args.Append($"--diffusion-model \"{DitPath}\" ");
            args.Append($"--llm \"{EncoderPath}\" ");
            args.Append($"--vae \"{VaePath}\" ");
            args.Append($"-p \"{prompt.Replace("\"", "\\\"")}\" ");
            args.Append($"-W {width} -H {height} ");
            args.Append($"--steps {steps} --cfg-scale {cfg.ToString(System.Globalization.CultureInfo.InvariantCulture)} --sampling-method euler --flow-shift 3 ");
            if (seed >= 0) args.Append($"--seed {seed} ");
            args.Append("--negative-prompt \"blurry, noisy, grainy, pixelated, oversaturated, high frequency noise, artifacts, text, watermark, border, edge halo\" ");
            if (offloadToCpu)
                args.Append("--offload-to-cpu --vae-tiling --backend te=cpu ");
            else
                args.Append("--vae-tiling ");
            args.Append($"-o \"{outputPath}\" -v");

            status?.Report("Starting sd-cli (loading models)...");
            // Kill any leftover sd-cli from previous runs so they don't pile up
            KillAllSdCli();

            var psi = new ProcessStartInfo(ExePath, args.ToString())
            {
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                StandardOutputEncoding = Encoding.UTF8,
                StandardErrorEncoding = Encoding.UTF8,
                WorkingDirectory = Path.GetDirectoryName(ExePath),
            };

            var log = new System.Collections.Concurrent.ConcurrentQueue<string>();
            void AddLog(string line)
            {
                if (string.IsNullOrEmpty(line)) return;
                log.Enqueue(line);
                while (log.Count > 40) log.TryDequeue(out _);
                // surface short progress if the line looks useful
                if (line.Contains("step", StringComparison.OrdinalIgnoreCase) ||
                    line.Contains("sample", StringComparison.OrdinalIgnoreCase) ||
                    line.Contains("%", StringComparison.OrdinalIgnoreCase))
                    status?.Report(line.Trim());
            }

            using var p = new Process { StartInfo = psi, EnableRaisingEvents = true };
            p.OutputDataReceived += (s, e) => AddLog(e.Data);
            p.ErrorDataReceived += (s, e) => AddLog(e.Data);
            if (!p.Start()) throw new InvalidOperationException("sd-cli.exe would not start.");
            p.BeginOutputReadLine();
            p.BeginErrorReadLine();

            var deadline = DateTime.Now.AddMinutes(15);
            int tick = 0;
            try
            {
                while (!p.HasExited)
                {
                    ct.ThrowIfCancellationRequested();
                    if (DateTime.Now > deadline)
                    {
                        try { p.Kill(true); } catch { }
                        throw new TimeoutException("Generation took longer than 15 minutes. Last lines:\n" + string.Join("\n", log));
                    }
                    tick++;
                    if (tick % 4 == 0) // every ~2 s
                    {
                        int secs = (int)(DateTime.Now - p.StartTime).TotalSeconds;
                        string lastLine = log.TryPeek(out var l) ? l : "loading models...";
                        status?.Report($"Running... {secs} s | {lastLine.Trim()}");
                    }
                    await Task.Delay(500, ct);
                }
            }
            catch (OperationCanceledException)
            {
                try { if (!p.HasExited) p.Kill(true); } catch { }
                KillAllSdCli();
                throw;
            }
            catch (TimeoutException)
            {
                KillAllSdCli();
                throw;
            }

            string last = string.Join("\n", log);
            if (p.ExitCode != 0)
                throw new InvalidOperationException("sd-cli failed (exit " + p.ExitCode + "). Last lines:\n" + last);
            if (!File.Exists(outputPath))
                throw new InvalidOperationException("No output image produced. Last lines:\n" + last);

            status?.Report("Done: " + Path.GetFileName(outputPath));
            return outputPath;
        }

        // Real-ESRGAN x4 for large textures (generate at 768/1024 then upscale)
        public const string UpscaleFile = "RealESRGAN_x4plus.pth";
        public const string UpscaleUrl = "https://github.com/xinntao/Real-ESRGAN/releases/download/v0.1.0/RealESRGAN_x4plus.pth";
        public static string UpscalePath => Path.Combine(ModelsFolder, UpscaleFile);
        public static bool UpscaleReady => File.Exists(UpscalePath);

        public static async Task DownloadUpscaleAsync(IProgress<string> status, CancellationToken ct)
        {
            Directory.CreateDirectory(ModelsFolder);
            await DownloadOne(UpscaleUrl, UpscalePath, "RealESRGAN x4", status, ct);
            status?.Report("Upscaler ready.");
        }

        /// <summary>Upscale an existing image with Real-ESRGAN (x4 per repeat). Returns the output path.</summary>
        public static async Task<string> UpscaleAsync(string inputPath, int repeats, string outputPath,
            IProgress<string> status, CancellationToken ct)
        {
            if (!ExeReady) throw new InvalidOperationException("sd-cli not set up.");
            if (!UpscaleReady) throw new InvalidOperationException("Upscaler model missing. Download it first.");
            if (!File.Exists(inputPath)) throw new FileNotFoundException("Input image missing.", inputPath);

            var args = new StringBuilder();
            args.Append("-M upscale ");
            args.Append($"-i \"{inputPath}\" ");
            args.Append($"-o \"{outputPath}\" ");
            args.Append($"--upscale-model \"{UpscalePath}\" ");
            args.Append($"--upscale-repeats {Math.Max(1, repeats)} ");
            args.Append("--upscale-tile-size 128 -v");

            status?.Report("Starting ESRGAN upscale...");
            KillAllSdCli();

            var psi = new ProcessStartInfo(ExePath, args.ToString())
            {
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                StandardOutputEncoding = Encoding.UTF8,
                StandardErrorEncoding = Encoding.UTF8,
                WorkingDirectory = Path.GetDirectoryName(ExePath),
            };

            var log = new System.Collections.Concurrent.ConcurrentQueue<string>();
            void AddLog(string line)
            {
                if (string.IsNullOrEmpty(line)) return;
                log.Enqueue(line);
                while (log.Count > 30) log.TryDequeue(out _);
                status?.Report(line.Trim());
            }

            using var p = new Process { StartInfo = psi, EnableRaisingEvents = true };
            p.OutputDataReceived += (s, e) => AddLog(e.Data);
            p.ErrorDataReceived += (s, e) => AddLog(e.Data);
            if (!p.Start()) throw new InvalidOperationException("sd-cli.exe would not start.");
            p.BeginOutputReadLine();
            p.BeginErrorReadLine();

            var deadline = DateTime.Now.AddMinutes(20);
            try
            {
                while (!p.HasExited)
                {
                    ct.ThrowIfCancellationRequested();
                    if (DateTime.Now > deadline)
                    {
                        try { p.Kill(true); } catch { }
                        KillAllSdCli();
                        throw new TimeoutException("Upscale timed out.");
                    }
                    await Task.Delay(500, ct);
                }
            }
            catch (OperationCanceledException)
            {
                try { if (!p.HasExited) p.Kill(true); } catch { }
                KillAllSdCli();
                throw;
            }

            if (p.ExitCode != 0)
                throw new InvalidOperationException("Upscale failed (exit " + p.ExitCode + ").\n" + string.Join("\n", log));
            if (!File.Exists(outputPath))
                throw new InvalidOperationException("No upscaled image produced.");

            status?.Report("Upscale done: " + Path.GetFileName(outputPath));
            return outputPath;
        }

        /// <summary>Force-kill every sd-cli.exe so stuck generations don't accumulate.</summary>
        public static void KillAllSdCli()
        {
            try
            {
                foreach (var proc in Process.GetProcessesByName("sd-cli"))
                {
                    try { proc.Kill(true); } catch { }
                    try { proc.Dispose(); } catch { }
                }
            }
            catch { }
            // Fallback for stubborn trees
            try
            {
                var tk = Process.Start(new ProcessStartInfo("taskkill", "/F /IM sd-cli.exe /T")
                {
                    CreateNoWindow = true,
                    UseShellExecute = false,
                });
                tk?.WaitForExit(2000);
            }
            catch { }
        }

        public void Dispose() { /* nothing to free */ }
    }
}
