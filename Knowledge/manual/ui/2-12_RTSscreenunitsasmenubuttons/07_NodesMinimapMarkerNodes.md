# 2.12 RTS screen: units as menu buttons: Nodes, Minimap Marker nodes
tags: rts, screen, units, menu, buttons, ui, svfire, manual, cryengine
about: Marker changes made while playing are undone when game mode ends.
status: reference (svfire manual v48)
---
### Nodes

| Node | What it does |
| --- | --- |
| **Send Signal By Name To Map Selection** | Sends a named signal (chapter 4.4) to every selected entity: one order to the whole group. |
| **Set / Get Menu Map Center** | Moves the map's view, or reads where it looks. |
| **Get Menu Map Cursor** | The world point under the mouse. |
| **Set / Get Menu Map Range** | The map's zoom in metres (chapter 2.10). |


### Minimap Marker nodes

| Node and pins | What it does |
| --- | --- |
| **Set Marker Enabled** ['m', 'Enabled'] | Shows or hides this entity's blip. |
| **Set / Get Marker Sprite** ['m', 'Sprite'] | The blip art. A name the map's own atlas doesn't have comes from another loaded atlas, usually the HUD's. |
| **Set Marker Color** ['m', 'R, G, B, A'] | Tints the blip. 0 to 1, or 0 to 255 when any value is over 1, so 1, 1, 1, 255 is black: use 1, 1, 1, 1 for white. |
| **Set Marker Selectable** ['m', 'Selectable'] | Lets the marker join map selections, or keeps it out. |

Marker changes made while playing are undone when game mode ends.
