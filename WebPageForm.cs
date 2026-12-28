// CinderCode Forge - Copyright (C) 2026 Gform
// SPDX-License-Identifier: GPL-3.0-or-later. Additional terms (keep the credit, mark changes): see NOTICE.md

using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace CppSnippetPad
{
    /// <summary>
    /// The page window: opens a web page from a folder in WebView2 (through a made-up https address, so ES modules work without a local
    /// server), and for Build &amp; fix runs it for a few seconds and collects the browser's own errors. It has its own browser profile, can't
    /// leave the page, open other windows, download files or use the camera and such.
    /// </summary>
    internal sealed class WebPageForm : Form
    {
        private WebView2 _web;
        private readonly Label _status = new() { AutoSize = true, ForeColor = Color.Gray, Padding = new Padding(8, 7, 0, 0) };
        private WebBuild.Report _report = new();
        private string _folder, _page;
        private bool _ready;

        public WebPageForm()
        {
            Text = "Web page";
            ClientSize = new Size(1280, 760);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Look.Back;
            var bar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 36, Padding = new Padding(4), BackColor = Look.Back };
            void B(string text, Action click) { var b = new Button { Text = text, AutoSize = true, FlatStyle = FlatStyle.Flat, ForeColor = Look.Text, TabStop = false }; b.Click += (s, e) => click(); bar.Controls.Add(b); }
            B("Reload", () => { if (_page != null) Open(_folder, _page); });
            B("Open the folder", () => { try { if (_folder != null) System.Diagnostics.Process.Start("explorer.exe", _folder); } catch { } });
            bar.Controls.Add(_status);
            Controls.Add(bar);
        }

        private async Task EnsureReady()
        {
            if (_ready) return;
            if (_web != null) { Controls.Remove(_web); _web.Dispose(); }
            _web = new WebView2 { Dock = DockStyle.Fill, DefaultBackgroundColor = Color.White };
            Controls.Add(_web);
            _web.BringToFront();      // docked after the bar
            // a profile of its own: a page the agent made shares nothing with the game or the diagrams
            var env = await CoreWebView2Environment.CreateAsync(null, Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "CppSnippetPad", "webview2-pages"));
            await _web.EnsureCoreWebView2Async(env);
            var core = _web.CoreWebView2;
            core.Settings.AreHostObjectsAllowed = false;
            core.Settings.IsWebMessageEnabled = false;
            core.Settings.AreDefaultScriptDialogsEnabled = true;
            core.Settings.IsStatusBarEnabled = false;
            core.NavigationStarting += (s, e) => { if (WebBuild.Local(e.Uri) == null && !e.Uri.StartsWith("about:")) { e.Cancel = true; _status.Text = "(the page wanted to go to " + e.Uri + ")"; } };
            core.NewWindowRequested += (s, e) => { e.Handled = true; _status.Text = "(the page wanted to open " + e.Uri + ")"; };
            core.PermissionRequested += (s, e) => e.State = CoreWebView2PermissionState.Deny;
            core.DownloadStarting += (s, e) => { e.Cancel = true; _status.Text = "(the page wanted to save a file: not from this window)"; };
            core.ProcessFailed += (s, e) => { _report.Put(null, 0, "page", "the browser stopped running the page (" + e.ProcessFailedKind + "): it probably uses far too much memory or never ends"); _ready = false; };
            foreach (string evt in WebBuild.Events)
                core.GetDevToolsProtocolEventReceiver(evt).DevToolsProtocolEventReceived += (s, e) => _report.Add(evt, e.ParameterObjectAsJson);
            foreach (string on in new[] { "Runtime.enable", "Log.enable", "Network.enable", "Page.enable" }) await core.CallDevToolsProtocolMethodAsync(on, "{}");
            await core.CallDevToolsProtocolMethodAsync("Network.setCacheDisabled", "{\"cacheDisabled\":true}");      // a fixed file must not come from the cache
            _ready = true;
        }

        /// <summary>Opens a page to look at and play.</summary>
        public async void Open(string folder, string page)
        {
            try
            {
                await EnsureReady();
                Go(folder, page);
                _status.Text = Path.Combine(folder, page.Replace('/', Path.DirectorySeparatorChar));
                _web.Focus();
            }
            catch (Exception ex) { _status.Text = "Can't open the page: " + ex.Message; }
        }

        private void Go(string folder, string page)
        {
            _folder = folder; _page = page;
            Text = "Web page - " + Path.GetFileName(folder.TrimEnd('\\', '/'));
            var core = _web.CoreWebView2;
            try { core.ClearVirtualHostNameToFolderMapping(WebBuild.Host); } catch { /* none yet */ }
            core.SetVirtualHostNameToFolderMapping(WebBuild.Host, folder, CoreWebView2HostResourceAccessKind.DenyCors);
            core.Navigate("https://" + WebBuild.Host + "/" + string.Join("/", page.Split('/').Select(Uri.EscapeDataString)));
        }

        /// <summary>Loads the page, presses keys and clicks for a few seconds, and gives back what the browser complained about.</summary>
        public async Task<WebBuild.Report> Test(string folder, string page, CancellationToken token)
        {
            await EnsureReady();
            var core = _web.CoreWebView2;
            _report = new WebBuild.Report();
            core.Settings.AreDefaultScriptDialogsEnabled = false;      // an alert() would stop the test
            var loaded = new TaskCompletionSource<bool>();
            void Done(object s, CoreWebView2NavigationCompletedEventArgs e) => loaded.TrySetResult(e.IsSuccess);
            core.NavigationCompleted += Done;
            try
            {
                await core.CallDevToolsProtocolMethodAsync("Page.setInterceptFileChooserDialog", "{\"enabled\":true}");
                _status.Text = "Testing the page: it presses keys and clicks by itself for a few seconds...";
                Go(folder, page);
                await Task.WhenAny(loaded.Task, Task.Delay(30000, token));
                token.ThrowIfCancellationRequested();
                if (!loaded.Task.IsCompleted) _report.Put(null, 0, "page", page + " didn't finish loading in 30 seconds");
                await Task.Delay(1500, token);
                if (_ready && _report.Errors.Count == 0 && _report.Offline == null)
                    foreach (var step in WebBuild.Play(_web.ClientSize.Width * 96 / DeviceDpi, _web.ClientSize.Height * 96 / DeviceDpi))
                    {
                        var call = core.CallDevToolsProtocolMethodAsync(step.Method, step.Json);
                        if (await Task.WhenAny(call, Task.Delay(5000, token)) != call) break;      // the page doesn't answer any more
                        await Task.Delay(step.WaitMs, token);
                        if (!_ready) break;
                    }
                await Task.Delay(1000, token);
                if (_ready)
                {
                    var see = core.ExecuteScriptAsync(WebBuild.ShowsSomething);
                    if (await Task.WhenAny(see, Task.Delay(5000, token)) != see)
                    {
                        _report.Put(null, 0, "page", "the page hangs: a loop in its script never ends");
                        _ready = false;      // only a new browser gets rid of it
                    }
                    else if (_report.Errors.Count == 0 && JsonSerializer.Deserialize<string>(see.Result) == "no")
                        _report.Put(page, 0, "page", "nothing can be seen on the page: no text, no canvas, no picture");
                }
                _status.Text = _report.Errors.Count == 0 ? "No errors. Reload starts the page fresh." : _report.Errors.Count + " error(s)";
                return _report;
            }
            finally
            {
                if (_ready)
                {
                    core.NavigationCompleted -= Done;
                    core.Settings.AreDefaultScriptDialogsEnabled = true;
                    try { _ = core.CallDevToolsProtocolMethodAsync("Page.setInterceptFileChooserDialog", "{\"enabled\":false}"); } catch { }
                }
            }
        }
    }
}
