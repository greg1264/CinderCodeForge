# 1.18 Gamepad and keyboard in one graph
tags: gamepad, and, keyboard, one, graph, character, svfire, manual, cryengine
about: Bind a pad button to the same action name as a key, so one graph plays with either. The sticks look, climb and work the menus by themselves.
status: reference (svfire manual v48)
---
# 1.18 Gamepad and keyboard in one graph
Bind a pad button to the same action name as a key, so one graph plays with either. The sticks look, climb and work the menus by themselves.

> **Quick start**
> 1. Build the svfire Input component fix once: Code\CryPlugins\CryDefaultEntities, project **CryDefaultEntities** (next pages).
> 2. In the ConstructionGraph, next to each **Input::RegisterKeyboardAction** add an **Input::RegisterXboxAction** with the same Group Name and Name.
> 3. Pick the pad button as Input Id: **Left Thumb Up** for walkforward, **X** for use, and so on.
> 4. Tick the same events as the key. The On Action Pressed and Released graph needs no change.
> 5. Ctrl+G with a pad plugged in. The right stick turns and looks by itself (Player Mouse Yaw, **Stick** **Look**).


> **Tip**
> The left stick's four directions are buttons too: Left Thumb Up, Down, Left and Right. They press when the stick is pushed far enough and release back at the centre, just like W, S, A and D.


> **Common Mistake**
> Adding the pad nodes before the fix is built. Then only the last Register node of each name keeps its key, so W stops walking once Left Thumb Up is added.


### It works if…

**It works if…**
- W and the left stick both walk forward.
- The use key and pad **X** both open a door.
- The right stick turns the player and tilts the camera.

*Every setting and node is on the next pages: "1.18 Gamepad and keyboard in one graph: in detail".*
