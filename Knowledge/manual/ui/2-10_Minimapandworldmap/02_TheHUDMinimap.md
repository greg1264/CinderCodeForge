# 2.10 Minimap and world map: The HUD minimap
tags: minimap, and, world, map, ui, svfire, manual, cryengine
about: Add minimap puts a minimap element in the HUD layout.
status: reference (svfire manual v48)
---
## 2.10 Minimap and world map: in detail

### The HUD minimap
**Add minimap** puts a **minimap** element in the HUD layout. Move and size it on the canvas like any element; the settings below are in its Map group. The editor always previews north up and centred.

| Setting | What it does |
| --- | --- |
| Map picture | The .dds from Make from heightmap. The game can't use a .png (the editor can). |
| Shape | Round or Square. |
| Size | Width and height in pixels, at the layout's reference size. |
| Range m | Metres from the centre to the edge: the zoom. 0 shows the whole map. |
| Turn with the camera | On: the map turns and the arrow always points up. Off: north is up and the arrow turns. |
| Centre on the player | On: the map slides under the player. Off: it stays still and the arrow moves. |
| Frame sprite / scale | A ring around the map, as a multiple of its size (1.15 for minimap_ring). Empty draws a thin dark edge; none draws nothing. |
| Arrow sprite / size | The player arrow (map_arrow). Empty draws a white triangle. |
| Marker scale | Makes every blip on this map bigger or smaller. |
