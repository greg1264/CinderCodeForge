# 1.18 Gamepad and keyboard in one graph: Buttons: the same name, nothing else to wire
tags: gamepad, and, keyboard, one, graph, character, svfire, manual, cryengine
about: A stick direction used as a button walks at one speed, like a key.
status: reference (svfire manual v48)
---
### Buttons: the same name, nothing else to wire
A stick direction used as a button walks at one speed, like a key. That is usually what a graph built for keys wants. A layout that suits most third-person games:

| Action (chapter 1.3) | Pad Input Id | Note |
| --- | --- | --- |
| walkforward / walkbackward | Left Thumb Up / Down | Press and Release, as the keys. |
| strafeleft / straferight | Left Thumb Left / Right | Press and Release. |
| use | X | Press only. |
| run | Left Thumb Press | Press and Release. |
| pistol / sword / orb | D-pad Left / Up / Right | Press only. |

Leave Left Trigger free when the player has Aim Zoom: the component zooms on it by itself. Start belongs to Simple UI Menu unless Start Toggles Menu is off (below).
