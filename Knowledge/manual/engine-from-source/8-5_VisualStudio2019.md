# 8.5 Visual Studio 2019
tags: visual, studio, engine-from-source, svfire, manual, cryengine
about: The 5.7.1 engine is built with Visual Studio 2019 and toolset v142.
status: reference (svfire manual v48)
---

# 8.5 Visual Studio 2019
The 5.7.1 engine is built with Visual Studio 2019 and toolset v142.

> **Quick start**
> 1. Install **Visual Studio 2019** (Community is fine).
> 2. Workload: **Desktop development with C++**.
> 3. Individual components: **C++ MFC** and **C++ ATL for latest v142 build tools (x86 & x64)**.
> 4. Open the engine .sln with **2019**, never 2022.


> **Tip**
> 2019 and 2022 can be installed side by side. Use 2022 for other work if you like.


> **Common Mistake**
> Missing MFC and ATL: the build fails with missing afx and atl headers.


### It works if…
The Visual Studio Installer shows 2019 with the C++ workload, MFC and ATL ticked.
*Every setting and step is on the next pages: "8.5 Visual Studio 2019: in detail".*

## 8.5 Visual Studio 2019: in detail
5.7.1 was made for toolset v142. In this setup the engine does not build in 2022, so both the engine and svfire use 2019: Game.dll and the engine must come from the same compiler, or plugins can crash on load (see the C# chapter 7.11 table).

### Installer settings

| Where | Tick |
| --- | --- |
| Workloads | Desktop development with C++ (brings MSVC v142 and a Windows 10 SDK) |
| Individual components | C++ MFC for latest v142 build tools (x86 & x64) |
| Individual components | C++ ATL for latest v142 build tools (x86 & x64) |


### Opening the right version
- Double-clicking a .sln may open 2022. Right-click it, **Open with**, **Visual Studio 2019**.
- Inside Visual Studio, Help, About shows the version: it must say 2019.


