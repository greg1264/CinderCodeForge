# 2.14 Starting the game on a menu
tags: starting, the, game, menu, ui, svfire, manual, cryengine
about: The game exe can open straight onto your start menu with no level loaded, or load a menu level as before. You pick which in SimpleUI; there 
status: reference (svfire manual v48)
---
# 2.14 Starting the game on a menu
The game exe can open straight onto your start menu with no level loaded, or load a menu level as before. You pick which in SimpleUI; there is no file to edit.

> **Quick start**
> 1. SimpleUI, **Menu** tab: open your start menu (e.g. main_menu.menu.xml).
> 2. **Tools > Game start (start menu, no level)...**
> 3. Pick **Start menu with no level**, then **Use the menu open in this tab**.
> 4. Read the **Check** list. Give one button the action **command:map LEVEL s** and one the action **quit**.
> 5. **Save**. Run the game exe, not Sandbox.


> **Tip**
> Sandbox always has a level open, so it ignores this setting. Test it in the game exe.


> **Common Mistake**
> A button that only sends a signal does nothing with no level: there is no entity and no graph to hear it. Use built-in actions (page:, back, command:, quit), or pick **Load a level**.


### It works if…

**It works if…**
- The start menu shows with no level behind it.
- The log says [Runtime Menu] start menu open with no level.
- The command:map button loads the level and the start menu goes away.

*Every setting and step is on the next pages: "2.14 Starting the game on a menu: in detail".*
