# 7.5 Lights and effects: Decal
tags: lights, and, effects, built-in, svfire, manual, cryengine
about: Exposes support for spawning decals.
status: reference (svfire manual v48)
---
### Decal
Exposes support for spawning decals.
**C++:** Cry::DefaultComponents::CDecalComponent, in <DefaultComponents/Effects/DecalComponent.h>.

| Property | What it sets |
| --- | --- |
| Default Spawn | Whether or not to automatically spawn the decal. |
| Material | The material we want to use on decals. |
| Follow Entity | Whether or not the decal follows the entity. |
| Projection Type | The method of projection we want to use. Choices: Planar, Static Objects, Terrain, Terrain and Static Objects. |
| Projection Depth | The depth at which we should project the decal. |
| Sort Priority | Sorting priority, used to resolve depth issues with other decals. |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Spawn** ['m', 'No pins'] | Spawns the decal. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Remove** ['m', 'No pins'] | Removes the spawned decal, if any. |
|  |  |
