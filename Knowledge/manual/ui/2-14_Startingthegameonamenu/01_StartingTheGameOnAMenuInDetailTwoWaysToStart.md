# 2.14 Starting the game on a menu: Starting the game on a menu: in detail, Two ways to start
tags: starting, the, game, menu, ui, svfire, manual, cryengine
about: The choice lives in Assets/Libs/SimpleUI/runtime_menus.xml.
status: reference (svfire manual v48)
---
## 2.14 Starting the game on a menu: in detail
The choice lives in Assets/Libs/SimpleUI/runtime_menus.xml. The Game start dialog writes it; you never open it. With no file the game does what it always did: it loads the level mainmenu.

### Two ways to start

| Mode | What happens | Good for |
| --- | --- | --- |
| **Load a level** | The game loads Level (empty = mainmenu). That level's menu entity and its graph run the menu, so every button and every graph works. | Menus that need graphs: new game, saves, character select. |
| **Start menu with no level** | The game shows Start menu at once, with no level and no entity. Only built-in button actions work. If the menu can't open, Level is loaded instead. | A fast start and a plain front menu. |
