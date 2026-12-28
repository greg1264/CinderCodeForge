# 1.18 Gamepad and keyboard in one graph: When it does not work
tags: gamepad, and, keyboard, one, graph, character, svfire, manual, cryengine
about: When it does not work: Problem, W stopped working after adding pad nodes, The pad does nothing, The view drifts with the pad untouched, The right stick does nothing, Start opens and closes the menu at once, S walks forward on the axis name
status: reference (svfire manual v48)
---
### When it does not work

| Problem | Fix |
| --- | --- |
| W stopped working after adding pad nodes | The engine fix is not built, or Sandbox was not restarted. Build CryDefaultEntities. |
| The pad does nothing | RegisterXboxAction is for Xbox-type (XInput) pads. A PS4 pad uses RegisterPS4Action, which has no stick-direction buttons. |
| The view drifts with the pad untouched | Raise Stick Dead Zone to 0.2 or 0.25. |
| The right stick does nothing | Stick Look, Enabled or Automatic Input is off, or the Action Map is off: a menu is open, or the player is driving or climbing. |
| Start opens and closes the menu at once | Turn off Start Toggles Menu on Simple UI Menu. |
| S walks forward on the axis name | Keys cannot send a negative Value. Keep keys on their own names. |
