# 6.1 Global nodes: Gameplay Teams, Input
tags: global, nodes, node-reference, svfire, manual, cryengine
about: C++: Nodes::GameplayTeams, in Components/GlobalNodes.h.
status: reference (svfire manual v48)
---
### Gameplay Teams
**C++:** Nodes::GameplayTeams, in Components/GlobalNodes.h. Defined at the end of GameTokenSchematyc/GameTokenSchematyc.cpp.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Set Entity Team** ['m', 'In: Entity, Team'] ['m', 'Out: Found'] | Sets the Gameplay Team of the given entity only, adding the component if it has none. Back to its Properties value when game mode ends. |
|  |  |
| **Get Entity Team** ['m', 'In: Entity'] ['m', 'Out: Team'] | The given entity's Gameplay Team; Neutral when it has none. |
|  |  |


### Input
**C++:** Nodes::Input, in Components/GlobalNodes.h. Defined at the end of Components/InputNodes.cpp.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Set Player Input Enabled** ['m', 'In: Action Map, Enabled'] ['m', 'Out: Found'] | Switches an action map's bindings off or back on, the way an open menu does; the player's map is usually inputbindings. Put back when game mode ends. |
|  |  |
| **Is Player Input Enabled** ['m', 'In: Action Map'] ['m', 'Out: Enabled'] | True while the action map is on; false while a menu, Set Player Input Enabled or a vehicle has it off. |
|  |  |
