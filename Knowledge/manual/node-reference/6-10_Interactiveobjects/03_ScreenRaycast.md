# 6.10 Interactive objects: Screen Raycast
tags: interactive, objects, node-reference, svfire, manual, cryengine
about: C++: CScreenRaycastComponent, in GameTokenSchematyc/GameTokenSchematyc.h.
status: reference (svfire manual v48)
---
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
