# 2.1 How it fits together
tags: how, fits, together, ui, svfire, manual, cryengine
about: How a HUD gets from SimpleUI onto the screen.
status: reference (svfire manual v48)
---

# 2.1 How it fits together
How a HUD gets from SimpleUI onto the screen.

> **Quick start**
> 1. In **SimpleUI**, place text, bars and sprites. Save as **hud.hud.xml**.
> 2. On **Start**, call **Apply HUD Layout** once.
> 3. Whenever a number changes, call **Set HUD Bar Value** with its slot **Index**.
> 4. The game redraws every element that reads that slot.


> **Tip**
> Save in SimpleUI while the game runs: the HUD moves or restyles within half a second. No restart.


> **Common Mistake**
> The layout only says how things look and where. The numbers always come from your graph, so nothing moves until Set HUD Bar Value runs.


### It works if…

**It works if…**
- The HUD shows when you enter game mode.
- A saved change in SimpleUI shows up in game by itself.

*Every setting and node is on the next pages: "2.1 How it fits together: in detail".*

## 2.1 How it fits together: in detail
There are two halves. **SimpleUI** is a Sandbox pane where you place and style HUD elements and save them to a layout file. The **Simple HUD** Schematyc component in Game.dll loads that file and draws it in game. The layout only describes *what things look like and where they go*; the live numbers come from your Schematyc graphs.

| Step | Where | What happens |
| --- | --- | --- |
| 1 | SimpleUI | Place text, bars and sprites. Save as **hud.hud.xml**. |
| 2 | Schematyc | **Apply HUD Layout** loads the file once, usually on Start. |
| 3 | Schematyc | **Set HUD Bar Value** writes numbers into numbered slots whenever they change. |
| 4 | Game | Every element reading a slot redraws with the new number each frame. |
| **Live reload:** while the game runs, the component re-checks the layout file every half second. Save in SimpleUI and the in-game HUD moves or restyles without restarting. |  |  |
| **Menus and atlases:** SimpleUI also has an **Atlas** tab, the Atlas Editor, which makes sprite atlas files, and a Menu tab, the Menu Editor, which makes layouts for the Simple UI Menu component. Chapters 2.7 to 2.9 cover them. |  |  |

The Simple HUD component lives on the player entity, alongside Character Controller, Player Mouse Yaw and the rest of the character setup shown in Section 1.

