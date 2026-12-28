# 5.7 Simple Texture: making a texture: The checker
tags: simple, texture, making, tools, svfire, manual, cryengine
about: For photos it checks size, squareness, upscaling, JPEG blocks, transparency, a normal map imported by mistake, clipped blacks and whites, low contrast, uneven l
status: reference (svfire manual v48)
---
### The checker
For photos it checks size, squareness, upscaling, JPEG blocks, transparency, a normal map imported by mistake, clipped blacks and whites, low contrast, uneven lighting and edges that will not tile. For the result it checks colour that is too dark or too bright for engine lighting, normals too strong or too flat, gloss extremes, seams, the size against the pixels per metre you picked, and name and folder problems. The judgements about lighting and seams are measured from the pixels and can be wrong, so they are only ever warnings.
**Save settings...** writes a readable **.texgen.json** with every slider, so a texture can be regenerated or tweaked later; **Load settings...** brings it back.
