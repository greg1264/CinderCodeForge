# 2.7 The Atlas Editor
tags: the, atlas, editor, ui, svfire, manual, cryengine
about: Name the pictures in an atlas image so menus and the HUD can use them.
status: reference (svfire manual v48)
---

# 2.7 The Atlas Editor
Name the pictures in an atlas image so menus and the HUD can use them.

> **Quick start**
> 1. **File > New atlas from image** (Ctrl+N). Answer Yes to find the pieces of art.
> 2. Click each sprite and give it a **Name**, like **button** or **panel**.
> 3. Set margins on anything that stretches. **Pill margins** for round bars.
> 4. For buttons, click **State sprites** and move each onto its own art.
> 5. Press **F7** to check, then Save (Ctrl+S).


> **Tip**
> **Stretch preview** shows the sprite stretched the way the game draws it, before you save.


> **Common Mistake**
> A state sprite left on the same pixels as the normal one looks identical in game. Move it.


### It works if…

**It works if…**
- F7 finds no problems.
- Corners stay sharp when a panel is stretched.

*Every setting and node is on the next pages: "2.7 The Atlas Editor: in detail".*

## 2.7 The Atlas Editor: in detail
The Atlas Editor makes and edits atlas XML files: the list of named rectangles the game looks up in a texture. Open it from SimpleUI's **Atlas** tab, from the HUD tab's **Tools > Edit this HUD's atlas** (Ctrl+E), or from the Menu tab's **Atlas > Edit this atlas**.

### Starting an atlas

| Step | Do this |
| --- | --- |
| 1 | **File > New atlas from image** (Ctrl+N) and pick the picture. Answer **Yes** when asked to find the separate pieces of art, and a sprite is made for each one. Or **File > Open atlas XML** (Ctrl+O) for an existing atlas; its .dds opens directly, or a .png / .tif next to it. |
| 2 | Click each sprite in the list and give it the **Name** the HUD or menu will ask for (for example **button**, **panel**). |
| 3 | Adjust rectangles on the canvas, then set margins on anything that stretches (see below). |
| 4 | For button art, add the state sprites (see below). |
| 5 | Press **F7** to check for problems, then **File > Save** (Ctrl+S). |


### Working on the canvas

| To | Do this |
| --- | --- |
| Make a new sprite | Drag on an empty part of the image. |
| Select | Click a sprite, or pick it in the Sprites list. |
| Move | Drag inside the sprite. Arrow keys nudge 1 px (Shift = 10 px). |
| Resize | Drag an edge or corner. **Ctrl+arrow** keys grow or shrink it from the right and bottom. |
| Set a margin | Drag a pink guide, or **Shift+drag** an edge to pull a guide out. |
| Delete | **Delete** key or **Delete sprite** under the list; the art stays (see Pack). |
| Zoom | **-** / **+**, the zoom box (1/8x to 32x), **Fit**, or Ctrl+mouse wheel. The plain wheel scrolls. |
| Find the selected sprite | **Go to sprite** scrolls it into view. |
| Show or hide helpers | **All outlines** outlines every sprite; **Pixel grid** shows pixel lines when zoomed in. |


### Sprite group

| Field | Meaning |
| --- | --- |
| Name | The name menus and HUD elements ask for. Names must be unique. |
| X, Y / Width, height | The rectangle in image pixels. |
| Left, right / Top, bottom | Nine-slice margins in image pixels. These edges keep their size when the sprite is stretched, so corners and borders stay sharp. All zero means the whole picture stretches. |
| Margins scale with height (pills) | Margins grow with the drawn height instead of staying fixed. Use it for rounded bars and pill buttons so the ends stay round at any size. Leave it off for panels. |
| Trim to art | Shrinks the rectangle to the visible pixels inside it (Ctrl+T). |
| Clear margins | All margins to zero. |
| Quarter margins | Each margin a quarter of the sprite's size. A good start for panels and square buttons. |
| Pill margins | Left and right margins half the height, top and bottom zero, scaling on. For rounded bars and pill buttons. |


