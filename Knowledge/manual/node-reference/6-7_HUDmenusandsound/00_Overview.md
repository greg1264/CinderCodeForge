# 6.7 HUD, menus and sound
tags: hud, menus, and, sound, node-reference, svfire, manual, cryengine
about: Simple HUD, Simple UI Menu, the older Simple UI Button, and Simple Audio.
status: reference (svfire manual v48)
---
# 6.7 HUD, menus and sound
Simple HUD, Simple UI Menu, the older Simple UI Button, and Simple Audio.

> **Quick start**
> 1. Simple HUD and Simple UI Menu go on the entity that owns the screen; Simple Audio on anything that makes a sound.
> 2. In C++: Simple HUD and Simple UI Button are in GameTokenSchematyc/GameTokenSchematyc.h. Simple UI Menu and Simple Audio have their own headers.
> 3. HUD colours take 0 to 1, or 0 to 255: any channel above 1 means the whole colour is read as 0 to 255.
> 4. Sounds are named in the sounds file made in Tools > Simple Audio. Play them by that name.


> **Tip**
> For a sound with no entity, such as a menu click, use the Audio group: Nodes::Audio::PlaySound2D("click").


> **Common Mistake**
> Calling PlaySound in code. The function is PlayNamedSound: windows.h turns PlaySound into PlaySoundA.


### It works if…

**It works if…**
- Bars, menu text and sounds change from code as they do from the nodes.
- Menu Button Clicked still reaches the menu's graph.

*Every setting and node is on the next pages: "6.7 HUD, menus and sound: in detail".*
