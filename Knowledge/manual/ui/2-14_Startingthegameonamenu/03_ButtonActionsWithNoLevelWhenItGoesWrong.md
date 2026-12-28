# 2.14 Starting the game on a menu: Button actions with no level, When it goes wrong
tags: starting, the, game, menu, ui, svfire, manual, cryengine
about: From C++, IMenuListener hears the start menu's buttons too, with entity id 0.
status: reference (svfire manual v48)
---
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
