# C# project file: class library and a NuGet package
tags: csproj, class library, PackageReference, NuGet, project file, library
about: A library project, and how to add a NuGet package.
status: tested (dotnet build)
---
- A library uses `OutputType` omitted (or `Library`). Other projects reference it.
- Add a package with `PackageReference`. Keep versions that must match on the same number.
- `dotnet add package Name` writes this for you.

```xml
<!-- MyLib.csproj -->
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>disable</Nullable>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Newtonsoft.Json" Version="13.*" />
  </ItemGroup>

</Project>
```
