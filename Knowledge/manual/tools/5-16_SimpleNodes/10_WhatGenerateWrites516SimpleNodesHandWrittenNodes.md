# 5.16 Simple Nodes: What Generate writes, 5.16 Simple Nodes: hand-written nodes
tags: simple, nodes, tools, svfire, manual, cryengine
about: Open... also takes any component .cpp, e.g.
status: reference (svfire manual v48)
---
### What Generate writes

| Part | Where |
| --- | --- |
| **Node files** | Nodes/<Name>.cpp and .h. Their first lines hold the node's settings, so Open... reads it back. |
| **Registry** | Nodes/SimpleNodesRegistry.cpp includes every node file. Only the first node ever adds it (and Nodes/SimpleNodes.h) to the CMakeLists: CMake that once. |
| **CMakeLists** | Checked in a temp copy before it is written. Backup CMakeLists.txt.bak; older ones go to OldBackups (last 10 kept). |
| **After writing** | The status line says what to build, e.g. No CMake: just build Game. Restart Sandbox. |


## 5.16 Simple Nodes: hand-written nodes
**Open...** also takes any component .cpp, e.g. Components/Door.cpp. It lists the component, its properties, function nodes, signals and global nodes, with a preview. Pick a node and press **Edit this node...** to change its name, help texts or Flow Graph twin; the rest is read only.
Pins are drawn in Schematyc's colours: Bool green, Int orange-red, Float mint, String purple, Vec3 yellow, Entity and the rest grey.
