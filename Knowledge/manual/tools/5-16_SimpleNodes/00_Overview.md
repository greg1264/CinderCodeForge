# 5.16 Simple Nodes
tags: simple, nodes, tools, svfire, manual, cryengine
about: Make a Schematyc node, and its Flow Graph twin, by picking pins and a Logic: no C++ to type. Flow nodes with many In and Out pins come ready
status: reference (svfire manual v48)
---
# 5.16 Simple Nodes
Make a Schematyc node, and its Flow Graph twin, by picking pins and a Logic: no C++ to type. Flow nodes with many In and Out pins come ready from templates. A Sandbox pane: Tools > Simple Nodes.

> **Quick start**
> 1. **Tools > Simple Nodes**. First time: **Settings...**, check **Project root** (your svfire folder) and **Engine** **root**.
> 2. **From template...**, pick **Gate**, **OK**.
> 3. **Generate...**: look over the files it will write, then **Write files**.
> 4. Close Sandbox. Build **Game** (no CMake). Start Sandbox.
> 5. In a Schematyc graph: right-click, type **My Gate**. Wire it like any node.


> **Tip**
> New nodes compile inside Nodes/SimpleNodesRegistry.cpp, so a new node never needs CMake. Just build Game.


> **Common Mistake**
> Flow nodes (all templates, and Type **Flow**) need the game flow nodes engine change (5.17) once. Without it the log says NOT registered and the node isn't in the menu.


### It works if…

**It works if…**
- Generate... ends with "No CMake: just build Game. Restart Sandbox."
- After the build, My Gate is in the Schematyc right-click menu.
- In passes to Out only after Open, and stops after Close.

*Every setting and step is on the next pages: "5.16 Simple Nodes: in detail".*
