# 6.10 Interactive objects
tags: interactive, objects, node-reference, svfire, manual, cryengine
about: Interactive Models, the Screen Raycast nodes for what was hit, and Remove Interactive Object.
status: reference (svfire manual v48)
---
# 6.10 Interactive objects
Interactive Models, the Screen Raycast nodes for what was hit, and Remove Interactive Object.

> **Quick start**
> 1. **Interactive Models** goes on one entity in the level. It has properties only, no nodes.
> 2. **Get Last Hit Type** and **Get Last Hit Vegetation** are Screen Raycast nodes: add them from the player's Screen Raycast.
> 3. **Remove Interactive Object** is a global node, in the **Interactive Objects** group.
> 4. In C++: CInteractiveModelsComponent in Components/EntityType.h, CScreenRaycastComponent in GameTokenSchematyc/GameTokenSchematyc.h, Nodes::InteractiveObjects in Components/GlobalNodes.h.


> **Tip**
> Get Last Hit Type answers after any cast, with Text 2 empty too, so a graph can show a use prompt before the key is pressed.


> **Common Mistake**
> Giving Remove Interactive Object an entity that is not a stand-in, such as a door. Removed comes back false and nothing happens: use the door's own nodes.


### It works if…

**It works if…**
- Get Last Hit Type matches the Type on the raycast signal.
- Remove Interactive Object gives Removed true for a plant the ray just hit.

*Every setting and node is on the next pages: "6.10 Interactive objects: in detail".*
