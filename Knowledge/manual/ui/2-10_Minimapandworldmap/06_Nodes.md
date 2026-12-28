# 2.10 Minimap and world map: Nodes
tags: minimap, and, world, map, ui, svfire, manual, cryengine
about: Nodes: Node, Set / Get Minimap Range, Set Minimap Rotate, Set / Get Menu Map Range, Set Marker Enabled, Set / Get Marker Sprite, Set Marker Color
status: reference (svfire manual v48)
---
## 2.10 Minimap and world map: in detail

### Nodes

| Node | What it does |
| --- | --- |
| Set / Get Minimap Range | Zoom of the HUD minimap in metres. 0 shows the whole map. |
| Set Minimap Rotate | Turns Turn with the camera on or off on the HUD minimap. |
| Set / Get Menu Map Range | The same zoom for the map element in the menu. |
| Set Marker Enabled | Shows or hides this entity's blip. |
| Set / Get Marker Sprite | Changes the blip art, for example to blip_diamond. |
| Set Marker Color | Tints the blip, for example red when the entity turns hostile. |
| Marker changes made while playing are undone when game mode ends. From C++, every Minimap Marker setting can be read and set as well. |  |
