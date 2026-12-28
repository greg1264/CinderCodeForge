# 2.3 The SimpleUI pane
tags: the, simpleui, pane, ui, svfire, manual, cryengine
about: Find your way around the HUD, menu and atlas editor inside Sandbox.
status: reference (svfire manual v48)
---

# 2.3 The SimpleUI pane
Find your way around the HUD, menu and atlas editor inside Sandbox.

> **Quick start**
> 1. **Tools > SimpleUI**, then double-click your **.hud.xml** under Project files.
> 2. Add elements from the toolbar: **Add text**, **Add bar**, **Add sprite**.
> 3. Drag on the canvas to move. Arrow keys nudge (Shift = 10 px).
> 4. Pick the **Anchor**: the corner or edge the element stays pinned to.
> 5. Save (Ctrl+S). A * in the tab title means unsaved.


> **Tip**
> **Stay in game mode** while you edit: each save shows in the game within half a second.


> **Common Mistake**
> Changing the Anchor moves the element unless **Keep screen position** is ticked.


### It works if…

**It works if…**
- The element sits where you put it at any screen size.
- The tab title has no *.

*Every setting and node is on the next pages: "2.3 The SimpleUI pane: in detail".*

## 2.3 The SimpleUI pane: in detail
• **Project files:** every HUD layout, menu and atlas under the project's Assets. Double-click to open it in its
tab. **Refresh** looks again. • **Tabs:** HUD, Menu and Atlas, one file each. A * after the file name means unsaved. • **Toolbar:** Add text, bar, sprite or minimap, Load backdrop, Menu Editor, Atlas Editor, Preview on. • **File menu:** New (Ctrl+N), Open (Ctrl+O), Save (Ctrl+S), Save As. Dialogs start in the project's Assets. • **View menu:** Load / Clear backdrop, Load sprite atlas, Reload atlas (F5). • **Tools menu:** Menu Editor (Ctrl+M) and Atlas Editor (Ctrl+Shift+E) switch tabs. Edit this HUD's atlas (Ctrl+E) opens it in the Atlas tab; when that tab saves, the HUD preview reloads the atlas by itself. • **Canvas:** drag to move an element; arrow keys nudge it (Shift = 10 px). The dashed rectangle is the safe area. • **Element list:** click to select. Under it: **Duplicate element**, **Delete element**, **Up / Down** (draw order). • **Shortcuts** work while the tab has the focus, ahead of Sandbox's own. Closing the pane keeps unsaved work for next time.

### Layout group
**Ref width / Ref height** are the screen size you design at (1920 x 1080). In game, sizes scale with the real screen height, and each element stays pinned to its anchor corner. **Safe inset** sets the dashed guide. **Snap to** **grid** and **Grid** control snapping. **Preview font** only changes the editor preview.

### Element group (all types)

| Field | Meaning |
| --- | --- |
| Name | Shown in the list. For a bar, it is also the bar's label in game. |
| Anchor | Which screen corner, edge or centre the element is pinned to. |
| Keep screen position | When ticked, changing the anchor rewrites the offset so the element stays put. |
| Anchor to nearest corner | Picks the closest of the nine anchors in one click. |
| Offset X / Y | Distance from the anchor, in reference pixels. |
| Visible | Starting visibility from the layout. |
| Colour / Alpha | Main colour and opacity. The copy button copies the float values. |
| Shadow pass / px / a | Drop shadow on or off, its distance and its opacity. |


## 2.3 The SimpleUI pane: live editing
• Open **Tools > SimpleUI** and drag its tab out to float it, or dock it beside the viewport. • Enter game mode (Ctrl+G) and open the menu. Edit in SimpleUI and press **Ctrl+S**. • Within half a second the game reads the file again. An open menu stays on its page; a HUD keeps its
numbers. • Click back in the viewport to play on. Keys go to whichever pane has the focus.

### What needs what

| Change | What to do |
| --- | --- |
| Position, size, anchor, colour, text, font size, visibility | Save. Shows straight away. |
| New elements, buttons, fields and pages | Save. Shows straight away. |
| Button actions close, back, page:NAME, command:... | Save. Shows straight away. |
| New or changed art in the atlas image | Save it in the Atlas tab (writes the .dds), restart Sandbox. |
| A new signal by name, for example levels for the new button's graph to send | **Signal Map > New signal**, close Sandbox, rebuild Game.dll, open Sandbox again (chapter 5.12). |


> **Common Mistake**
> The button is live, the signal it sends is not. Signals by name are compiled into Game.dll.


## 2.3 The SimpleUI pane: other screen sizes
The game scales a layout by screen height and keeps every element on its anchor's edge. A wide screen spreads the elements out; 4:3 squeezes them in. **Preview on** (HUD and Menu toolbars) shows the layout on another screen shape before you play.

### The choices

| Preview on | Shows |
| --- | --- |
| As designed | The layout's own Ref width x Ref height. The normal view. |
| 16:9, 16:10 | 1920 x 1080 and 1920 x 1200. |
| 21:9, 32:9 | 2560 x 1080, 3440 x 1440 and 3840 x 1080: wide and super-wide. |
| 4:3, 5:4 | 1600 x 1200 and 1280 x 1024: old and square-ish screens. |
| Custom... | Any width and height. The list remembers it. |


### What the canvas shows
- The layout spread over Ref height x screen width / screen height layout pixels: exactly what the game does.
- A dashed outline of the design size, or the note **Narrower than the 1920 x 1080 design**.
- A red box on any element poking off the screen; an edge marker with its name when it is fully off. The status line lists them.
- You can still drag and edit. Offsets are the same on every screen, so a fix made in one preview holds in all of them.
- Falls off on 4:3? Select it and use **Anchor to nearest corner**: it is pinned to the edge it sits near.


## 2.3 The SimpleUI pane: project files
The SimpleUI pane now finds the layout files for you. Refresh scans the project's Assets folder and fills three lists: every HUD layout, every menu layout and every atlas in the project.

| Control | What it does |
| --- | --- |
| **HUD** list | Opens that HUD layout in the HUD tab. |
| **Menu** list | Opens that menu layout in the Menu tab. |
| **Atlas** list | Opens that atlas in the Atlas tab. |
| **Refresh** | Scans the Assets folder again. Use it after you add or rename files outside SimpleUI. |

In the newest builds the three lists sit in the top row, next to the HUD, Menu and Atlas tabs, and the left panel is gone. The lists always follow the file each tab has open.

> **Tip**
> A tab with unsaved work asks first before a list opens another file in it.


