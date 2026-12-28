# 3.13 Building the engine from source
tags: building, the, engine, from, source, logic-in-code, svfire, manual, cryengine
about: Build CRYENGINE 5.7.1 yourself, to change Sandbox.
status: reference (svfire manual v48)
---

# 3.13 Building the engine from source
Build CRYENGINE 5.7.1 yourself, to change Sandbox.

> **Quick start**
> 1. Install Visual Studio **2019** with C++, plus **MFC** and **ATL** for v142.
> 2. Run **cry_cmake**: Visual Studio 16 2019, x64.
> 3. Run the **CMake GUI**: **Configure** (Visual Studio 16 2019, x64), then **Generate**.
> 4. Open **CryEngine.sln** in 2019. Build **Profile, x64**.
> 5. Open **CRYENGINE_Win64.sln** in 2019. Build **Profile, x64**.
> 6. Register the engine from its **cryengine.cryengine** file.
> 7. Your .cryproject: **Switch engine version**, then rebuild Game.dll.


> **Tip**
> Keep the launcher engine installed. Switch engine version works both ways.


> **Common Mistake**
> Hundreds of errors on the first build: opened in 2022, or MFC and ATL are missing.


### It works if…

**It works if…**
- Sandbox opens your project on the source engine.

*Every setting and node is on the next pages: "3.13 Building the engine from source: in detail".* *In depth, step by step: Section 8 "Engine from source", page 614.*

## 3.13 Building the engine from source: in detail
The launcher engine covers everything in Sections 1 to 3. Changing Sandbox itself, such as the Schematyc comment boxes in chapter 4.11, means building CRYENGINE 5.7.1 from source. The game project stays where it is; only the engine it points at changes.

### What you need

| Item | Why |
| --- | --- |
| Visual Studio 2019 | With Desktop development with C++. The 5.7.1 solution expects toolset v142; 2022 is not what it was made for. |
| MFC and ATL for v142 | Individual components in the Visual Studio Installer. Sandbox is built on them, and without them the build fails with missing afx and atl headers. |
| The 5.7.1 source | The engine source folder, with its SDKs in place. |


### Steps

| Step | Do this |
| --- | --- |
| 1 | Run the **CMake GUI** (engine Tools\CMake\Win32\bin): Configure with Visual Studio 16 2019, x64, then solutions\win64\CryEngine.sln. **Generate** into solutions\win64 (chapter 8.6). Do not use cry_cmake or solutions_cmake. |
| 2 | Open that .sln in Visual Studio 2019, not 2022. Windows may pick another version, so use right-click, Open with, Visual Studio 2019. |
| 3 | Set the configuration to **Profile**, x64, and Build Solution. Not Debug: a Debug Sandbox stops on Qt asserts in the Project Browser. |
| 4 | Register the engine from its cryengine.cryengine file in the source folder. |
| 5 | with **Open CMake GUI** (chapter 8.8; not Generate Solution) and rebuild Game.dll. |
| 6 | Open the project in Sandbox as usual. |


### Where things go

| What | Where |
| --- | --- |
| Your assets | The project's Assets folder, same as with the launcher engine. |
| Game.dll code | The project's Code folder. Rebuild it after switching engines. |
| Engine and Sandbox changes | The engine source's Code folder, for example Sandbox\Plugins\EditorSchematyc. Rebuild the engine solution. |


### When it goes wrong

| Symptom | Cause and fix |
| --- | --- |
| Hundreds of errors on the first build | Opened in 2022, or MFC and ATL are missing. Open in 2019 and install them. |
| An assert box in the Project Browser | A Debug build. Build Profile. |
| The project still opens the old engine | Switch engine version was not done, or the engine is not registered. |

Keep the launcher engine installed. Switch engine version works both ways, so a project can go back.

