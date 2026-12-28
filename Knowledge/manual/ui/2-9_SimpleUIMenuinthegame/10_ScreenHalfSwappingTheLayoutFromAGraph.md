# 2.9 Simple UI Menu in the game: Screen Half, Swapping the layout from a graph
tags: simple, menu, the, game, ui, svfire, manual, cryengine
about: - Auto (Owner's Half): a menu on Local Player 2's entity (or anything attached to it) uses the right half, one on Local Player's entity the left half.
status: reference (svfire manual v48)
---
### Screen Half
- **Auto (Owner's Half)**: a menu on Local Player 2's entity (or anything attached to it) uses the right half, one on Local Player's entity the left half. Anything else uses the whole screen.
- With split screen off, every setting uses the whole screen.
- A menu drawn on a Screen Kiosk always fills its mesh.
- Simple HUD has the same property (chapter 9.3).


> **Tip**
> Blur and Color Look only apply while the menu is open. Closing it puts the game's look back exactly as it was.


### Swapping the layout from a graph
The **Set [Simple UI Menu.Layout File]** node comes from the engine change in chapter 3.17 (Set on component properties). Connect **In** and give **Value** a .menu.xml path from the Assets folder. The new layout shows on the next frame. Like the other Set nodes, the change is undone when game mode ends.
From C++: **SetLayoutFile**, **SetBlurBackground**, **SetBlurAmount**, **SetColorLook**, **SetLookBrightness**, **SetLookContrast**, **SetLookSaturation**, **SetScreenHalf**, and a Get for each (chapter 3.26).
