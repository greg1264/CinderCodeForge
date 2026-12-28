# 2.2 The three files and where they go
tags: the, three, files, and, where, they, ui, svfire, manual, cryengine
about: Put the layout, the atlas and its image where the game finds them.
status: reference (svfire manual v48)
---

# 2.2 The three files and where they go
Put the layout, the atlas and its image where the game finds them.

> **Quick start**
> 1. Keep all three in **Assets\textures\hud\**.
> 2. Make or edit **hud_atlas.png**.
> 3. Import it in Sandbox's Asset Browser. That makes **hud_atlas.dds**.
> 4. Check **hud_atlas.xml** says texture="**textures/hud/hud_atlas.dds**".
> 5. Set Simple HUD's **Atlas File** to **textures/hud/hud_atlas.xml**.


> **Tip**
> Game paths start at the Assets folder and use forward slashes: **textures/hud/hud.hud.xml**.


> **Common Mistake**
> Changed the PNG but the game shows the old art? Re-import it in Sandbox. The game only reads the .dds.


### It works if…

**It works if…**
- Bars draw with rounded tracks, not plain rectangles.
- No **[UI Sprite]** warnings in the console.

*Every setting and node is on the next pages: "2.2 The three files and where they go: in detail".*

## 2.2 The three files and where they go: in detail
All three files live together in the project's assets folder:

```cpp
svfire\Assets\textures\hud\
```

| File | What it is | Who reads it |
| --- | --- | --- |
| hud.hud.xml | The layout: every element's position, anchor, colour, font size, source and slot number. Made by SimpleUI. | **Apply HUD Layout** node, and SimpleUI. |
| hud_atlas.xml | The sprite atlas definition: a name and a pixel rectangle for each sprite in the image, plus nine-slice margins. Made or edited with the Atlas Editor (chapter 2.7). | Simple HUD's **Atlas File** property, and SimpleUI for the preview. |
| hud_atlas.png / .dds | The sprite image itself. The art is white so the colour you pick becomes the exact tint. You make the PNG; importing it in Sandbox makes the DDS. | The engine loads the .dds named in the atlas's **texture** attribute. SimpleUI previews the PNG. |


### Path rules
Inside the engine (Schematyc properties and node inputs), paths are relative to the Assets folder and use forward slashes:

```cpp
Apply HUD Layout > Layout File:   textures/hud/hud.hud.xml
Simple HUD > Atlas File:          textures/hud/hud_atlas.xml
hud_atlas.xml > texture=          textures/hud/hud_atlas.dds
```
SimpleUI's own **Atlas XML** and **Atlas image** fields (Layout group) store full Windows paths. Those are used only for the editor preview; the game ignores them.
The Simple HUD component's Atlas File defaults to **Textures/UI/ui_atlas.xml**. Change it to **textures/hud/hud_atlas.xml**. If the atlas can't be found the HUD still works, but bars draw as plain rectangles. Each component keeps its own atlas, so the HUD and a Simple UI Menu can use different atlas files at the same time.

### Importing the atlas image
The engine can't use the PNG directly. Import **hud_atlas.png** in Sandbox (Asset Browser, into textures/hud) and it creates **hud_atlas.dds**. Re-import whenever you change the PNG, or the game keeps drawing the old art.
Order that works: 1) make or edit hud_atlas.png, 2) import it in Sandbox to make the .dds, 3) make sure hud_atlas.xml says **texture="textures/hud/hud_atlas.dds"**, 4) point Simple HUD's Atlas File at **textures/hud/hud_atlas.xml**.

### Sprites in the atlas

| Sprite name | Used for |
| --- | --- |
| bar_bg | Rounded bar track. Its caps scale with the bar height, so it stays round at any size. |
| bar_bg_tall | Chunkier track, used automatically on bars taller than 64 px. |
| bar_glow | Soft halo drawn behind a bar's fill (strength set by **Bar Glow**). |
| panel | Nine-slice panel for backgrounds. |
| white | Plain 8x8 white square. |
| To add sprites or change their rectangles and margins, use the Atlas Editor (chapter 2.7) rather than editing the XML by hand. |  |
| **Sprite elements draw in game**: with Simple HUD's Atlas File, not SimpleUI's Atlas XML. Empty Sprite draws a plain box, none draws nothing. Set HUD Sprite swaps one in play. |  |


