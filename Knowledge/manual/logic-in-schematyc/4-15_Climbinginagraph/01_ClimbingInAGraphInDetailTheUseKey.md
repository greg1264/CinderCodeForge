# 4.15 Climbing in a graph: Climbing in a graph: in detail, The use key
tags: climbing, graph, logic-in-schematyc, svfire, manual, cryengine
about: Two components on two entities.
status: reference (svfire manual v48)
---
## 4.15 Climbing in a graph: in detail
Two components on two entities. A graph only sees the nodes and signals of the components on its own entity, so the ledge or ladder and the player each get their own set.

| Graph | What its Add list has |
| --- | --- |
| The ledge or ladder entity | Climb Point: a Set and a Get for Enabled, Climb Mode, Width, Height, Hang Offset, Climb Over Offset, Allow Climb Over, Allow Climb Down and Debug Draw. No signals. |
| mplayer, any of its graphs | Climber: Try Grab, Pull Up, Drop, Climb Move, Can Grab, Is Climbing, Get Climb State, Get Climb Point, a Set and a Get for every setting, and the eight climb signals. |


### The use key
The same graph as figure 1.41. Text 2 carries the action's name, so the **use** case only runs for the use key. Try Grab takes whatever is in reach: a ladder, a ledge, or, standing on top, the edge to climb down.
• **Grabbed** is false when nothing is in reach. Leave it unwired, or Branch on it for a "nothing here" sound. • Chapter 4.14's Raycast Signal chain answers the same press. With no Climb Point in reach, Try Grab
does nothing, so cars and doors work as before. • Ledges grab by themselves while jumping (Auto Grab Ledges). Try Grab is their backup, and the only way onto a ladder.
