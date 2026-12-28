# 2.10 Minimap and world map: Minimap Marker: the blips
tags: minimap, and, world, map, ui, svfire, manual, cryengine
about: Add the Minimap Marker component to any entity: an enemy, the car, a door.
status: reference (svfire manual v48)
---
### Minimap Marker: the blips
Add the **Minimap Marker** component to any entity: an enemy, the car, a door. It needs nothing else.

| Property | Meaning |
| --- | --- |
| Sprite | The blip art from the atlas. Default blip; blip_diamond for vehicles. |
| Size | Blip size in pixels before Marker scale. Default 18. |
| Color R / G / B / A | Tint, 0-1 or 0-255. The art is white, so the colour is the blip colour. |
| Show On Minimap / Show On Map | Which of the two maps show it. |
| Turn With Entity | The blip turns as the entity turns. A turned diamond can look like a square. |
| Stick To Edge | When it is off the minimap, it waits at the edge instead of vanishing. |
| Enabled | Off hides the blip. |
