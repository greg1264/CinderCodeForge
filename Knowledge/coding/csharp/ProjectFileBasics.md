# The .csproj settings that matter
tags: csproj, targetframework, winexe, usewindowsforms, publish, single file, copy to output, content, icon, version, reference
about: A small project file for a desktop app, with files copied along and one .exe out.
status: after the user's own working desktop and server projects
---
```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>WinExe</OutputType>                          <!-- Exe = with a console window -->
    <TargetFramework>net10.0-windows</TargetFramework>       <!-- -windows is needed for WinForms -->
    <UseWindowsForms>true</UseWindowsForms>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <ApplicationIcon>Assets\app.ico</ApplicationIcon>
    <Version>1.2.0</Version>
  </PropertyGroup>
  <ItemGroup>
    <Content Include="Assets\**\*" CopyToOutputDirectory="PreserveNewest" />
    <ProjectReference Include="..\Shared\Shared.csproj" />
  </ItemGroup>
</Project>
```

`dotnet publish -c Release -r win-x64 --self-contained -p:PublishSingleFile=true` makes one .exe that needs no installed .NET.

- .cs files are found by themselves. Listing them gives "duplicate Compile items". A forgotten copy of a file in a sub folder is compiled too.
- A web server is Sdk="Microsoft.NET.Sdk.Web".
- In a single-file .exe use AppContext.BaseDirectory for the program's folder. Assembly.Location is empty.
- Strange errors after changing the framework or moving files: delete bin and obj.
