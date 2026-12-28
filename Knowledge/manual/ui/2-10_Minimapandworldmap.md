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

## 2.10 Minimap and world map: in detail

### Making the map picture
The map is a top-down picture of the level, made from the terrain heightmap: height colours plus hill shading. Make it once, and again whenever the terrain changes. **Make from heightmap...** is in the Map group of a minimap or map element, and under Tools.
• **Heightmap:** the 16-bit .raw from Terrain > Export Heightmap. The sample count shows under it. • **Terrain size m:** the level's size (Terrain > Resize shows it). Guessed as one sample per metre. It also
sets the element's World size. • **Picture size:** 128 to 8192 pixels. 2048 is a 16 MB file; smaller is fine for a small level. • **Hill shading** and **Ground detail:** shadows on slopes, and a fine grain so flat pads don't look like a smooth smear. 0 turns each off. • **Draw water below the ocean level** and **Max / ocean m:** Max Height from Terrain > Resize and the level's Ocean height. A wrong Max Height gives wrong colours. • **Save as** a .dds under Assets (for example textures/hud/democastle_map.dds). **Make and use** writes it and puts it in Map picture.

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


## 2.10 Minimap and world map: in detail

| Setting | What it does |
| --- | --- |
| Picture turn / Mirror | Only if blips land in the wrong place: turn or mirror the picture until they match. The layout reloads live. |
| World corner | The south-west corner of what the picture covers, in metres. 0, 0 for a whole-terrain picture. |
| World size m | How many metres the picture covers. Whole terrain uses the level's size in game. Make from heightmap sets it for you. |


### While playing
• On foot the map turns with the camera. In a car or plane it turns with the vehicle instead, smoothed a little
so it doesn't sway. • Some blips are hidden on purpose: the player himself, the vehicle he is driving, and anything attached to him (his weapons, for example). • The map, ring, blips and arrow draw in that order, so blips are always on top of the picture.

## 2.10 Minimap and world map: in detail

### The menu map
• Make a page (for example **map**), then **Add map**. A map element has the same Map group as the HUD
minimap, but starts square, whole map, north up and not following the player. • Open it with a button whose action is **page:map**. **Back** returns to the page before. • The menu uses its own atlas: pick **map_arrow** as Arrow sprite only after it is in that atlas.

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


### When it goes wrong

| Symptom | Cause and fix |
| --- | --- |
| Blips or arrow are plain squares | The sprite is not in that layout's atlas. Add map_arrow, blip and blip_diamond to it in the Atlas Editor, then restart Sandbox. |
| Map is black or missing | Map picture is a .png, or the .dds failed to load. A picture that failed stays failed until Sandbox restarts. |
| Re-made picture looks the same | Same file name: the old one is still loaded. Restart Sandbox. |
| Stripes, map slides off its picture | The centre is off the picture. Editor.log shows [Minimap] centre is off the picture. Check World corner and World size m. |
| Blips in the wrong place | Change Picture turn or Mirror until they match the ground. |
| Colours all one shade | Max height doesn't match Terrain > Resize. Make the picture again. |
| Screen jerks when turning | Not the minimap. Dense trees and grass need Auto Merged; save and reload the level. |


## 2.10 Minimap and world map: one map per level
Each level can show its own map picture over its own area. **Set Level Map** swaps both for every HUD minimap and every menu Map while that level runs. Shape, range, rotation and frame stay the layout's.

### Steps

| Step | Do this |
| --- | --- |
| 1 | In the level: Terrain > Export Heightmap, 16-bit .raw. |
| 2 | SimpleUI: HUD tab **Make from heightmap...**, or Menu tab **Tools > Map from heightmap...**. Give **Save as** a name for this level, e.g. Textures/HUD/forest_map.dds, then **Make and use**. |
| 3 | Give the level something that runs once at its start: a small Schematyc entity placed only in this level, or the level's own Flow Graph. |
| 4 | On that start: **Set Level Map** (global group **Maps**). Picture = the .dds game path. A picture of the whole terrain: World X 0, World Y 0, World Size 0. |
| 5 | Play. The log says [Minimap] Set Level Map in '<level>': picture ..., area .... |


### Nodes (global group Maps)

| Node and pins | What it does |
| --- | --- |
| **Set Level Map** ['m', 'In: Picture, World X, World Y, World Size. Out: Found'] | This level's picture for every minimap and menu Map. Empty Picture keeps the layout's. World X / Y = south-west corner of the area it covers; World Size 0 = the whole terrain. Found is false when the file is missing. |
| **Clear Level Map** | Back to the layout's picture and area. |
| **Get Level Map** ['m', 'Out: Active, Picture, World X, World Y, World Size'] | The values in use. Active is false while the layout's picture shows. |

It ends by itself when game mode ends or the level unloads, so the next level starts clean. Flow Graph: **SimpleUI:LevelMap** (Set, Clear, Get). C++: Nodes::Maps::SetLevelMap, ClearLevelMap, GetLevelMap.

> **Common Mistake**
> Putting Set Level Map in the player's graph. The player is the same entity class in every level, so every level would get one picture. Use something that only this level has.


## 2.10 Minimap and world map: in game
Both use the same level picture (Map from heightmap, chapter 2.16) and the same Minimap Marker blips.

