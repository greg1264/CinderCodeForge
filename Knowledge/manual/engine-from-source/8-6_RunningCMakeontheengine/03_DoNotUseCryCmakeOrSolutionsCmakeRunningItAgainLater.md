# 8.6 Running CMake on the engine: Do not use cry_cmake or solutions_cmake, Running it again later
tags: running, cmake, the, engine, engine-from-source, svfire, manual, cryengine
about: - cry_cmake.exe in the engine root is Crytek's one-click tool.
status: reference (svfire manual v48)
---
### Do not use cry_cmake or solutions_cmake
- cry_cmake.exe in the engine root is Crytek's one-click tool. It writes its own folder, **solutions_cmake**, with its own settings.
- In this setup the first build was made that way and failed (figure 8.6: afx.h, FBX and RC errors from solutions_cmake). The working engine is the CMake GUI build in solutions\win64.
- Two build folders means two caches and two solutions: an edit made in one is not in the other. Keep **one**: solutions\win64.

- Leave solutions_cmake alone or delete it. Never open its .sln.


### Running it again later
- Open the CMake GUI, Where to build = the same <engine>\solutions\win64. The cached settings load.
- Configure, Generate. Visual Studio asks to reload: **Reload All**.
- If CMake asks for a generator, the build folder is wrong: Cancel and check the path.
