# 5.16 Simple Nodes: Toolbar
tags: simple, nodes, tools, svfire, manual, cryengine
about: Toolbar: Button, **New**, **From template...**, **Open...**, **Generate...**, Write files, **Save as new...**
status: reference (svfire manual v48)
---
### Toolbar

| Button | What it does |
| --- | --- |
| **New** | Starts an empty node. Files already written stay as they are. |
| **From template...** | A ready flow node: Any, Any (data only), Is Editor, Sequentializer, Gate, Once, Counter, Route By Number. Only Generate is left to do. |
| **Open...** | Opens a node made here (its .cpp) to change it, or any component .cpp to look at its nodes. |
| **Generate...** | Shows every file and CMakeLists line first. Nothing is written until **Write files**. With a new Name it renames the node: same GUID, old files removed, graphs keep their wires. |
| **Save as new...** | Writes the node as a NEW node: new name, new GUID. The node it came from stays as it is. |
| **Settings...** | Project root (the folder with Code and Assets) and Engine root (the folder with Code/CryEngine). |
