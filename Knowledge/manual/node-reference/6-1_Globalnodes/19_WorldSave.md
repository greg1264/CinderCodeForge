# 6.1 Global nodes: World Save
tags: global, nodes, node-reference, svfire, manual, cryengine
about: C++: Nodes::WorldSave, in Components/GlobalNodes.h.
status: reference (svfire manual v48)
---
### World Save
**C++:** Nodes::WorldSave, in Components/GlobalNodes.h. Defined at the end of GameTokenSchematyc/GameTokenSchematyc.cpp.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Save Dynamic World** ['m', 'In: Save Name'] ['m', 'Out: Success'] | Saves non-static transforms, physics, component properties and runtime entity proxies without GameTokens or a legacy player actor. |
|  |  |
| **Load Dynamic World** ['m', 'In: Save Name'] ['m', 'Out: Success'] | Restores the non-static entities saved by Save Dynamic World. |
|  |  |
| **Save Entity State** ['m', 'In: Entity Name, Save Name, State'] ['m', 'Out: Success'] | Always-visible node that saves one uniquely named entity's state label. |
|  |  |
| **Load Entity State** ['m', 'In: Entity Name, Save Name'] ['m', 'Out: State'] | Always-visible node that loads one uniquely named entity's saved state label. |
|  |  |
| **Rename Entity** ['m', 'In: Entity Name, New Name'] ['m', 'Out: Renamed'] | Always-visible node that gives a uniquely named entity a new name while the game runs. Refuses a name another entity already has. |
|  |  |
| **Reset All Persistence** ['m', 'Out: Files Removed'] | Deletes every dynamic world, persistent token, and entity state save file; returns the total removed, or -1 on failure. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Delete All Dynamic World Saves** ['m', 'Out: Files Removed'] | Deletes every dynamic world snapshot; use when a stale snapshot is restoring state onto entities that have since changed. |
|  |  |
| **Delete Dynamic World Save** ['m', 'In: Save Name'] ['m', 'Out: Deleted'] | Deletes the dynamic world save with this name. Deleted is false when there was none. |
|  |  |
| **Delete All Persistent Token Saves** ['m', 'Out: Files Removed'] | Deletes every persistent token save; gives how many files went. |
|  |  |
| **Delete Persistent Token Save** ['m', 'In: Save Name'] ['m', 'Out: Deleted'] | Deletes the persistent token save with this name. Deleted is false when there was none. |
|  |  |
| **Delete All Entity State Saves** ['m', 'Out: Files Removed'] | Deletes every entity state save; gives how many files went. |
|  |  |
| **Delete Entity State Save** ['m', 'In: Save Name'] ['m', 'Out: Deleted'] | Deletes the entity state save with this name. Deleted is false when there was none. |
|  |  |
