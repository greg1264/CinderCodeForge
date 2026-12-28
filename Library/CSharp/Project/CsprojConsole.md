# C# project file: console app
tags: csproj, project file, SDK, console, OutputType, TargetFramework, dotnet new
about: The smallest .csproj that builds a console program.
status: tested (dotnet build)
---
- SDK-style projects are short. The SDK fills in the rest.
- `OutputType` is `Exe` for a console app, `WinExe` for a window with no console.
- `TargetFramework` is `net10.0` (or `net10.0-windows` if you use WinForms/WPF).
- Source files in the folder are included automatically. Do not list them.

```xml
<!-- HiApp.csproj -->
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net10.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>disable</Nullable>
  </PropertyGroup>

</Project>
```
