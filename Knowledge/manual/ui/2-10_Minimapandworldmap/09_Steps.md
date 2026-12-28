# 2.10 Minimap and world map: Steps
tags: minimap, and, world, map, ui, svfire, manual, cryengine
about: Steps: Step, 1, 2, Make from heightmap..., Tools > Map from heightmap..., Save as, Make and use
status: reference (svfire manual v48)
---
### Steps

| Step | Do this |
| --- | --- |
| 1 | In the level: Terrain > Export Heightmap, 16-bit .raw. |
| 2 | SimpleUI: HUD tab **Make from heightmap...**, or Menu tab **Tools > Map from heightmap...**. Give **Save as** a name for this level, e.g. Textures/HUD/forest_map.dds, then **Make and use**. |
| 3 | Give the level something that runs once at its start: a small Schematyc entity placed only in this level, or the level's own Flow Graph. |
| 4 | On that start: **Set Level Map** (global group **Maps**). Picture = the .dds game path. A picture of the whole terrain: World X 0, World Y 0, World Size 0. |
| 5 | Play. The log says [Minimap] Set Level Map in '<level>': picture ..., area .... |
