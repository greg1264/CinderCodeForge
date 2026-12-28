# 1.13 Doors
tags: doors, character, svfire, manual, cryengine
about: A hinged or sliding door, set up in properties and opened by the use key.
status: reference (svfire manual v48)
---
# 1.13 Doors
A hinged or sliding door, set up in properties and opened by the use key.

> **Quick start**
> 1. Make one door entity: its mesh with **Static** physics, **Entity Type** door, and **Door**.
> 2. Pick **Door Kind**: Hinged (**Open Angle**) or Sliding (**Slide Offset**).
> 3. In mplayer's playerinteractions graph, the **door** case of the Type Switch: **Is Door Locked**, **Branch**, then **Toggle Door** on False.
> 4. Wire Raycast Signal's **Entity** into both **Door** pins.
> 5. On the door, untick **Auto Toggle**, because the player's graph does the opening now.


> **Tip**
> Place the same door entity as often as you like. Each copy keeps its own Door properties in the level, so one can swing the other way, slide, or be Locked.


> **Common Mistake**
> Auto Toggle left ticked while the player's graph also toggles: every use toggles twice, so the door never moves. **Open Door** still works, which hides it.


### It works if…

**It works if…**
- Use on the door opens it; use again closes it.
- Attack on the door does not move it.
- Leaving game mode puts it back where it was placed.

*Every setting and node is on the next pages: "1.13 Doors: in detail".*
