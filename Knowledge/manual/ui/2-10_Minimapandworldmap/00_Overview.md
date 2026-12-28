# 2.10 Minimap and world map
tags: minimap, and, world, map, ui, svfire, manual, cryengine
about: A round minimap on the HUD, a big map in the menu, and a blip on anything you choose.
status: reference (svfire manual v48)
---
# 2.10 Minimap and world map
A round minimap on the HUD, a big map in the menu, and a blip on anything you choose.

> **Quick start**
> 1. Sandbox: **Terrain > Export Heightmap**, 16-bit **.raw**.
> 2. SimpleUI, HUD tab: **Add minimap**, then **Make from heightmap...**. Pick the .raw, **Make and use**.
> 3. Save the layout (Ctrl+S).
> 4. Add a **Minimap Marker** component to every entity that needs a blip.
> 5. Enter game mode. The map follows you and turns as you turn.


> **Tip**
> For the big map: Menu tab, a page with **Add map**, and a button whose action is **page:map** (the page name).


> **Common Mistake**
> Blips or the arrow show as plain squares: the sprite is not in that layout's atlas. The menu has its own atlas, so **map_arrow**, **blip** and **blip_diamond** must be added there too.


### It works if…

**It works if…**
- The minimap shows the ground under you and turns with you.
- Blips sit on top of the map, inside the ring.
- While driving, the map follows the car.
- The menu map shows the whole level with the same blips.

*Every setting and node is on the next pages: "2.10 Minimap and world map: in detail".*
