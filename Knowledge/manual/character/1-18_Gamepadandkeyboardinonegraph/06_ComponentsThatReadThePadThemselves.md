# 1.18 Gamepad and keyboard in one graph: Components that read the pad themselves
tags: gamepad, and, keyboard, one, graph, character, svfire, manual, cryengine
about: These listen to the pad directly, the same way they listen to keys, so they need no Register node.
status: reference (svfire manual v48)
---
### Components that read the pad themselves
These listen to the pad directly, the same way they listen to keys, so they need no Register node. None of them eats the input: a graph action bound to the same button still fires.

| Component | Pad | Setting (default on) |
| --- | --- | --- |
| Player Mouse Yaw | Right stick X turns the player. Y tilts the camera through Local Camera Pitch, with its Invert Y. | Stick Look. Pauses while its Action Map is off, like the mouse. |
| Climber | Left stick climbs and shimmies, A lets go (chapter 1.17). | Keyboard Input. |
| Aim Zoom | Left trigger zooms, hold or toggle, like right mouse. | Automatic Input. |
| Simple UI Menu | D-pad moves, A presses, B goes back, Start opens and closes (chapter 2.9). | Keyboard Navigation, Start Toggles Menu. |
