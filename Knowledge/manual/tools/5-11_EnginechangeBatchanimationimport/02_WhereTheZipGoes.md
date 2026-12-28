# 5.11 Engine change: Batch animation import: Where the zip goes
tags: engine, change, batch, animation, import, tools, svfire, manual, cryengine
about: MeshImporter_BatchImport.zip holds one folder, MeshImporter: the whole Sandbox plugin with the change in it.
status: reference (svfire manual v48)
---
### Where the zip goes
MeshImporter_BatchImport.zip holds one folder, MeshImporter: the whole Sandbox plugin with the change in it. It replaces that plugin in the engine source. Nothing in svfire changes, and Game.dll does not need building for it.

| Step | Do this |
| --- | --- |
| 1 | Close Sandbox. |
| 2 | Open the engine source folder, the one built in Visual Studio, for example D:\CRYENGINE_Source-5.7.1broken. Go into **Code\Sandbox\Plugins**. It already has a MeshImporter folder. |
| 3 | Unzip MeshImporter_BatchImport.zip right there and say yes to replacing files. Check: Code\Sandbox\Plugins\MeshImporter\BatchAnimationImport.cpp exists, and there is no MeshImporter folder inside MeshImporter. |
| 4 | Open the engine's solution in Visual Studio. Type MeshImporter in Solution Explorer's search box, right-click the MeshImporter project and pick Build. |
| 5 | Start Sandbox from the engine build, as before. |

The zip's CMakeLists.txt lists the two new files, so Visual Studio re-runs CMake by itself before the build. If BatchAnimationImport.cpp is still missing from the project after that, run CMake again the way the solution was first made, then build.
