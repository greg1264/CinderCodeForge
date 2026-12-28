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

## 2.14 Starting the game on a menu: in detail
The choice lives in Assets/Libs/SimpleUI/runtime_menus.xml. The Game start dialog writes it; you never open it. With no file the game does what it always did: it loads the level mainmenu.

### Two ways to start

| Mode | What happens | Good for |
| --- | --- | --- |
| **Load a level** | The game loads Level (empty = mainmenu). That level's menu entity and its graph run the menu, so every button and every graph works. | Menus that need graphs: new game, saves, character select. |
| **Start menu with no level** | The game shows Start menu at once, with no level and no entity. Only built-in button actions work. If the menu can't open, Level is loaded instead. | A fast start and a plain front menu. |


### The Game start dialog

| Field | What it does |
| --- | --- |
| **Load a level / Start menu with no** **level** | The two modes on the page before. |
| **Level** | The level to load. The list shows the levels in Assets/Levels; you can also type a name. In no level mode it is only loaded when the start menu can't open. |
| **Start menu** | The .menu.xml to show, as a game path. Browse..., or **Use the menu open in this** **tab**. |
| **Open it in the Menu tab** | Opens that layout in the Menu tab to fix it. Asks to save the settings first. |
| **Atlas** | The atlas XML. Empty = the layout's own atlas. |
| **Check** | Every button on the pages the player can reach that won't work with no level (table below). "All good" means nothing to fix. |
| **Save / Close** | Writes the settings file. Close asks first when something changed. |


### Button actions with no level

| Action | With no level |
| --- | --- |
| page:NAME, back | Work as usual. |
| command:map LEVEL s | Loads that level. The start menu closes while it loads. |
| quit | Quits the game. |
| close | Brings the start menu straight back: nothing is behind it. |
| newgame | Needs a loaded level. Use command:map NAME s instead. |
| none / signal, typing fields, maps | Nothing hears them, and a map has no level to show. |

From C++, IMenuListener hears the start menu's buttons too, with entity id 0.

### When it goes wrong

| Symptom | Cause and fix |
| --- | --- |
| Nothing changed | You ran Sandbox. Run the game exe. |
| The level loads instead of the menu | The start menu file is missing or empty; the log says why. Check Start menu in the dialog. |
| Plain boxes instead of art | No atlas: Atlas is empty and the layout names none. Pick the atlas. |
| A level fails to load | The start menu comes back, so the player can pick again. |


## 2.14 Starting the game on a menu: level graph
1. **Game Events::Level Loaded** (and **Start**) into a **Switch [String]** on Level Name.
2. Case **mainmenu**: set the Simple UI Menu layout file, then **Show Menu**.
3. Default: **Log** the name, then **Hide Menu**.


> **Engine Change**
> The Set [Simple UI Menu.Layout File] node comes from engine change 3.17 (Set on component properties). A stock-engine project doesn't have it (Section 11).


