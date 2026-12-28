# A tiny WinForms app: two buttons
tags: WinForms, Form, Button, Panel, MessageBox, Application.Run, STAThread, green button
about: A complete small Windows Forms app with a Close button and a Say HI button.
status: tested (the Hi App the AI wrote)
---
- `Application.Run(new MainForm())` starts the message loop.
- `[STAThread]` is required on `Main` for WinForms.
- Build buttons in one helper so they share a look.
- `Close()` ends the form (and the app, if it is the main form).

```csharp
// Program.cs
using System;
using System.Drawing;
using System.Windows.Forms;

namespace HiApp
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }

    public class MainForm : Form
    {
        public MainForm()
        {
            Text = "Hi App";
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            ClientSize = new Size(420, 220);
            BackColor = Color.White;

            Panel mainPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };

            Button closeButton = MakeGreenButton("Close");
            closeButton.Location = new Point(50, 70);
            closeButton.Click += (s, e) => Close();

            Button hiButton = MakeGreenButton("Say HI!");
            hiButton.Location = new Point(220, 70);
            hiButton.Click += (s, e) => MessageBox.Show("HI!", "Echo",
                                                        MessageBoxButtons.OK,
                                                        MessageBoxIcon.Information);

            mainPanel.Controls.Add(closeButton);
            mainPanel.Controls.Add(hiButton);
            Controls.Add(mainPanel);
        }

        private static Button MakeGreenButton(string caption)
        {
            return new Button
            {
                Text = caption,
                Size = new Size(140, 60),
                BackColor = Color.ForestGreen,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 }
            };
        }
    }
}
```
