# 8.8 Pointing svfire at the source engine
tags: pointing, svfire, the, source, engine, engine-from-source, manual, cryengine
about: Register the built engine, switch svfire to it, rebuild Game.dll.
status: reference (svfire manual v48)
---

# 8.8 Pointing svfire at the source engine
Register the built engine, switch svfire to it, rebuild Game.dll.

> **Quick start**
> 1. Engine root: right-click **cryengine.cryengine**, **Register engine**.
> 2. svfire folder: right-click **Game.cryproject**, **Switch engine version**, pick the source engine.
> 3. Right-click Game.cryproject, **Open CMake GUI**. Configure, Generate.
> 4. Open the svfire solution in 2019 and build **Game**.


> **Tip**
> Switch engine version works both ways. svfire can go back to the launcher engine the same way.


> **Common Mistake**
> **Generate Solution** on svfire. It rewrites Code\CMakeLists.txt from a folder scan and drops .c files.


### It works if…
Sandbox opens svfire and Help, About (or the log) shows the source engine path.
*Every setting and step is on the next pages: "8.8 Pointing svfire at the source engine: in detail".*

## 8.8 Pointing svfire at the source engine: in detail
A project does not contain the engine; its .cryproject says which registered engine to use. Registering tells Windows where the source engine is, switching tells svfire to use it.

### Why not Generate Solution
Generate Solution (right-click .cryproject) does three things at once: it rewrites Code\CMakeLists.txt from a scan of the Code folder (only the #BEGIN-CUSTOM part survives, and .c files are never listed), it deletes solutions\win64 if the Visual Studio version differs from last time, then runs CMake. svfire has hand-made lines in its CMakeLists, so use **Open CMake GUI** instead: it only re-runs CMake.

> **Note**
> Open CMake GUI needs svfire\solutions\win64 to exist. If that folder is missing it falls back to the same rewrite as Generate Solution. Keep the folder.


### Pointing the project solution at the new engine

| Step | Do this |
| --- | --- |
| 1 | Right-click Game.cryproject, **Open CMake GUI**. Source = svfire\Code, build = svfire\solutions\win64. |
| 2 | Find the **CRYENGINE_DIR** row. It must be the source engine folder, for example D:/CRYENGINE_Source-5.7.1. |
| 3 | If it still points at the launcher engine: **File**, **Delete Cache**, Configure, pick Visual Studio 16 2019, x64, and the toolchain file from the **source** engine's Tools\CMake\toolchain\windows. |
| 4 | Configure until no row is red, Generate, Reload All in Visual Studio. |
| 5 | Build **Game**, then start Sandbox. |


