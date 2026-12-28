# 8.6 Running CMake on the engine: Running CMake on the engine: in detail, The CMake GUI, first time
tags: running, cmake, the, engine, engine-from-source, svfire, manual, cryengine
about: Run CMake the first time, and again whenever files are added, removed or renamed in the engine, or a CMakeLists.txt changes.
status: reference (svfire manual v48)
---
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
