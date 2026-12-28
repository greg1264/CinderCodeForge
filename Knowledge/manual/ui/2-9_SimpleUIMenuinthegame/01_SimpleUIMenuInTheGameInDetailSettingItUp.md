# 2.9 Simple UI Menu in the game: Simple UI Menu in the game: in detail, Setting it up
tags: simple, menu, the, game, ui, svfire, manual, cryengine
about: Simple UI Menu (Sandbox category UI Utilities) draws a layout from the Menu Editor using its own atlas.
status: reference (svfire manual v48)
---
## 2.9 Simple UI Menu in the game: in detail
**Simple UI Menu** (Sandbox category UI Utilities) draws a layout from the Menu Editor using its own atlas. It opens and closes on a key by itself, so a menu needs no graph nodes unless a button does something custom.

### Setting it up

| Step | Do this |
| --- | --- |
| 1 | Save the menu layout and the atlas XML in the Assets folder, and import the atlas PNG in Sandbox to make the .dds (chapter 2.2). |
| 2 | In the Menu Editor, **File > Copy game paths**. |
| 3 | In Sandbox, add **Simple UI Menu** to an entity and paste the two paths into **Layout File** and **Atlas File**. |
| 4 | Enter game mode and press **Tab**. |

Don't leave the old **Simple UI Button** and an Input component toggling on Tab on the same entity, or Tab opens two menus.
