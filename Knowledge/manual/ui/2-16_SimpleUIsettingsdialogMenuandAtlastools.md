# 2.16 SimpleUI: settings dialog, Menu and Atlas tools
tags: simpleui, settings, dialog, menu, and, atlas, tools, ui, svfire, manual, cryengine
about: Where the layout settings, the newer Menu tab buttons and the Atlas tab tools sit in the current SimpleUI pane.
status: reference (svfire manual v48)
---

# 2.16 SimpleUI: settings dialog, Menu and Atlas tools
Where the layout settings, the newer Menu tab buttons and the Atlas tab tools sit in the current SimpleUI pane.

### Layout settings dialog
The layout's settings are grouped in one dialog with three boxes.

| Box | What is in it |
| --- | --- |
| **Screen** | The screen size you design at (1920 x 1080) and the safe area. In game, sizes scale with the real screen height (chapter 2.3). |
| **Atlas** | The atlas the editor previews with. The game uses the component's own Atlas File instead. |
| **Editor view** | **Preview font** (editor only), **Safe area** (shows the dashed guide), **Snap to grid** and **Grid** (dragging snaps to the grid size in reference pixels). |

Nothing in Editor view changes the game: it only changes how the pane shows the layout.

### HUD element panel
Every element still has **Keep screen position**, **Anchor to nearest corner**, the colour copy button, **Shadow pass**, and on text elements **Reads bar**, the slot the text shows (chapters 2.3 and 2.4).

### Menu tab toolbar

| Button | Adds |
| --- | --- |
| **Add panel** | A box or picture: backgrounds, frames, a grid board. |
| **Add label** | Text that a graph can change by name. |
| **Add button** | A clickable button with an action. |
| **Add field** | A box the player types into. |
| **Add map** | The live map (chapters 2.10 and 2.12). |
| **Add video** | A video on the menu page (MPEG-1 .mpg, the same player as Screen Kiosk). |


### Atlas tab: Tools menu

| Tool | What it does |
| --- | --- |
| **Make sprite** | Draws clean UI shapes with real see-through edges: rings, crosshairs, buttons, blips, soft glow (chapter 2.7, Make sprite). |
| **Model to sprite** | Renders a .cgf or .chr model into sprites: top-down RTS units, icons (chapter 2.7, Model to sprite). |
| **Find sprites in image** | Adds a sprite around each piece of art that no sprite covers yet. |
| **Sort by position** | Orders the sprite list top to bottom, left to right. |
| **Check atlas (F7)** | Checks the XML, the game texture and every HUD and menu layout that uses the atlas (chapter 2.7, Check). |


> **Common mistake**
> Atlas edits don't show in game. The game reads each atlas once per Sandbox session: restart Sandbox after saving the atlas.


## 2.16 SimpleUI: Tools menu and the Image Editor

### Image Editor and Atlas Image Editor
Both open one extra tab (Image) that you can close with its x. **Image Editor** edits any picture (.tif, .png, .dds). **Atlas Image Editor**: pick an atlas, then a sprite (or the whole atlas picture).

| Group | Tools |
| --- | --- |
| Paint | Brush, Eraser, Alpha brush, Fill, Pick colour, Crop box. Ctrl+wheel zooms, pixel grid from 8x. |
| Image | Resize, Crop to box, Trim to art, Flip, Rotate 90 / -90 / 180. |
| Adjust | Brightness, contrast, hue, saturation, tint. Live preview; Apply = one undo step. |
| Alpha | Colour to see-through, Make all opaque, Invert alpha. |
| Undo | Ctrl+Z / Ctrl+Y, up to 40 steps. |

Atlas mode: **Put back into atlas**, or **Put back + save atlas** (Ctrl+S). Same size = same spot; another size moves the sprite to free space.

> **Common mistake**
> The Image tab has no crash recovery. Save your picture before closing Sandbox.


