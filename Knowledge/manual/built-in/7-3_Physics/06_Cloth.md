# 7.3 Physics: Cloth
tags: physics, built-in, svfire, manual, cryengine
about: Physicalizes mesh as cloth/soft object.
status: reference (svfire manual v48)
---
### Cloth
Physicalizes mesh as cloth/soft object. (one per entity) Cannot share an entity with Character Controller, Vehicle Physics, Area or Rigidbody.
**C++:** Cry::DefaultComponents::CClothComponent, in <DefaultComponents/Physics/ClothComponent.h>.

| Property | What it sets |
| --- | --- |
| File | Determines the CGF to load. |
| Material | Specifies the override material for the selected object. |
| Cast Shadows | Sets whether the cloth will cast shadows. |
| Mass | Mass of the cloth object (only useful lighter than air closed objects). |
| Density | Density of cloth's vertices (only affects floating in water). Unlike rigid bodies, cloth can have independent mass and density settings. |
| Thickness | Thickness, used for collision detection. Every cloth vertex is surrounded with a colliding sphere with this radius. |
| Mass Decay | — |
| Friction | Friction at collision points. |
| Air Resistance | Sets how strongly cloth is affected by the wind. |
| Wind | Extra wind added to this cloth, on top of the global/physical areas. |
| Wind Variance | Adds random variance to the wind to make the cloth more flappy. |
| Pressure | Internal pressure for closed cloth. |
| Density Inside | — |
| Impulse Scale | Scales hit impulses applied to the cloth (to avoid excessive reaction). |
| Explosion Scale | Scales explosion impulses applied to the cloth (to avoid excessive reaction). |


| Property | What it sets |
| --- | --- |
| Simulation Parameters | Simulation parameters. Inside: Maximum Time Step, Sleep Speed, Damping. |
| Terrain Collisions | Enables collisions with the main terrain. |
| Static Collisions | Enables collisions with static objects. |
| Dynamic Collisions | Enables collisions with 'normal' physical object, i.e. rigid bodies, ragdolls, vehicles. |
| Player Collisions | Enables collisions with legacy-style players (PE_LIVING). |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **AttachToEntity** ['m', 'In: Target Entity, Entity Part Id'] | Adds a constraint, tying this component's physical entity to the specified entity. |
|  |  |
