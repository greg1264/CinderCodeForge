# 2.7 The Atlas Editor: What it looks at
tags: the, atlas, editor, ui, svfire, manual, cryengine
about: What it looks at: Finds, Game texture missing, No alpha, or BC1 compression, Texture size differs, Picture shown differs, .tif newer than the .dds, Empty sprite
status: reference (svfire manual v48)
---
### What it looks at

| Finds | What it means |
| --- | --- |
| Game texture missing | Problem: nothing from this atlas shows in game. Save writes it when packed pixels are waiting. |
| No alpha, or BC1 compression | Every sprite a solid box, or soft edges gone jagged. Saving from here writes B8G8R8A8. |
| Texture size differs | The .dds isn't the size the sprites were placed on. |
| Picture shown differs | The preview isn't what the game draws. |
| .tif newer than the .dds | If Sandbox rebuilds the .dds from it, packed art is lost. |
| Empty sprite | A sprite over fully see-through pixels draws nothing. |
| Overlapping, or inside | Each shows a piece of the other. |
| Touching, no gap | Stretched, a thin line of the neighbour can show. |
| Layout asks for a missing name | Problem: the game draws a plain square. The line names the layout and element. |
| Atlas image is a thumbnail | A layout's Atlas image points at Sandbox's .thmb.png, which isn't remade: the preview shows old art. |
| Not used | Note: sprites no layout asks for. Minimap Marker sprites and names set from graphs or code aren't checked. |


> **Tip**
> Menus: in game the Simple UI Menu component's own Atlas File decides. F7 checks the layouts that point at this atlas in the editor.
