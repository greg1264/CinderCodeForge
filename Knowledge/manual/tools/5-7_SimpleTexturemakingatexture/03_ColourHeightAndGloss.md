# 5.7 Simple Texture: making a texture: Colour, height and gloss
tags: simple, texture, making, tools, svfire, manual, cryengine
about: Colour, height and gloss: Setting, Brightness, Contrast, Saturation, Height blur, Invert height, Normal strength, Flip green channel, Gloss base, Gloss variation
status: reference (svfire manual v48)
---
### Colour, height and gloss

| Setting | What it does |
| --- | --- |
| Brightness, Contrast, Saturation | Colour corrections. 0 is unchanged. |
| Height blur | Softens bumps. The height map comes from brightness; normals and gloss come from the height. |
| Invert height | Dark areas become raised instead of sunk. |
| Normal strength | How deep the bumps look. |
| Flip green channel | Only if bumps look lit from the wrong side in game. CRYENGINE expects DirectX-style normals, which is the default. |
| Gloss base, Gloss variation | How shiny the surface is, and how much raised areas differ from low ones. White is shiny. |
| Low areas shinier | Puddles and polished dips: the low areas get the shine instead. |
