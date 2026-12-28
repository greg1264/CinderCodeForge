# 5.17 Engine change: game flow nodes: Where the zips go
tags: engine, change, game, flow, nodes, tools, svfire, manual, cryengine
about: New files: IGameFlowNodes.h, ScriptGraphGameFlowNode.h / .cpp.
status: reference (svfire manual v48)
---
### Where the zips go

| Step | Do this |
| --- | --- |
| 1 | Close Sandbox and the GameLauncher. |
| 2 | Back up Code\CryEngine\CrySchematyc and Code\CryEngine\CryCommon\CrySchematyc in the engine source. |
| 3 | Unzip Engine_FlowNodes1.zip into the engine source folder. Check: CryCommon\CrySchematyc\IGameFlowNodes.h and Core\Impl\Script\Graph\Nodes\ScriptGraphGameFlowNode.cpp exist. |
| 4 | New files: CMake GUI on the engine's solutions folder, **Configure**, then **Generate**. Don't skip it: Visual Studio does not rerun CMake for this. |
| 5 | Unzip AnyData_Engine_Tool.zip the same way (data nodes; changed files only, no CMake). |
| 6 | Reload the engine solution, Profile x64. Right-click **CrySchematyc**, Build. Then **EditorSimpleNodes**. |
| 7 | Build **Game** in the project solution, then start Sandbox. |

New files: IGameFlowNodes.h, ScriptGraphGameFlowNode.h / .cpp. Changed: ScriptGraphNodeFactory.h /.cpp, ScriptGraph.cpp and Core/Impl/CMakeLists.txt.
