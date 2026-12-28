# 2.10 Minimap and world map: Nodes (global group Maps)
tags: minimap, and, world, map, ui, svfire, manual, cryengine
about: It ends by itself when game mode ends or the level unloads, so the next level starts clean.
status: reference (svfire manual v48)
---
### Nodes (global group Maps)

| Node and pins | What it does |
| --- | --- |
| **Set Level Map** ['m', 'In: Picture, World X, World Y, World Size. Out: Found'] | This level's picture for every minimap and menu Map. Empty Picture keeps the layout's. World X / Y = south-west corner of the area it covers; World Size 0 = the whole terrain. Found is false when the file is missing. |
| **Clear Level Map** | Back to the layout's picture and area. |
| **Get Level Map** ['m', 'Out: Active, Picture, World X, World Y, World Size'] | The values in use. Active is false while the layout's picture shows. |

It ends by itself when game mode ends or the level unloads, so the next level starts clean. Flow Graph: **SimpleUI:LevelMap** (Set, Clear, Get). C++: Nodes::Maps::SetLevelMap, ClearLevelMap, GetLevelMap.

> **Common Mistake**
> Putting Set Level Map in the player's graph. The player is the same entity class in every level, so every level would get one picture. Use something that only this level has.
