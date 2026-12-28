# 5.17 Engine change: game flow nodes
tags: engine, change, game, flow, nodes, tools, svfire, manual, cryengine
about: Schematyc nodes from game code with many In and Out pins, settings and memory per entity, like Flow Graph nodes. One CrySchematyc change; af
status: reference (svfire manual v48)
---

# 5.17 Engine change: game flow nodes
Schematyc nodes from game code with many In and Out pins, settings and memory per entity, like Flow Graph nodes. One CrySchematyc change; after it every new flow node is just a Game build.

> **Quick start**
> 1. Install the CrySchematyc change (next pages): CMake once, then build **CrySchematyc**.
> 2. Build **Game**. Start Sandbox.
> 3. Editor.log: **[Schematyc] game flow node 'Sequentializer' registered from game code**, in place of the node with the same GUID.
> 4. Open a graph that uses the Sequentializer: wires and Outputs are as before.
> 5. Make your own in Simple Nodes: **From template...**, or Type **Flow** (5.16).


> **Tip**
> The engine's own Sequentializer stays compiled. If the game's copy is missing, graphs fall back to it.


> **Common Mistake**
> Building CrySchematyc without running CMake first. Visual Studio does not pick up the new files by itself, and the log says: NOT registered: this engine's CrySchematyc has no game flow nodes.


### It works if…

**It works if…**
- The log says registered from game code.
- Graphs with the Sequentializer still work as before.
- A template node from Simple Nodes is in the right-click menu.

*Every setting and step is on the next pages: "5.17 Engine change: game flow nodes: in detail".*

## 5.17 Engine change: game flow nodes: in detail
A Schematyc function from Game.dll always gets exactly one In and one Out. Nodes like Gate or Sequentializer had to live inside CrySchematyc, so each new one meant an engine build. The change adds a small registry to CrySchematyc that Game.dll fills at start: a node described in game code becomes a real Schematyc graph node.

### What a flow node can have

| Part | What it is |
| --- | --- |
| **Flow inputs and outputs** | Any number, up to 64 a side. Each flow input runs the node. |
| **Data pins** | Bool, Int, Float, String, Entity, Vec3. Inputs have defaults. |
| **Repeated pins** | One copy per a setting's value (Out 1 ... Out N), up to 256. |
| **Settings** | Whole numbers in the node's properties panel, saved with the graph. |
| **Remembered values** | Kept for each entity while the game runs. |
| **No flow input** | A data node: it runs when a node reading its outputs runs; the input that changed counts as fired. |
| **A built-in node's GUID** | The game node takes its place, and graphs keep their wires. |


### Log lines

| Line | Means |
| --- | --- |
| [Schematyc] game flow node 'X' registered from game code (<guid>) | Ready in the right-click menu. |
| ... in place of the node with the same GUID | It replaced a built-in node (the Sequentializer). |
| ... NOT registered: this engine's CrySchematyc has no game flow nodes | CrySchematyc is the old one: run CMake, build CrySchematyc. |
| ... NOT registered: <why> | The node breaks a rule, e.g. a data node with no data output. Fix it in Simple Nodes. |

From C++: describe the node with the helpers in CrySchematyc/IGameFlowNodes.h (FlowPin, DataPin, Setting, State, NodeDesc) and call Schematyc::GameFlowNodes::RegisterNode. Every flow .cpp Simple Nodes writes is a working example.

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

### When it goes wrong

| Symptom | Cause and fix |
| --- | --- |
| NOT registered: ... has no game flow nodes | CMake wasn't run before building CrySchematyc. Run it, build again. |
| Game build fails on IGameFlowNodes.h | The engine change isn't unzipped yet: Game includes the new header. |
| My Sequentializer doesn't replace the built-in one | Templates and Save as new make a new GUID. Only the game's Sequentializer.cpp keeps the built-in's GUID. |


