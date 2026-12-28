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

## 1.18 Gamepad and keyboard in one graph: in detail
The Input component turns keys into action names, and a graph only ever sees the name: On Action Pressed says walkforward, not W. So if W and the left stick both send walkforward, everything after the Switch [String] is shared. Chapters 1.2 and 1.3 work unchanged.

### The engine change
Stock CRYENGINE 5.7 allowed one key per action name from a graph. Every Register...Action node removed the action and made it again, which threw away the keys the earlier nodes had bound. With W and Left Thumb Up both on walkforward, only the one registered last worked. The svfire version keeps the action and adds the new key. Its pad list also offers the stick directions and the triggers as buttons.

| Files | Where, and how to build |
| --- | --- |
| InputComponent.h, InputComponent.cpp | Engine source, Code\CryPlugins\CryDefaultEntities\Module\DefaultComponents\Input. Edited files only: no CMake. Close Sandbox, build the **CryDefaultEntities** project in the engine solution (Profile, x64), start Sandbox again. |

Graphs saved before the change keep working: the node names, GUIDs and pins are the same.

### Two kinds of pad input

| Kind | Input Ids, and what the graph gets |
| --- | --- |
| Buttons | A, B, X, Y, Start, Back, the shoulders, the thumb presses, the D-pad. Left and Right Thumb **Up /** **Down / Left / Right**. Left and Right **Trigger Button**. They send On Action Pressed and Released, like a key. Give one the same Name as a key and nothing else is needed. |
| Axes | Left and Right Thumb **X Axis / Y Axis**, Left and Right **Trigger**. They send On Action Changed while they move, with Value -1 to 1 (a trigger 0 to 1). Tick Receive Hold Events. They need their own case in the graph. |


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

### Axes: one action with a value
For speed by how far the stick is pushed, bind **Left Thumb Y Axis** to a name of its own, say walk, with Receive Hold Events ticked. On Action Changed then sends walk with Value: above 0 is forward, below 0 is back, 0 is the centre. Figure 1.43 checks it three ways.
An axis only sends while it moves. Held still, nothing new arrives, so treat Value as a position you keep, not as a press. Keys cannot join an axis name: W and S would both send 1. Keep the keys on walkforward and walkbackward and add the axis next to them.

### Components that read the pad themselves
These listen to the pad directly, the same way they listen to keys, so they need no Register node. None of them eats the input: a graph action bound to the same button still fires.

| Component | Pad | Setting (default on) |
| --- | --- | --- |
| Player Mouse Yaw | Right stick X turns the player. Y tilts the camera through Local Camera Pitch, with its Invert Y. | Stick Look. Pauses while its Action Map is off, like the mouse. |
| Climber | Left stick climbs and shimmies, A lets go (chapter 1.17). | Keyboard Input. |
| Aim Zoom | Left trigger zooms, hold or toggle, like right mouse. | Automatic Input. |
| Simple UI Menu | D-pad moves, A presses, B goes back, Start opens and closes (chapter 2.9). | Keyboard Navigation, Start Toggles Menu. |


### Player Mouse Yaw: stick settings

| Property | What it does |
| --- | --- |
| Stick Look | Right stick turns and looks. Default on. |
| Stick Yaw Speed | Degrees per second at full right-stick X. Default 180. |
| Stick Pitch Speed | Camera degrees per second at full right-stick Y. Needs Drive Camera Pitch. Default 120. |
| Stick Dead Zone | Stick values below this (0 to 1) are ignored, so a stick that drifts does not turn the view. Default 0.15. |


| Node and pins | What it does |
| --- | --- |
| **Set / Get Stick Look** ['m', 'In / Out: Enabled'] | Turns stick look on or off, e.g. from an options page. |
| **Set / Get Stick Yaw Speed** ['m', 'In / Out: Speed'] | Turn speed, e.g. from an options slider. |
| **Set / Get Stick Pitch Speed** ['m', 'In / Out: Speed'] | Camera pitch speed. |
| **Set / Get Stick Dead Zone** ['m', 'In / Out: Dead Zone'] | 0 to 0.95. |
| **Get Right Stick X / Y** ['m', 'Out: X / Y'] | The live right stick after the dead zone, -1 to 1. Up is positive. |

Every Set lasts until game mode ends, then the Properties value comes back (chapter 3.16).

### Start and the menu
With **Start Toggles Menu** on, Simple UI Menu opens and closes on Start by itself. If the graph also binds Start to open the menu, both fire and the menu opens and shuts at once. Turn Start Toggles Menu off then; Start still closes an open menu, because the action map is off while it is open.

### When it does not work

| Problem | Fix |
| --- | --- |
| W stopped working after adding pad nodes | The engine fix is not built, or Sandbox was not restarted. Build CryDefaultEntities. |
| The pad does nothing | RegisterXboxAction is for Xbox-type (XInput) pads. A PS4 pad uses RegisterPS4Action, which has no stick-direction buttons. |
| The view drifts with the pad untouched | Raise Stick Dead Zone to 0.2 or 0.25. |
| The right stick does nothing | Stick Look, Enabled or Automatic Input is off, or the Action Map is off: a menu is open, or the player is driving or climbing. |
| Start opens and closes the menu at once | Turn off Start Toggles Menu on Simple UI Menu. |
| S walks forward on the axis name | Keys cannot send a negative Value. Keep keys on their own names. |


