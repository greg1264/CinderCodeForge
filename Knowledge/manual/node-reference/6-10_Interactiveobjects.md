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

## 6.10 Interactive objects: in detail
One heading per component, with its C++ class and header. Get the component from the entity with GetComponent, check it is not nullptr, then call the function under the node. The Screen Raycast's other nodes are in chapter 6.2.

### Interactive Models
**C++:** CInteractiveModelsComponent, in Components/EntityType.h. Get it with GetComponent<CInteractiveModelsComponent>() on the entity that has it.

| Property | What it does |
| --- | --- |
| Models 1 to 8 | Model file names, comma separated, without folder or .cgf, such as chest_small,chest_big. Not case sensitive. C++: m_models1 to m_models8. |
| Types 1 to 8 | The Types the stand-in for that slot's models gets, such as container. Empty skips the slot. C++: m_types1 to m_types8. |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **FindTypes** ['m', 'C++ only'] | Types of the first slot of this component that lists the model; false if none. |
|  |  |
| **TypesForModel** ['m', 'C++ only'] | The same, across every Interactive Models in the level. |
|  |  |


### Screen Raycast
**C++:** CScreenRaycastComponent, in GameTokenSchematyc/GameTokenSchematyc.h. Get it with GetComponent<CScreenRaycastComponent>() on the player.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Get Last Hit Type** ['m', 'Out: Type'] | Type of the most recent cast's hit, as a return value: the hit entity's Entity Types, and for an interactive plant or brush its stand-in's. Empty for anything else. The same Type the raycast signal carries. |
|  |  |
| **Get Last Hit Vegetation** ['m', 'Out: Hit Vegetation, Type, Id,'] ['m', 'Model, Usable'] | Engine vegetation from the most recent cast. Hit Vegetation is true when it hit a plant. Type is the model file name, Id the vegetation group, Model the full path, Usable true when it is interactive. A brush gives Hit Vegetation false, with Type and Model filled. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Raycast From Screen** ['m', 'In: X, Y, Max Distance, Text 2'] ['m', 'Out: Hit, Position, Normal, Entity Id, Entity'] ['m', 'Name, Distance, World Hit'] | Pins unchanged. An interactive plant or brush now comes back as its stand-in: Entity Id set, World Hit false. With Text 2 filled in, the signal also carries Integer, the vegetation group (-1 for a brush and for every other hit), and Text 3, the model path. |
|  |  |


### Interactive Objects
**C++:** Nodes::InteractiveObjects, in Components/GlobalNodes.h. A global node: pick it from the Interactive Objects group in any graph.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Remove Interactive Object** ['m', 'In: Entity'] ['m', 'Out: Removed'] | Picks up an interactive plant or brush. Entity is its stand-in from the raycast. Hides it, removes its physics and deletes the stand-in; it stays gone until game mode ends. Removed is false when Entity is not a stand-in. |
|  |  |