### Button state sprites
A menu button looks for three extra sprites named after its normal one: **NAME_hover**, **NAME_press** and **NAME_disabled**. Select the normal sprite (for example **button**) and click **State sprites**. The three are added, copied from the normal one and placed below it where there is room. Move each onto its own art.
A state sprite left on the same pixels as the normal one looks identical in game. Any state sprite that doesn't exist is not an error: the menu makes it by lightening, darkening or fading the normal sprite.

### Stretch preview and Atlas group

| Field | Meaning |
| --- | --- |
| Stretch preview | Draws the selected sprite at **Draw size** the way the game does, with the margin lines, so you can check the nine-slice before saving. |
| Draw size | The size to preview at. **Sprite's own size** uses the rectangle size; **Menu button size** uses 360 x 64. |
| Tint | Preview colour. White shows the art as painted. |
| Game texture | The **texture** path saved in the XML: the file the game loads, from the Assets folder, for example **textures/ui/ui_atlas.dds**. |
| Match the image's path | Fills Game texture from the PNG's location, with a .dds ending. |
| Art alpha > | How opaque a pixel must be to count as art for Find sprites and Trim to art. Default 8. |


### Menus and checks
- **File:** New atlas from image (Ctrl+N), New empty atlas, Open atlas XML (Ctrl+O), Save (Ctrl+S), Save As, Change preview image, Reload image (F5).
- **Sprite:** Add sprite (Ctrl+Shift+A), Duplicate sprite (Ctrl+D), Delete sprite (its art stays), Delete sprite and erase its art, Trim to art (Ctrl+T), Add button state sprites, and the three margin presets.
- **Pack:** Add image files as sprites (Ctrl+I), Copy sprites from another atlas, Make sprite (Ctrl+M), Model to sprite, Repack all sprites, Grow the image. These change the image: next pages.
- **Tools:** Find sprites in image (only adds art that isn't already covered), Sort by position, Check atlas (F7).
- **Toolbar:** Zoom (1/8x to 32x), Fit, Go to sprite, All outlines, Pixel grid, Find sprites, Trim to art, State sprites, Add images, Make sprite, Check.


### Saving
- Save writes the atlas XML. When the Pack tools changed pixels, it writes the game texture (.dds) first.
- Any open HUD or Menu preview that uses this atlas updates straight away.
- In game, restart Sandbox to see new or changed pixels: the game loads each atlas texture once per session.


### Checking
**F7** checks the texture, every sprite and the layouts that use the atlas (page "Check (F7)"). The basic checks it always makes:

| F7 reports | Why it matters |
| --- | --- |
| No texture path | The game won't know which image to load. |
| A sprite has no name | The game skips it. |
| Name used twice | The game keeps the last one. |
| Zero size | The game skips it. |
| Reaches outside the image | The sprite will show edge garbage or nothing. |
| Margins bigger than the sprite | Corners would overlap. |


## 2.7 The Atlas Editor: packing art
The **Pack** menu and the **Pack** group change the atlas image itself: they put new art in, move it or erase it. Everything else in the Atlas tab only names rectangles.

### Putting art in

| To | Do this |
| --- | --- |
| Pack picture files | **Pack > Add image files as sprites** (Ctrl+I), or **Add images** on the toolbar. Each file becomes a sprite named after the file. **Trim see-through edges** cuts empty borders first; leave it off for art centred in its picture, like crosshairs. |
| Copy from another atlas | **Pack > Copy sprites from another atlas**. Tick the sprites; their pixels go into free space here, with the same names and nine-slice margins. |
| Draw a ring, crosshair, button... | **Pack > Make sprite** (Ctrl+M). Page "Make sprite". |
| Turn a model into a sprite | **Pack > Model to sprite**. Page "Model to sprite". |


### Where new art goes
- Into free space: never over a sprite, and never over art that no sprite names yet.
- **Gap (pixels)**, default 2, keeps empty pixels around each new sprite, so stretching never picks up a neighbour's edge.
- Image full? It asks once, then grows to the next size. Sprites keep their place.
- A name already in the atlas asks: **Replace** (the name moves to the new art, so layouts using it get the new look) or **Keep both** (the new one gets _2).


### Tidying up

| Command | What it does |
| --- | --- |
| Repack all sprites... | Moves every sprite into a fresh image, packed tight, with the gap you pick and an optional power-of-two size. Names, margins and sizes stay, so layouts keep working. Art no sprite covers is dropped. Sprites that share pixels move together. |
| Grow the image... | A bigger image. Every sprite keeps its place. |
| Delete sprite and erase its art | Removes the sprite and clears its pixels, so the space is free again. If another sprite uses the same pixels, only the name goes. |
| Delete sprite (under the list) | Only the name and rectangle. The art stays in the image. |


### Which image it packs onto
Packing works on the game texture: the .dds in **Game texture**. If the picture shown (a .png or .tif) is not the same as that .dds, the first pack asks: **The game texture** or **The image shown**. Save writes the result into the .dds either way.

### Saving packed art
- Save writes the .dds first (B8G8R8A8, one mip: real alpha, no compression blur), then the XML. If the .dds can't be written, the XML is left as it was too.
- **Save also updates .tif/.png copies** (on): a .tif or .png with the texture's name next to the .dds is rewritten too; the old file is kept as .bak.
- Unsaved packed pixels survive closing the pane: the tab brings them back next time.
- Restart Sandbox to see the new pixels in game.


> **Common Mistake**
> Packing onto an old .png while the game reads a newer .dds. Answer **The game texture** unless you know the picture shown is the newer one.


## 2.7 The Atlas Editor: Check (F7)
**F7**, **Check** on the toolbar, or **Check (F7)** in the Pack group checks the texture, the sprites, and every HUD and menu layout in the project that uses this atlas. After a Save it runs by itself and only pops up when something is wrong.
Each line is a **Problem** (red: the game will draw it wrong), a **Warning** or a **Note**. Double-click a line about a sprite to select it. **Copy report** copies the list; **Check again** runs it again.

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


## 2.7 The Atlas Editor: Make sprite
**Pack > Make sprite** (Ctrl+M) draws clean UI shapes with real see-through edges, straight into the atlas: rings, crosshairs, arrows, buttons, panels, bars. Shapes are white by default, so the game can tint them (HUD colour, menu tint, marker colour).

### Start from

| Preset | Makes |
| --- | --- |
| Minimap ring 240 | minimap_ring: the HUD minimap's frame. |
| Map arrow 40, Blip 24, Blip diamond 24 | map_arrow, blip, blip_diamond: minimap and Minimap Marker art. |
| Crosshair 64, Crosshair circle 256 | crosshair, crosshair_circle (the scope ring). |
| Menu button, Pill button 256 x 64 | button, pill_button, with nine-slice margins. |
| Panel 128, Text field 128 x 48 | panel and field: they stretch. |
| Bar 128 x 16 | bar: white, tinted in game. |
| Soft glow 64, Fade 64 x 128 | glow (behind things) and fade (top to bottom). |
| White 8 x 8 | white: plain coloured boxes. |


### The settings

| Field | What it does |
| --- | --- |
| Shape | Circle, Ring, Box, Rounded box, Pill, Diamond, Arrow (up), Crosshair, Crosshair ring, Gradient. |
| Sprite name, Width, height | The name in the atlas and the size in pixels. |
| Fill, alpha / Fill colour | Filled on or off, its colour and opacity. |
| Fade to, Fade alpha, Top to bottom | Gradient: the end colour and direction. |
| Outline, alpha / Outline colour | Outline width (0 = none), opacity and colour. |
| Line width | Ring band; crosshair lines. |
| Corner radius | Rounded box and gradient corners. |
| Gap / tick | Crosshair: clear space around the centre. Crosshair ring: length of the four ticks. |
| Centre dot | A dot in the middle of a crosshair. |
| Soft edge px | Blurs the edge outwards: a glow on a circle, a soft shadow box. The shape shrinks to make room. |
| Set nine-slice margins | Boxes and pills get margins that keep corners crisp when stretched; pills scale with height. |
| Also make _hover, _press, _disabled | Lighter, darker and grey see-through copies with the same margins: menu button state art. |

**Add to atlas** packs it into free space, like Add image files (same-name question included). **Save as PNG...** writes a file instead.

> **Tip**
> White art can't get lighter, so a white button's _hover looks like the normal one. For white, tinted buttons the game's own hover tint is enough.


## 2.7 The Atlas Editor: Model to sprite
**Pack > Model to sprite** renders a model into sprites with real see-through edges: top-down RTS units, inventory and weapon icons. It uses the engine's own renderer, inside SimpleUI.

### Making one

| Step | Do this |
| --- | --- |
| 1 | **File**: pick a .cgf, .cga, .chr, .skin or .cdf under Assets. |
| 2 | **View**: pick a starting view (below). Drag in the live view to turn the camera; the wheel zooms. |
| 3 | Set the **Sprite** part: size, smoothing, framing and facings. |
| 4 | **Capture**. The sprites show under Captured. |
| 5 | **Add to atlas** (or **Save as PNG...**). Then Save the atlas. |


### Views

| View | For |
| --- | --- |
| Top-down, front faces up (RTS) | Units on a 2D map. |
| 3/4 RTS, seen from behind | Classic RTS units. |
| 3/4 front-left, 3/4 front-right | Inventory icons. |
| Left side, Right side | Weapon icons. |
| Like the Asset Browser | The same look as Sandbox's thumbnails. |


### Settings

| Field | What it does |
| --- | --- |
| Orbit, height | Orbit: 0 = in front of the model, 90 = its right side, 180 = behind. Height: 0 = level, 89.9 = straight down. |
| Lens, zoom | A small lens (10-20) looks flat, like a map. Zoom 1 = the whole model just fits. |
| Model turn | An extra turn of the model, clockwise seen from above. |
| Light angle | Side angle from the camera (negative = from the left) and height. It moves with the camera, so every facing is lit the same. |
| Light, ambient | Sun and fill strength. Default 1.00 and 0.50. |
| HDR lighting | Off is safest for clean edges. Model too dark or flat? Try it on. |
| Width, height | Sprite size in pixels. |
| Smoothing | 1x (fast) to 4x (smoothest): renders bigger and shrinks, for soft clean edges. |
| Framing | Keep the camera's framing: every unit at the same scale (RTS sets). Fill the sprite: trim, then enlarge (icons), with Fill padding. |
| Facings | 1, 4 (n, e, s, w) or 8 (n, ne, e ... nw). The model turns clockwise between shots; camera and light stay put. Names get _n, _e ... |


### How the edges come out see-through
Each sprite is rendered twice, on black and on white. Where both agree, the pixel is solid; the difference gives its alpha. If many pixels disagree (HDR auto exposure, an animated model), the status line warns: try HDR off.

> **Common Mistake**
> Expecting a pose. Characters render in their default pose; there is no animation pose yet.


> **Known Issue**
> With HDR lighting off, an assert about SHDF_ALLOWHDR can pop up. **Ignore** is safe: nothing breaks. A fix is on the list.


## 2.7 The Atlas Editor: project files and Pack tools
Click an atlas in **Project files** to open it. The sprite list on the right shows name, position, size and (9-slice) when the sprite has margins.

### Pack (changes the image)

| Button | What it does |
| --- | --- |
| **Add image files…** | Puts pictures into free space in the atlas as new sprites. |
| **Copy from atlas…** | Copies sprites (art and margins) from another atlas. |
| **Repack…** | Packs every sprite again. The only tool that moves sprites already placed. |
| **Grow image…** | Makes the atlas picture bigger, sprites stay where they are. |
| **Check (F7)** | The atlas check (chapter 2.17 shows one). |
| **Delete sprite + art** | Removes the name and erases its pixels. Refuses when another sprite overlaps. |


| Setting | What it does |
| --- | --- |
| **Art alpha >** | Pixels more opaque than this count as art for Find sprites and Trim. |
| **Gap (pixels)** | Space left between packed sprites. |


> **Tip**
> New art goes into free space. When the atlas is full the image grows (after asking). Save also writes the game's .dds when the Pack tools changed the pixels.


> **Common mistake**
> **Delete sprite** only removes the name: the art stays, because sprites can share pixels. Use **Delete sprite + art** to clear the space.


