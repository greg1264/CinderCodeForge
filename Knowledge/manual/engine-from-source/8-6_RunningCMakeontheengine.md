# 8.6 Running CMake on the engine
tags: running, cmake, the, engine, engine-from-source, svfire, manual, cryengine
about: CMake turns the engine source into a Visual Studio solution.
status: reference (svfire manual v48)
---

# 8.6 Running CMake on the engine
CMake turns the engine source into a Visual Studio solution.

> **Quick start**
> 1. Start **<engine>\Tools\CMake\Win32\bin\cmake-gui.exe**.
> 2. Source: the **engine root**. Build: **<engine>\solutions\win64**.
> 3. **Configure**: Visual Studio 16 2019, x64, toolchain file **WindowsPC-MSVC.cmake**.
> 4. **Configure** again until no row is red. Then **Generate** and **Open Project**.
> 5. Do **not** use cry_cmake.exe or the solutions_cmake folder it makes.


> **Tip**
> Red rows are new or changed settings, not errors. Errors are in the log box at the bottom.


> **Common Mistake**
> Building from solutions_cmake (made by cry_cmake.exe). Only use solutions\win64 made by the CMake GUI.


### It works if…
The log ends with "Generating done" and the solution opens in Visual Studio 2019.
*Every setting and step is on the next pages: "8.6 Running CMake on the engine: in detail".*

## 8.6 Running CMake on the engine: in detail
Run CMake the first time, and again whenever files are added, removed or renamed in the engine, or a CMakeLists.txt changes. Use the CMake that comes with the engine (3.22) so the version always matches.

### The CMake GUI, first time

| Step | Do this |
| --- | --- |
| 1 | Start <engine>\Tools\CMake\Win32\bin\cmake-gui.exe. |
| 2 | **Where is the source code**: the engine root, the folder with the top CMakeLists.txt. |
| 3 | **Where to build the binaries**: <engine>\solutions\win64. |
| 4 | Click **Configure**. Generator **Visual Studio 16 2019**, platform **x64**. |
| 5 | Pick **Specify toolchain file for cross-compiling**, Next, and choose <engine>\Tools\CMake\toolchain\windows\WindowsPC-MSVC.cmake. Finish. |
| 6 | Wait. Red rows appear. Leave the options as they are and click **Configure** again until none are red. |
| 7 | Click **Generate**, then **Open Project**. |


### Configure and Generate: what each does

| Button | What it does |
| --- | --- |
| **Configure** | Reads every CMakeLists.txt, checks the SDKs and the compiler, and fills the list of settings. New or changed rows turn red. Nothing is written for Visual Studio yet. |
| **Configure again** | Takes the red rows as accepted. Repeat until no row is red and the log ends with "Configuring done". |
| **Generate** | Writes the Visual Studio files (CRYENGINE_Win64.sln and every .vcxproj) into the build folder. The log ends with "Generating done". |
| **Open Project** | Opens the generated .sln in the Visual Studio that was picked (2019). |

Configure alone changes nothing in Visual Studio: always finish with Generate. If Visual Studio is open, it then asks to reload: Reload All.

### Do not use cry_cmake or solutions_cmake
- cry_cmake.exe in the engine root is Crytek's one-click tool. It writes its own folder, **solutions_cmake**, with its own settings.
- In this setup the first build was made that way and failed (figure 8.6: afx.h, FBX and RC errors from solutions_cmake). The working engine is the CMake GUI build in solutions\win64.
- Two build folders means two caches and two solutions: an edit made in one is not in the other. Keep **one**: solutions\win64.

- Leave solutions_cmake alone or delete it. Never open its .sln.


### Running it again later
- Open the CMake GUI, Where to build = the same <engine>\solutions\win64. The cached settings load.
- Configure, Generate. Visual Studio asks to reload: **Reload All**.
- If CMake asks for a generator, the build folder is wrong: Cancel and check the path.


### What the first Configure shows
After the first Configure every row is red (figure 8.3). That is normal: red only means new. The bottom line must say Current Generator: Visual Studio 16 2019. Click Configure again and the red goes away.

### Settings worth knowing

| Row | Meaning |
| --- | --- |
| **CMAKE_TOOLCHAIN_FILE** | The WindowsPC-MSVC.cmake chosen in step 5. Set once; it is kept in the cache. |
| **CMAKE_CONFIGURATION_TYPES** | Debug;Profile;Release. The configurations you can pick in Visual Studio. |
| **OPTION_ENGINE** | On. Builds the engine. (The svfire solution has it off.) |


| Row | Meaning |
| --- | --- |
| **OPTION_SANDBOX** | On. Builds Sandbox and its editor plugins. Needed to change the editor. |
| **OPTION_PCH,** **OPTION_UNITY_BUILD** | On. Faster builds. Leave them on. |
| **OPTION_RC** | On. Builds the Resource Compiler. Needs the FBX SDK in Code\SDKs. |
| **RENDERER_DX11, _DX12,** **_VULKAN** | Which renderers get built. All on by default. |
| **PLUGIN_... rows** | Engine plugins. PLUGIN_SCHEMATYC_EXPERIMENTAL is the Schematyc svfire uses; PLUGIN_SCHEMATYC (the old one) is off. |
| **UNITY_... rows** | Unity build per project. Leave on. |
| **Qt5Core_DIR and other Qt5 rows** | Must point into <engine>/Code/SDKs/Qt. If empty, the SDKs are missing (chapter 8.4). |
| **WINDOWS_SDK** | The Windows 10 SDK, C:/Program Files (x86)/Windows Kits/10. |
| **Other rows** | Leave as Crytek set them unless a chapter says otherwise. |


## 8.6 Running CMake: files and options

