# 5.14 Engine change: Batch mesh import: Where the zip goes
tags: engine, change, batch, mesh, import, tools, svfire, manual, cryengine
about: The zip also holds engine code install.txt: the same steps for any later change to engine code.
status: reference (svfire manual v48)
---
### Where the zip goes

| Step | Do this |
| --- | --- |
| 1 | Close Sandbox and the GameLauncher: running copies lock the DLLs. |
| 2 | Back up Code\Sandbox\Plugins\MeshImporter in the engine source, e.g. D:\CRYENGINE_Source-5.7.1broken. |
| 3 | Unzip MeshImporter_BatchMesh.zip into Code\Sandbox\Plugins and say yes to replacing files. Check: MeshImporter\BatchMeshImport.cpp exists. |
| 4 | Open the CMake GUI with Where to build set to <engine>\solutions_cmake\win64. Configure, then Generate. |
| 5 | Open the engine solution in solutions_cmake\win64 (not the game's), Profile x64. Right-click MeshImporter, Build. |
| 6 | Start Sandbox from the engine build. |

The zip also holds engine code install.txt: the same steps for any later change to engine code. Only edited files, nothing added or removed: skip step 4.
