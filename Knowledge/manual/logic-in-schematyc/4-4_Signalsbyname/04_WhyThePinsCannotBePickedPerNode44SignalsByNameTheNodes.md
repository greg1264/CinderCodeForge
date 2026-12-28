# 4.4 Signals by name: Why the pins cannot be picked per node, 4.4 Signals by name: the nodes
tags: signals, name, logic-in-schematyc, svfire, manual, cryengine
about: A Schematyc signal made in the Script Browser lets you choose its inputs and their types.
status: reference (svfire manual v48)
---
### Why the pins cannot be picked per node
A Schematyc signal made in the Script Browser lets you choose its inputs and their types. Nodes from Game.dll cannot do that: their pins come from the C++ function and are always all shown. Only the engine's own nodes, such as Switch and Send Signal, have editable pins, and those are registered inside the engine's Schematyc module where a plugin cannot add to them. That is why every signal by name carries the same full set.

## 4.4 Signals by name: the nodes
Fill only the pins the listener reads. Unfilled pins arrive empty or 0.
