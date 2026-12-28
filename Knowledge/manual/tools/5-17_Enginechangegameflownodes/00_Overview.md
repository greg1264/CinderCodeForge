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
