# Minimal C# app (.cs + .csproj)
tags: csharp, csproj, winforms, console, minimal app, program.cs, sdk-style
about: The smallest correct C# WinForms or console app the AI should emit.
status: reference
---
**Required files**
1. `Program.cs` (or `MainForm.cs` etc.)
2. A `.csproj` in its own block.

**Minimal WinForms csproj**
```xml
<!-- // HiApp.csproj -->
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>WinExe</OutputType>
    <TargetFramework>net10.0-windows</TargetFramework>
    <Nullable>enable</Nullable>
    <UseWindowsForms>true</UseWindowsForms>
    <ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>
</Project>
```

**Minimal Program.cs (WinForms, complete: the window class is in it)**
```csharp
// Program.cs
using System.Drawing;

namespace HiApp;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}

public class MainForm : Form
{
    public MainForm()
    {
        Text = "HiApp";
        ClientSize = new Size(360, 180);
        var hi = new Button { Text = "Hi", Location = new Point(20, 20), Size = new Size(120, 36) };
        hi.Click += (s, e) => MessageBox.Show(this, "hi");
        Controls.Add(hi);
    }
}
```

**Rules**
- Every class you use is in the files you give: never `new Form1()` or `InitializeComponent()` without their code.
- Do not skip the csproj.
- Do not name it `unnamed`.
- Do not put the csproj content inside a `.cs` file.
- After the blocks write:
  ```
  FOLDER: HiApp
  OPEN FILE: Program.cs
  OPEN FILE: HiApp.csproj
  ```
- For a console app use `<OutputType>Exe</OutputType>` and omit `UseWindowsForms`.
