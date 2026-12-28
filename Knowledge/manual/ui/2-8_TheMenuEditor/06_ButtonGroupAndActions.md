# 2.8 The Menu Editor: Button group and actions
tags: the, menu, editor, ui, svfire, manual, cryengine
about: Button group and actions: Field, Enabled, Action, Build, Set, Add after, Up / Down, Left / Right
status: reference (svfire manual v48)
---
### Button group and actions

| Field | Meaning |
| --- | --- |
| Enabled | Disabled buttons grey out and can't be clicked or picked. |
| Action | What the button does. You can type it, but the **Build** row is easier: pick a kind, fill in the box next to it if needed, then **Set** (replace) or **Add after** (chain). |
| Up / Down, Left / Right | Which button the arrow keys go to from this one. Empty moves through the buttons in list order. |


| Action | Effect |
| --- | --- |
| close | Closes the menu. |
| back | Goes to the previous page, or closes the menu on the first page. |
| page:NAME | Opens the page called NAME. |
| command:TEXT | Runs a console command, for example **command:map mplayer**. |
| quit | Quits the game. In Sandbox this closes the editor, so don't use it while testing there. |
| none | Does nothing by itself. Use it for buttons your graph handles. |
| Parts run left to right, joined with **\|**, for example **close\|command:map mplayer**. Every click also sends **Menu** **Button Clicked** with the button's Name, whatever the action. |  |
