# 6.1 Global nodes: Skills, String
tags: global, nodes, node-reference, svfire, manual, cryengine
about: C++: Nodes::Skills, in Components/GlobalNodes.h.
status: reference (svfire manual v48)
---
### Skills
**C++:** Nodes::Skills, in Components/GlobalNodes.h. Defined at the end of Components/SkillPoints.cpp.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Give Skill Points** ['m', 'In: Entity, Amount'] ['m', 'Out: Given'] | For a collected item: adds points to the entity's Skill Points. Entity empty = the Local Player. |
|  |  |


### String
**C++:** Nodes::String, in Components/GlobalNodes.h. Defined at the end of Components/LogicAny.cpp.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Set String** ['m', 'In: Value'] ['m', 'Out: Out'] | Like Flow Graph's String:SetString: type the text once in Value, then wire Out to as many text pins as you like. |
|  |  |
