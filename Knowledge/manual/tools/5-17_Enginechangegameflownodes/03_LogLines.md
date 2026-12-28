# 5.17 Engine change: game flow nodes: Log lines
tags: engine, change, game, flow, nodes, tools, svfire, manual, cryengine
about: From C++: describe the node with the helpers in CrySchematyc/IGameFlowNodes.h (FlowPin, DataPin, Setting, State, NodeDesc) and call Schematyc::GameFlowNodes::Re
status: reference (svfire manual v48)
---
### Log lines

| Line | Means |
| --- | --- |
| [Schematyc] game flow node 'X' registered from game code (<guid>) | Ready in the right-click menu. |
| ... in place of the node with the same GUID | It replaced a built-in node (the Sequentializer). |
| ... NOT registered: this engine's CrySchematyc has no game flow nodes | CrySchematyc is the old one: run CMake, build CrySchematyc. |
| ... NOT registered: <why> | The node breaks a rule, e.g. a data node with no data output. Fix it in Simple Nodes. |

From C++: describe the node with the helpers in CrySchematyc/IGameFlowNodes.h (FlowPin, DataPin, Setting, State, NodeDesc) and call Schematyc::GameFlowNodes::RegisterNode. Every flow .cpp Simple Nodes writes is a working example.
