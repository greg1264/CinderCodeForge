# 7.2 Meshes, cameras and input: Child Entity
tags: meshes, cameras, and, input, built-in, svfire, manual, cryengine
about: Spawns an entity of the specified type at creation.
status: reference (svfire manual v48)
---
### Child Entity
Spawns an entity of the specified type at creation.
**C++:** Cry::DefaultComponents::CChildEntityComponent, in <DefaultComponents/Utilities/ChildEntityComponent.h>.

| Property | What it sets |
| --- | --- |
| Entity Class | Class of the entity we want to spawn. |
| Lock Transformation | Whether to lock the spawned entities transformation to its parent. |
| Ignore Collisions With | Whether to ignore all collisions with the child. |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **GetChildEntityId** ['m', 'Out: EntityId'] | Gets the bound child entity's identifier. |
|  |  |
