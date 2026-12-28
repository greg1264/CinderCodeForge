# 6.8 Doors, range and types: Persistent State
tags: doors, range, and, types, node-reference, svfire, manual, cryengine
about: C++: CPersistentStateComponent, in GameTokenSchematyc/GameTokenSchematyc.h.
status: reference (svfire manual v48)
---
### Persistent State
**C++:** CPersistentStateComponent, in GameTokenSchematyc/GameTokenSchematyc.h. Get it with GetComponent<CPersistentStateComponent>() on the entity that has it.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Set Persistent State** ['m', 'In: State'] | Sets the state label that Save Dynamic World stores for this entity. |
|  |  |
| **Get Persistent State** ['m', 'Out: State'] | Returns this entity's current persistent state label. |
|  |  |
| **Save Entity State** ['m', 'In: Save Name, State'] ['m', 'Out: Success'] | Writes this entity's explicit state label to a named entity-state save file. |
|  |  |
| **Load Entity State** ['m', 'In: Save Name'] ['m', 'Out: State'] | Loads this entity's state label from a named entity-state save file. |
|  |  |


| Signal and pins | When it is sent |
| --- | --- |
| **Persistent State Restored** ['m', 'Pins: State'] | Sent after a dynamic-world load restores this entity's persistent state label. |
