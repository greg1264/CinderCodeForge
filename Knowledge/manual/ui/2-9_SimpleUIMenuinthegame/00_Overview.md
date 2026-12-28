# 2.9 Simple UI Menu in the game
tags: simple, menu, the, game, ui, svfire, manual, cryengine
about: Show your menu in game, and react to its buttons.
status: reference (svfire manual v48)
---
# 2.9 Simple UI Menu in the game
Show your menu in game, and react to its buttons.

> **Quick start**
> 1. Save the layout and the atlas in Assets. Import the atlas PNG in Sandbox.
> 2. Menu Editor: **File > Copy game paths**.
> 3. Add **Simple UI Menu** to an entity. Paste into **Layout File** and **Atlas File**.
> 4. Enter game mode and press **Tab**.
> 5. Custom button: action **none**, then use **Menu Button Clicked** in the graph.


> **Tip**
> **Block Player Input** stops the player walking behind the menu. Put **vehiclebindings** in Second Input Action Map so the car stops too.


> **Common Mistake**
> Tab opens two menus? The old Simple UI Button and an Input component are still on that entity. Remove them.


### It works if…

**It works if…**
- Tab opens and closes the menu.
- Arrow keys and Enter work. Backspace goes back.
- The player can't move while it is open.

*Every setting and node is on the next pages: "2.9 Simple UI Menu in the game: in detail".*
