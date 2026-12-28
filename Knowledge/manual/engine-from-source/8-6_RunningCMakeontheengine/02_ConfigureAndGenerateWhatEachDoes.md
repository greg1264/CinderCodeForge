# 8.6 Running CMake on the engine: Configure and Generate: what each does
tags: running, cmake, the, engine, engine-from-source, svfire, manual, cryengine
about: Configure alone changes nothing in Visual Studio: always finish with Generate.
status: reference (svfire manual v48)
---
### Configure and Generate: what each does

| Button | What it does |
| --- | --- |
| **Configure** | Reads every CMakeLists.txt, checks the SDKs and the compiler, and fills the list of settings. New or changed rows turn red. Nothing is written for Visual Studio yet. |
| **Configure again** | Takes the red rows as accepted. Repeat until no row is red and the log ends with "Configuring done". |
| **Generate** | Writes the Visual Studio files (CRYENGINE_Win64.sln and every .vcxproj) into the build folder. The log ends with "Generating done". |
| **Open Project** | Opens the generated .sln in the Visual Studio that was picked (2019). |

Configure alone changes nothing in Visual Studio: always finish with Generate. If Visual Studio is open, it then asks to reload: Reload All.
