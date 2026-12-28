# make a winsform app that a hi button that echos hi and a close button...
tags: winsform, app, button, echos, close, exit, backroind, dark, blue, text, white, buttons, orange, stathread
about: make a winsform app that a hi button that echos hi and a close button to exit, make the backroind dark blue, the text white and buttons orange
status: built and working
---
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
        private Label echoLabel;

        public MainForm()
        {
            Text = "Hi App";
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            ClientSize = new Size(420, 220);
            BackColor = Color.DarkBlue;

            echoLabel = new Label
            {
                AutoSize = false,
                Bounds = new Rectangle(30, 20, 360, 50),
                Text = "",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };
            Controls.Add(echoLabel);

            Panel mainPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.DarkBlue
            };

            Button hiButton = MakeOrangeButton("Hi");
            hiButton.Location = new Point(50, 110);
            hiButton.Click += (s, e) => echoLabel.Text = "hi";

            Button closeButton = MakeOrangeButton("Close");
            closeButton.Location = new Point(220, 110);
            closeButton.Click += (s, e) => Close();

            mainPanel.Controls.Add(hiButton);
            mainPanel.Controls.Add(closeButton);
            Controls.Add(mainPanel);
        }

        private static Button MakeOrangeButton(string caption)
        {
            return new Button
            {
                Text = caption,
                Size = new Size(140, 60),
                BackColor = Color.Orange,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 }
            };
        }
    }
}
```

```cpp
// HiApp.csproj
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <OutputType>WinExe</OutputType>
    <TargetFramework>net8.0-windows</TargetFramework>
    <UseWindowsForms>true</UseWindowsForms>
    <Nullable>disable</Nullable>
    <ImplicitUsings>disable</ImplicitUsings>
    <RootNamespace>HiApp</RootNamespace>
    <AssemblyName>HiApp</AssemblyName>
  </PropertyGroup>

</Project>
```

## History
- 2026-12-23 built and working: make a winsform app that a hi button that echos hi and a close button...
