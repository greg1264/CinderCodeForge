# 5.15 Engine change: glTF and GLB import: Where the zip goes
tags: engine, change, gltf, and, glb, import, tools, svfire, manual, cryengine
about: New files: GltfToFbx.h / .cpp and ThirdParty/cgltf (cgltf 1.14, MIT licence).
status: reference (svfire manual v48)
---
### Where the zip goes

| Step | Do this |
| --- | --- |
| 1 | Close Sandbox and the GameLauncher. |
| 2 | Back up Code\Sandbox\Plugins\MeshImporter in the engine source. |
| 3 | Unzip MeshImporter_Gltf6.zip into Code\Sandbox\Plugins. Check: MeshImporter\GltfToFbx.cpp and MeshImporter\ThirdParty\cgltf\cgltf.h exist. |
| 4 | New files: run CMake (Configure, then Generate) into the solutions folder. Already done for an earlier MeshImporter_Gltf zip? Skip it. |
| 5 | Reload the engine solution, Profile x64. Right-click **MeshImporter**, Build. |
| 6 | Start Sandbox from the engine build. |

New files: GltfToFbx.h / .cpp and ThirdParty/cgltf (cgltf 1.14, MIT licence). Changed: BatchMeshImport.cpp, BatchAnimationImport.cpp, CMakeLists.txt and meshimporter.waf_files.
