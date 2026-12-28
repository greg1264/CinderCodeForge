# 1.18 Gamepad and keyboard in one graph: Two kinds of pad input
tags: gamepad, and, keyboard, one, graph, character, svfire, manual, cryengine
about: Two kinds of pad input: Kind, Buttons, Up /, Down / Left / Right, Trigger Button, Axes, X Axis / Y Axis
status: reference (svfire manual v48)
---
### Two kinds of pad input

| Kind | Input Ids, and what the graph gets |
| --- | --- |
| Buttons | A, B, X, Y, Start, Back, the shoulders, the thumb presses, the D-pad. Left and Right Thumb **Up /** **Down / Left / Right**. Left and Right **Trigger Button**. They send On Action Pressed and Released, like a key. Give one the same Name as a key and nothing else is needed. |
| Axes | Left and Right Thumb **X Axis / Y Axis**, Left and Right **Trigger**. They send On Action Changed while they move, with Value -1 to 1 (a trigger 0 to 1). Tick Receive Hold Events. They need their own case in the graph. |
