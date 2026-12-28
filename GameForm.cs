// CinderCode Forge - Copyright (C) 2026 Gform
// SPDX-License-Identifier: GPL-3.0-or-later. Additional terms (keep the credit, mark changes): see NOTICE.md

using System;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace CppSnippetPad
{
    /// <summary>
    /// The window for "Broken Build", the 3D side scroller where you type C++ fixes. The game itself is the Game folder next to the
    /// app (index.html + .js, three.js), shown in WebView2, offline. Progress is kept by WebView2 in AppData\CppSnippetPad\webview2.
    /// </summary>
    internal sealed class GameForm : Form
    {
        private readonly WebView2 _web = new() { Dock = DockStyle.Fill, DefaultBackgroundColor = Color.FromArgb(12, 14, 18) };
        private bool _started;
        private bool _full;
        private FormWindowState _before;

        public GameForm()
        {
            Text = "Broken Build";
            BackColor = Color.FromArgb(12, 14, 18);
            ClientSize = new Size(1440, 810);
            MinimumSize = new Size(960, 600);
            StartPosition = FormStartPosition.CenterScreen;
            Controls.Add(_web);
        }

        public async Task Start()
        {
            if (_started) { _web.Focus(); return; }
            string folder = Path.Combine(AppContext.BaseDirectory, "Game");
            if (!File.Exists(Path.Combine(folder, "index.html"))) throw new FileNotFoundException("index.html isn't there (" + folder + ")");
            _started = true;
            var env = await CoreWebView2Environment.CreateAsync(null,
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "CppSnippetPad", "webview2"));
            await _web.EnsureCoreWebView2Async(env);
            var core = _web.CoreWebView2;
            core.SetVirtualHostNameToFolderMapping("cindercode.game", folder, CoreWebView2HostResourceAccessKind.Deny);
            core.Settings.AreDevToolsEnabled = false;
            core.Settings.AreDefaultContextMenusEnabled = false;       // right mouse button = hammer
            core.Settings.AreBrowserAcceleratorKeysEnabled = false;    // F5 / Ctrl+P etc. are not for a game
            core.Settings.IsZoomControlEnabled = false;
            core.Settings.IsStatusBarEnabled = false;
            core.Settings.IsWebMessageEnabled = true;
            core.WebMessageReceived += (s, e) => { if (e.TryGetWebMessageAsString() == "fullscreen") ToggleFullScreen(); };   // F11
            core.NavigationCompleted += (s, e) => _web.Focus();
            core.Navigate("https://cindercode.game/index.html");
        }

        private void ToggleFullScreen()
        {
            _full = !_full;
            if (_full)
            {
                _before = WindowState;
                WindowState = FormWindowState.Normal;       // a maximized window has to be restored first, or the taskbar stays in front
                FormBorderStyle = FormBorderStyle.None;
                WindowState = FormWindowState.Maximized;
            }
            else
            {
                FormBorderStyle = FormBorderStyle.Sizable;
                WindowState = _before;
            }
        }
    }
}
