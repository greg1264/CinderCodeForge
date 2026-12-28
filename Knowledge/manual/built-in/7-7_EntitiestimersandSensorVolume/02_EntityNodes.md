# 7.7 Entities, timers and Sensor Volume: Entity nodes
tags: entities, timers, and, sensor, volume, built-in, svfire, manual, cryengine
about: Entity nodes: Node and pins, GetName, GetObjectId, FindByName, **Hide** ['m', 'In: Entity, Hide'], IsHidden, SetTransform
status: reference (svfire manual v48)
---
### Entity nodes

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **GetName** ['m', 'In: Entity'] ['m', 'Out: Name'] | Get name of entity. |
|  |  |
| **GetObjectId** ['m', 'In: Entity'] ['m', 'Out: ObjectId'] | Get object id from entity. |
|  |  |
| **FindByName** ['m', 'In: Name'] ['m', 'Out: Entity'] | Finds an entity by name. |
|  |  |
| **Hide** ['m', 'In: Entity, Hide'] | Show/hide entity. |
|  |  |
| **IsHidden** ['m', 'In: Entity'] ['m', 'Out: Visible'] | True when the entity is hidden. Careful: the output is labelled Visible, but it is true when the entity is hidden. |
|  |  |
| **SetTransform** ['m', 'In: Entity, transform'] | Set Entity Transformation. |
|  |  |
| **GetTransform** ['m', 'In: Entity'] ['m', 'Out: transform'] | Get Entity Transformation. |
|  |  |
| **SetRotation** ['m', 'In: Entity, rotation'] | Set Entity Rotation. |
|  |  |
| **GetRotation** ['m', 'In: Entity'] ['m', 'Out: rotation'] | Get Entity Rotation. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **SetPosition** ['m', 'In: Entity, Position'] | Set Entity Position. |
|  |  |
| **Spawn** ['m', 'In: Entity Class, Transform'] ['m', 'Out: Entity'] | Spawns an entity instance in the world. Entity Class is a class name, such as a Schematyc entity class. |
|  |  |
| **Remove** ['m', 'In: Entity'] | Removes an entity instance from the world. |
|  |  |
