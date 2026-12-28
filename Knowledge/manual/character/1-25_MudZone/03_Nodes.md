# 1.25 Mud Zone: Nodes
tags: mud, zone, character, svfire, manual, cryengine
about: Nodes: Node and pins, Is Entity In Mud, Get Entity Mud, Get In Mud Count / Get In Mud Entity, Set / Is Mud Enabled, Add / Get / Reset Mud Wear, **Clear Mud Tracks**
status: reference (svfire manual v48)
---
### Nodes

| Node and pins | What it does |
| --- | --- |
| **Is Entity In Mud** ['m', 'In: Entity. Out: In Mud'] | True while that entity is in this zone. |
| **Get Entity Mud** ['m', 'In: Entity. Out: Found, Sink, Slow'] | How far its model is down and how much of the slow it gets right now. |
| **Get In Mud Count / Get In Mud Entity** ['m', 'Count; Index -> Entity'] | Walk the list of what is in the mud. |
| **Set / Is Mud Enabled** ['m', 'Enabled'] | Off: everything in it rises and gets Mud Left. |
| **Add / Get / Reset Mud Wear** ['m', 'Position, Amount'] | Wear by hand (an explosion, a herd). Reset = every tile smooth. |
| **Clear Mud Tracks** | Removes every footprint and rut this zone made. |
| **Set / Get Mud Sink Depth, Slow, Grip, Edge,** **Track Materials, Wear Materials, Size, Debug** **Draw** ['m', "the group's values"] | Change a whole group in game. All of it goes back to the Properties values when game mode ends. |
| **Mud: Is In Mud / Get Mud State** ['m', 'In: Entity. Out: In Mud, Sink, Slow, Zone'] | Global nodes: ask about any entity without knowing the zone. |
