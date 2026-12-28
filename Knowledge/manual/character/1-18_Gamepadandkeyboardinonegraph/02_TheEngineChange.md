# 1.18 Gamepad and keyboard in one graph: The engine change
tags: gamepad, and, keyboard, one, graph, character, svfire, manual, cryengine
about: Stock CRYENGINE 5.7 allowed one key per action name from a graph.
status: reference (svfire manual v48)
---
### The engine change
Stock CRYENGINE 5.7 allowed one key per action name from a graph. Every Register...Action node removed the action and made it again, which threw away the keys the earlier nodes had bound. With W and Left Thumb Up both on walkforward, only the one registered last worked. The svfire version keeps the action and adds the new key. Its pad list also offers the stick directions and the triggers as buttons.

| Files | Where, and how to build |
| --- | --- |
| InputComponent.h, InputComponent.cpp | Engine source, Code\CryPlugins\CryDefaultEntities\Module\DefaultComponents\Input. Edited files only: no CMake. Close Sandbox, build the **CryDefaultEntities** project in the engine solution (Profile, x64), start Sandbox again. |

Graphs saved before the change keep working: the node names, GUIDs and pins are the same.
