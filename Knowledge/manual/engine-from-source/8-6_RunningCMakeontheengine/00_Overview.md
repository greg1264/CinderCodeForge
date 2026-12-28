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
