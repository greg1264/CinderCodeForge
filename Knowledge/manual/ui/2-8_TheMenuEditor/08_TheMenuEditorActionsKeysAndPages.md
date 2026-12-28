# 2.8 The Menu Editor: The Menu Editor: actions, keys and pages
tags: the, menu, editor, ui, svfire, manual, cryengine
about: Every click also sends Menu Button Clicked with the button's Name, so a graph can do more on top of the Action.
status: reference (svfire manual v48)
---
## 2.8 The Menu Editor: actions, keys and pages

| Row | What it does |
| --- | --- |
| **Action** | What the button does. Parts run left to right, joined with \|, e.g. close\|command:map mplayer. |
| **Build** + **Set** / **Add after** | Pick an action from the list: Set replaces the Action, Add after adds it with a \|. |
| **Up / Down**, **Left / Right** | Where the arrow keys or pad go from this button. Empty = the next button in list order. |
| **Page Name** | Renaming a page also fixes every page: action that points to it. Press Enter to apply. |

Every click also sends **Menu Button Clicked** with the button's Name, so a graph can do more on top of the Action.

> **Tip**
> The in-game menu works best as its own layout file with its own atlas, apart from the main menu.
