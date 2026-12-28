# 5.16 Simple Nodes: Simple Nodes: nodes with a Logic, Node
tags: simple, nodes, tools, svfire, manual, cryengine
about: Action, Branch and Calculate nodes run a Logic: a ready piece of C++ picked from a list.
status: reference (svfire manual v48)
---
## 5.16 Simple Nodes: nodes with a Logic
Action, Branch and Calculate nodes run a Logic: a ready piece of C++ picked from a list. You set the pins; the tool writes the Schematyc node, the Flow Graph node and a C++ call that does the same, so code can use it too.

### Node

| Field | What it does |
| --- | --- |
| **Type** | Action, Branch, Calculate, Timer or Flow (page before). |
| **Name** | On the node, e.g. Add Numbers. Without spaces it is also the file name: Nodes/AddNumbers.cpp. |
| **Group** | Where the node is listed, e.g. Simple Math. |
| **Description** | The tooltip. Empty = the Logic's description. |
| **CMakeLists, Project, Browse...** | Which CMakeLists the files belong to. **Project** = your Code/CMakeLists.txt (builds Game). |
| **Folder** | Folder for the files, next to that CMakeLists, e.g. Nodes. |
| **Schematyc node, Flow Graph** **node** | Which nodes to make. The C++ call is always made. |
