# C# project file: WinForms app
tags: csproj, WinForms, UseWindowsForms, WinExe, net10.0-windows, project file
about: A .csproj that builds a Windows Forms app.
status: tested (dotnet build)
---
- `UseWindowsForms` turns on System.Windows.Forms and System.Drawing.
- `TargetFramework` must be `net10.0-windows` (the `-windows` part is required).
- `OutputType` is `WinExe` so no console window appears.
- `ApplicationIcon` is optional.

```xml
<!-- HiApp.csproj -->
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <OutputType>WinExe</OutputType>
    <TargetFramework>net10.0-windows</TargetFramework>
    <UseWindowsForms>true</UseWindowsForms>
    <Nullable>disable</Nullable>
    <ImplicitUsings>disable</ImplicitUsings>
    <RootNamespace>HiApp</RootNamespace>
    <AssemblyName>HiApp</AssemblyName>
  </PropertyGroup>

</Project>
```
