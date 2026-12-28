# 2.10 Minimap and world map: Making the map picture
tags: minimap, and, world, map, ui, svfire, manual, cryengine
about: The map is a top-down picture of the level, made from the terrain heightmap: height colours plus hill shading.
status: reference (svfire manual v48)
---
## 2.10 Minimap and world map: in detail

### Making the map picture
The map is a top-down picture of the level, made from the terrain heightmap: height colours plus hill shading. Make it once, and again whenever the terrain changes. **Make from heightmap...** is in the Map group of a minimap or map element, and under Tools.
• **Heightmap:** the 16-bit .raw from Terrain > Export Heightmap. The sample count shows under it. • **Terrain size m:** the level's size (Terrain > Resize shows it). Guessed as one sample per metre. It also
sets the element's World size. • **Picture size:** 128 to 8192 pixels. 2048 is a 16 MB file; smaller is fine for a small level. • **Hill shading** and **Ground detail:** shadows on slopes, and a fine grain so flat pads don't look like a smooth smear. 0 turns each off. • **Draw water below the ocean level** and **Max / ocean m:** Max Height from Terrain > Resize and the level's Ocean height. A wrong Max Height gives wrong colours. • **Save as** a .dds under Assets (for example textures/hud/democastle_map.dds). **Make and use** writes it and puts it in Map picture.
