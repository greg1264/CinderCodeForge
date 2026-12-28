// CinderCode Forge - Copyright (C) 2026 Gform
// SPDX-License-Identifier: GPL-3.0-or-later. Additional terms (keep the credit, mark changes): see NOTICE.md

using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace CppSnippetPad
{
    /// <summary>
    /// The Diagram window: draws the last answer's ```mermaid blocks with the bundled mermaid.js in WebView2 (offline),
    /// with Save HTML (interactive) / Save PNG / Save SVG / Copy text. One window, reused.
    /// </summary>
    internal sealed class DiagramForm : Form
    {
        private readonly WebView2 _web = new() { Dock = DockStyle.Fill };
        private readonly Label _status = new() { AutoSize = true, ForeColor = Color.Gray, Padding = new Padding(8, 6, 0, 0) };
        private List<string> _diagrams = new();
        private IReadOnlyList<Diagrams.Snippet> _snippets = Array.Empty<Diagrams.Snippet>();
        private bool _dark;
        private string _folder;
        private bool _ready;

        /// <summary>Errors from the last draw (Mermaid syntax), or null.</summary>
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]   // .NET 9+: WFO1000
        public string LastErrors { get; private set; }
        public event Action<string> Drawn;   // "ok" or "errors:..."

        public DiagramForm()
        {
            Text = "Diagram";
            Width = 1300; Height = 800;
            StartPosition = FormStartPosition.CenterParent;
            var bar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 34, Padding = new Padding(4) };
            Button B(string text, EventHandler click) { var b = new Button { Text = text, AutoSize = true }; b.Click += click; bar.Controls.Add(b); return b; }
            B("Save HTML...", async (s, e) => await SaveHtml());
            B("Save PNG...", async (s, e) => await SavePng());
            B("Save SVG...", async (s, e) => await SaveSvg());
            B("Copy Mermaid text", (s, e) => { if (_diagrams.Count > 0) Clipboard.SetText(string.Join("\n\n", _diagrams)); });
            bar.Controls.Add(_status);
            Controls.Add(_web);
            Controls.Add(bar);
            _web.WebMessageReceived += (s, e) =>
            {
                string msg = e.TryGetWebMessageAsString();
                LastErrors = msg.StartsWith("errors:") ? msg.Substring(7) : null;
                _status.Text = LastErrors == null ? _diagrams.Count + " diagram" + (_diagrams.Count == 1 ? "" : "s") : "Mermaid error (shown in red)";
                Drawn?.Invoke(msg);
            };
        }

        private async Task EnsureReady()
        {
            if (_ready) return;
            string mermaid = Path.Combine(AppContext.BaseDirectory, "Mermaid", "mermaid.min.js");
            if (!File.Exists(mermaid)) throw new FileNotFoundException("mermaid.min.js isn't next to the app (Mermaid folder)", mermaid);
            _folder = Path.Combine(Path.GetTempPath(), "CinderCodeDiagram");
            Directory.CreateDirectory(_folder);
            string copy = Path.Combine(_folder, "mermaid.min.js");
            if (!File.Exists(copy) || new FileInfo(copy).Length != new FileInfo(mermaid).Length) File.Copy(mermaid, copy, true);
            var env = await CoreWebView2Environment.CreateAsync(null,
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "CppSnippetPad", "webview2"));
            await _web.EnsureCoreWebView2Async(env);
            _web.CoreWebView2.SetVirtualHostNameToFolderMapping("cindercode.diagram", _folder, CoreWebView2HostResourceAccessKind.Deny);
            _web.CoreWebView2.Settings.AreDevToolsEnabled = false;
            _web.CoreWebView2.Settings.IsZoomControlEnabled = false;   // the page zooms the chart itself (Ctrl+wheel, + / -)
            _web.CoreWebView2.Settings.IsWebMessageEnabled = true;
            _ready = true;
        }

        /// <summary>Draws these diagrams (replaces what was shown).</summary>
        public async Task ShowDiagrams(IReadOnlyList<string> diagrams, IReadOnlyList<Diagrams.Snippet> snippets, bool dark)
        {
            _diagrams = diagrams.ToList();
            _snippets = snippets ?? Array.Empty<Diagrams.Snippet>();
            _dark = dark;
            _status.Text = "drawing...";
            await EnsureReady();
            File.WriteAllText(Path.Combine(_folder, "diagram.html"), Diagrams.Page(_diagrams, snippets, dark), new UTF8Encoding(false));
            _web.CoreWebView2.Navigate("https://cindercode.diagram/diagram.html?t=" + DateTime.Now.Ticks);
        }

        /// <summary>One .html file that works like this window (zoom, drag, box and code links) in any browser, offline.</summary>
        private async Task SaveHtml()
        {
            if (!_ready || _diagrams.Count == 0) return;
            string json = await _web.CoreWebView2.ExecuteScriptAsync(Diagrams.DrawnJs);
            var drawn = JsonSerializer.Deserialize<List<string>>(json) ?? new List<string>();
            if (drawn.Count == 0) { _status.Text = "nothing drawn"; return; }
            using var dlg = new SaveFileDialog { Filter = "Interactive page (*.html)|*.html", FileName = "diagram.html" };
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            try
            {
                File.WriteAllText(dlg.FileName, Diagrams.Page(_diagrams, _snippets, _dark, drawn, Path.GetFileNameWithoutExtension(dlg.FileName)), new UTF8Encoding(false));
                _status.Text = "saved " + Path.GetFileName(dlg.FileName);
            }
            catch (Exception ex) { _status.Text = "couldn't save: " + ex.Message; }
        }

        private async Task SavePng()
        {
            if (!_ready || _diagrams.Count == 0) return;
            using var dlg = new SaveFileDialog { Filter = "PNG picture (*.png)|*.png", FileName = "diagram.png" };
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            using var fs = File.Create(dlg.FileName);
            await _web.CoreWebView2.CapturePreviewAsync(CoreWebView2CapturePreviewImageFormat.Png, fs);   // what is on screen
            _status.Text = "saved " + Path.GetFileName(dlg.FileName);
        }

        private async Task SaveSvg()
        {
            if (!_ready || _diagrams.Count == 0) return;
            string json = await _web.CoreWebView2.ExecuteScriptAsync("Array.from(document.querySelectorAll('svg')).map(s=>new XMLSerializer().serializeToString(s))");
            var svgs = JsonSerializer.Deserialize<List<string>>(json) ?? new List<string>();
            if (svgs.Count == 0) { _status.Text = "nothing drawn"; return; }
            using var dlg = new SaveFileDialog { Filter = "SVG picture (*.svg)|*.svg", FileName = "diagram.svg" };
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            for (int i = 0; i < svgs.Count; i++)
            {
                string path = i == 0 ? dlg.FileName : Path.Combine(Path.GetDirectoryName(dlg.FileName), Path.GetFileNameWithoutExtension(dlg.FileName) + "-" + (i + 1) + ".svg");
                File.WriteAllText(path, svgs[i], new UTF8Encoding(false));
            }
            _status.Text = "saved " + svgs.Count + " SVG file" + (svgs.Count == 1 ? "" : "s");
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // keep the window (and its browser) for the next diagram
            if (e.CloseReason == CloseReason.UserClosing) { e.Cancel = true; Hide(); return; }
            base.OnFormClosing(e);
        }
    }
}
