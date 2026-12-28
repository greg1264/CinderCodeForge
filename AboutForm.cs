// CinderCode Forge - Copyright (C) 2026 Gform
// SPDX-License-Identifier: GPL-3.0-or-later. Additional terms (keep the credit, mark changes): see NOTICE.md

using System.Drawing;

namespace CppSnippetPad
{
    /// <summary>
    /// Help > About: name, version, copyright, no-warranty line and the license files. The GPL calls this "Appropriate Legal
    /// Notices"; NOTICE.md says a modified version keeps the credit line here.
    /// </summary>
    internal sealed class AboutForm : Form
    {
        public const string Credit = "Based on CinderCode Forge";

        public AboutForm()
        {
            Text = "About CinderCode Forge";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = MinimizeBox = ShowInTaskbar = false;
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(520, 270);

            var title = new Label { Text = "CinderCode Forge  v" + MainForm.AppVersion, Font = new Font("Segoe UI", 15f, FontStyle.Bold), AutoSize = true, Location = new Point(18, 16) };
            var body = new Label
            {
                Location = new Point(20, 56),
                Size = new Size(480, 150),
                Font = new Font("Segoe UI", 9.5f),
                Text = "Copyright (C) 2026 Gform\n\n" +
                       "Free software under the GNU General Public License, version 3 or later. You may share and change it under those terms. " +
                       "It comes with ABSOLUTELY NO WARRANTY.\n\n" +
                       "Changed versions must keep the credit \"" + Credit + "\" and say that they were changed (see Credit terms).",
            };
            Controls.Add(title);
            Controls.Add(body);

            int x = 20;
            void Add(string text, int width, Action click)
            {
                var b = new Button { Text = text, Size = new Size(width, 30), Location = new Point(x, 222) };
                b.Click += (s, e) => click();
                Controls.Add(b);
                x += width + 8;
            }
            Add("License", 90, () => ShowFile("LICENSE"));
            Add("Credit terms", 110, () => ShowFile("NOTICE.md"));
            Add("Other people's work", 150, () => ShowFile("THIRD-PARTY-NOTICES.md"));

            var close = new Button { Text = "Close", Size = new Size(80, 30), Location = new Point(420, 222), DialogResult = DialogResult.OK };
            Controls.Add(close);
            AcceptButton = CancelButton = close;
        }

        private void ShowFile(string name)
        {
            string path = Path.Combine(AppContext.BaseDirectory, name);
            if (!File.Exists(path))
            {
                MessageBox.Show(this, name + " is missing next to the program:\n" + path, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using var f = new Form { Text = name, StartPosition = FormStartPosition.CenterParent, ClientSize = new Size(820, 620), ShowInTaskbar = false, MinimizeBox = false };
            var box = new TextBox
            {
                Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical, Dock = DockStyle.Fill, Font = new Font("Consolas", 9.5f),
                Text = File.ReadAllText(path).Replace("\r\n", "\n").Replace("\n", "\r\n"),
            };
            box.Select(0, 0);
            f.Controls.Add(box);
            f.ShowDialog(this);
        }
    }
}
