# 6.2 Player and camera: Screen Raycast
tags: player, and, camera, node-reference, svfire, manual, cryengine
about: C++: CScreenRaycastComponent, in GameTokenSchematyc/GameTokenSchematyc.h.
status: reference (svfire manual v48)
---
### Screen Raycast
**C++:** CScreenRaycastComponent, in GameTokenSchematyc/GameTokenSchematyc.h. Get it with GetComponent<CScreenRaycastComponent>() on the entity that has it.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Raycast From Screen** ['m', 'In: X, Y, Max Distance, Text 2'] ['m', 'Out: Hit, Position, Normal, Entity Id, Entity'] ['m', 'Name, Distance, World Hit'] | Casts through a viewport pixel, skipping the ignore list; negative X or Y uses the live viewport centre. With Text 2 filled in it also sends the raycast signal (Send Name) to every raycast listener: Type = the hit's Entity Types, Text = its name, Text 2, Number = distance, Entity, Bool = Hit, Vector = position. Empty Text 2 sends nothing. |
|  |  |
| **Get Last Hit Entity** ['m', 'Out: Entity'] | Entity from the most recent cast, as a return value; use if the Entity Id socket on the cast node stays empty. |
|  |  |
| **Get Last Hit Entity Name** ['m', 'Out: Entity Name'] | Name of what the most recent cast hit; empty after a miss. |
|  |  |
| **Get Screen Ray** ['m', 'In: X, Y'] ['m', 'Out: Success, Origin, Direction'] | Same ray without casting; use for tracer origins or a manually spawned projectile. |
|  |  |
| **Add Ignore Entity** ['m', 'In: Entity'] | Adds a runtime entity to the ignore list; use for spawned entities the properties cannot name. |
|  |  |
| **Add Ignore Entity By Name** ['m', 'In: Entity Name'] | Adds the entity with this name to the ignore list; @player works. Does nothing when no entity has the name. |
|  |  |
| **Clear Ignore Entities** ['m', 'No pins'] | Clears only the runtime additions; the component's named properties still apply. |
|  |  |
| **Set Screen Raycast Debug** ['m', 'In: Enabled'] | Draws the last ray red on a hit and blue on a miss, with a sphere at the impact. |
|  |  |
| **Send Last Team Raycast Hit** ['m', 'In: Damage'] ['m', 'Out: Accepted'] | Sends the latest entity raycast hit to its Team Raycast Hit Listener; the Screen Raycast owner is the attacker and only hostile Team 1/Team 2 pairs are accepted. |
|  |  |
