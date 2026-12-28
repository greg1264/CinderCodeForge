# 2.10 Minimap and world map: Minimap and world map: in detail, While playing
tags: minimap, and, world, map, ui, svfire, manual, cryengine
about: • On foot the map turns with the camera.
status: reference (svfire manual v48)
---
## 2.10 Minimap and world map: in detail

| Setting | What it does |
| --- | --- |
| Picture turn / Mirror | Only if blips land in the wrong place: turn or mirror the picture until they match. The layout reloads live. |
| World corner | The south-west corner of what the picture covers, in metres. 0, 0 for a whole-terrain picture. |
| World size m | How many metres the picture covers. Whole terrain uses the level's size in game. Make from heightmap sets it for you. |


### While playing
• On foot the map turns with the camera. In a car or plane it turns with the vehicle instead, smoothed a little
so it doesn't sway. • Some blips are hidden on purpose: the player himself, the vehicle he is driving, and anything attached to him (his weapons, for example). • The map, ring, blips and arrow draw in that order, so blips are always on top of the picture.
