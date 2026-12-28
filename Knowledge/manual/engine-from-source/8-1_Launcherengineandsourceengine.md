# 8.1 Launcher engine and source engine
tags: launcher, engine, and, source, engine-from-source, svfire, manual, cryengine
about: What the source engine is, and when svfire needs it.
status: reference (svfire manual v48)
---

# 8.1 Launcher engine and source engine
What the source engine is, and when svfire needs it.

> **Quick start**
> 1. The launcher engine runs everything that lives in **Game.dll**.
> 2. Changing Sandbox, the renderer or another engine DLL needs the **source engine**.
> 3. Get access (8.2), clone (8.3), SDKs (8.4), Visual Studio 2019 (8.5).
> 4. CMake (8.6), build (8.7), then point svfire at it (8.8).


> **Tip**
> Keep the launcher engine installed. A project can switch back to it at any time.


> **Common Mistake**
> Thinking a Game.dll change needs the source engine. Only engine and Sandbox files do.


### It works if…
You can say which solution a file belongs to: the project one or the engine one.
*Every setting and step is on the next pages: "8.1 Launcher engine and source engine: in detail".*

## 8.1 Launcher engine and source engine: in detail
CRYENGINE comes two ways. The **launcher engine** is the ready-built one from the CRYENGINE Launcher: you write Game.dll, the engine itself stays as Crytek built it. The **source engine** is the same 5.7.1 engine as C++ code that you build yourself, so you can change any part of it.

### Two solutions, two folders

| Project solution | Engine solution |
| --- | --- |

**What it builds** Game.dll (all svfire components) The engine DLLs, Sandbox and its editor plugins
**Code lives in** svfire\Code <engine>\Code (for example
Code\Sandbox\Plugins\EditorSchematyc)
**Solution folder** svfire\solutions\win64 <engine>\solutions\win64 (holds
CMakeCache.txt)
**Visual Studio** 2019, same as the engine 2019 only (5.7.1 does not build on 2022)
**Built files go to** svfire\bin <engine>\bin\win_x64
In this setup the engine folder is D:\CRYENGINE_Source-5.7.1broken. The name is old: it is the working engine, not a broken copy.

### Chapters that need the source engine

| Chapter | What it changes in the engine |
| --- | --- |
| 1.27 Screen Kiosk | Menu text on the screen (renderer file) |
| 3.17, 3.19, 3.23 | Set on component properties, @player lookups, pickable plant ray boxes |
| 4.11 Comment boxes | Fixes in the Schematyc editor code |
| 5.11, 5.14, 5.15 | Batch animation import, batch mesh import, glTF and GLB import |
| 5.17, 5.20, 5.21 | Game flow nodes, auto physics proxies, GPU grass |
| 9.2-9.4, 10.2 | Planet Mode, split screen, 16384 m terrain, layer vegetation switches |


