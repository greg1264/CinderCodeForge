# 8.11 When the source build goes wrong
tags: when, the, source, build, goes, wrong, engine-from-source, svfire, manual, cryengine
about: Symptoms, causes and fixes for every step in this section.
status: reference (svfire manual v48)
---

# 8.11 When the source build goes wrong
Symptoms, causes and fixes for every step in this section.

| Symptom | Cause and fix |
| --- | --- |
| **GitHub 404 on CRYENGINE_Source** | Invite not accepted, or a different GitHub account. Chapter 8.2. |
| **CMake: "BUILD_PLATFORM not defined"** | No toolchain file. Delete Cache, Configure, specify WindowsPC-MSVC.cmake. |
| **CMake errors that name Code/SDKs** | SDKs missing or one folder too deep. Chapter 8.4. |
| **Errors in a build under solutions_cmake** | That solution came from cry_cmake.exe. Do not use it: CMake GUI, build folder solutions\win64, Configure, Generate (chapter 8.6). |
| **Built, but Visual Studio still shows old files** **or projects** | Configure was run but not Generate. Click Generate, then Reload All. |
| **CMake asks for a generator when re-run** | Wrong build folder. Cancel; use the folder with CMakeCache.txt. |
| **MSB8020: build tools for v143 cannot be** **found** | Solution was generated for Visual Studio 2022 (v143) and opened in 2019. Delete Cache, Configure with Visual Studio 16 2019, Generate. Do not Retarget. Figure 8.5. |
| **Hundreds of errors on the first build** | Opened in 2022, or MFC and ATL missing. Chapter 8.5. |
| **C1083: Cannot open include file 'afx.h' (in** **CryAtlMfc.h, every Editor project)** | MFC for v142 not installed. Visual Studio Installer, Modify, tick C++ MFC (and ATL) for latest v142, then rebuild. Figure 8.6. |
| **LNK1104: cannot open** **..\EditorCommon\Debug\EditorCommon.lib** | Follows from the afx.h error: EditorCommon did not build, so nothing can link to it. Fix afx.h first. "Debug" in the path also means the wrong configuration: use Profile. |
| **LNK1104: cannot open libfbxsdk-mt.lib** **(ResourceCompilerPC)** | The FBX SDK is missing from Code\SDKs. Check the SDKs package (chapter 8.4); if it is not in there, the Autodesk FBX SDK has to be added by hand. |
| **MSB8066: Custom build for ... RC-build.rule** **exited with code 1** | Follows from the RC (Resource Compiler) failing, usually the FBX SDK row above. Fix that one, build again. |
| **Cannot open afxwin.h or atlbase.h** | MFC or ATL for v142 not installed. |
| **Cannot open file ... .dll for writing** | Sandbox is still running. Close it and build again. |
| **Disk full during the build** | The build needs much more room than the source. Free 50 GB or more. |
| **Assert boxes in the Project Browser** | A Debug build. Build Profile. |
| **svfire still opens the old engine** | Engine not registered, or Switch engine version not done. Chapter 8.8. |
| **Game.dll fails to load or a plugin crashes on** **start** | Game and engine built with different Visual Studio versions. Both 2019; rebuild Game. |
| **Code\CMakeLists.txt lost lines, .c files gone** | Generate Solution was used. Restore CMakeLists from a backup; use Open CMake GUI. |


| Symptom | Cause and fix |
| --- | --- |
| **Open CMake GUI ran a full Generate** **Solution** | svfire\solutions\win64 was missing. Restore CMakeLists, keep the folder. |
| **Engine change does nothing in Sandbox** | Built the wrong solution or config, or Sandbox not restarted. Chapter 8.9. |


> **Tip**
> Fix the first error in the Error List, then build again. Many later errors are the same problem repeated.


## 8.11 When it goes wrong: what the boxes look like

| You see | Do this |
| --- | --- |
| Assertion Failed | Copy Condition, File and Line. Continue / Ignore to go on; Stop ends the program. |
| FATAL ERROR | The program ends. Check the log next to the exe for the last lines. |
| CMake cycle Game <-> SimpleUILoader | Old vanilla CMakeLists.txt: install the current vanilla game patch, then Configure again. |


