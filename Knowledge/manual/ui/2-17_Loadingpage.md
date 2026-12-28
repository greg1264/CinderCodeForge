# 2.17 Loading page
tags: loading, page, ui, svfire, manual, cryengine
about: A loading screen made in SimpleUI: pick any menu page as the loading page and give one element the Progress role. It shows while a level loa
status: reference (svfire manual v48)
---

# 2.17 Loading page
A loading screen made in SimpleUI: pick any menu page as the loading page and give one element the Progress role. It shows while a level loads.

> **Quick start**
> 1. Menu tab, open the start-menu layout (the one in Game start).
> 2. Add a page, e.g. loadingtomain: a picture panel, a logo panel, a bar panel.
> 3. Page bar: **Set as loading**. The page list shows (loading).
> 4. Select the bar, side bar **Loading screen**: Loading role = Progress. Pick Track sprite, Fill sprite and colour.
> 5. F7 (Check). Save the layout and the atlas. Load a level.


> **Tip**
> Layout settings > Screen > Loading page does the same as Set as loading, and lets you pick (none).


> **Common mistake**
> Only a plain orange bar while loading (next page): no loading page is set, so the built-in bar shows. Set a page as loading.


### It works if…

**It works if…**
- Loading a level shows your page, not the plain bar.
- The bar fills from 0 to full while the level loads.
- F7 shows no loading page problems.

*Roles, sprites and checks are on the next page: "2.17 Loading page: in detail".*

## 2.17 Loading page: in detail

| Loading role | What it does |
| --- | --- |
| **None** | Drawn as normal. |
| **Progress** | The bar. Track sprite (empty = its own sprite), Fill sprite (empty = plain colour), Fill colour/alpha (default orange 242,153,26), Fill grows right/left/up/down. |
| **Level** | Shows the level's name. |
| **Tip** | Saved, not drawn yet: shows its own text. |

The game reads the loading page from the start-menu layout set in Game start (runtime_menus.xml), with that layout's atlas. No buttons, input or graphs run while it shows.

## 2.17 Loading page: missing art
Fix: add the art to the atlas under the name the panel asks for, or pick another sprite in the panel.

> **Engine Change**
> On the SE source engine the engine draws the page itself in loading mode. On a stock engine the game starts SimpleUILoader.exe, which draws the same page over the game window (chapter 11.5).


