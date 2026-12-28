# 6.1 Global nodes: Players, Range
tags: global, nodes, node-reference, svfire, manual, cryengine
about: C++: Nodes::Players, in Components/GlobalNodes.h.
status: reference (svfire manual v48)
---
### Players
**C++:** Nodes::Players, in Components/GlobalNodes.h. Defined at the end of Components/LocalPlayer.cpp.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Get Local Player** ['m', 'Out: Found, Entity'] | The entity that has the Local Player component; Found is false when none has it. In C++ only the id comes back: INVALID_ENTITYID when Found would be false. |
|  |  |


### Range
**C++:** Nodes::Range, in Components/GlobalNodes.h. Defined at the end of Components/InRange.cpp.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Is Entity In Range** ['m', 'In: Entity A, Entity B, Range, Line Of Sight'] ['m', 'Out: In Range'] | True if Entity B is within Range metres of Entity A; with Line Of Sight, only if nothing blocks the view. Names accept @player. |
|  |  |
| **Get Distance Between** ['m', 'In: Entity A, Entity B'] ['m', 'Out: Distance'] | Metres between two entities, by name; -1 when either is missing. Names accept @player. |
|  |  |
