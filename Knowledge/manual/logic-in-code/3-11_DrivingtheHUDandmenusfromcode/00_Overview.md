# 3.11 Driving the HUD and menus from code
tags: driving, the, hud, and, menus, from, code, logic-in-code, svfire, manual, cryengine
about: Do anything a graph does to the HUD or a menu, from C++.
status: reference (svfire manual v48)
---
# 3.11 Driving the HUD and menus from code
Do anything a graph does to the HUD or a menu, from C++.

> **Quick start**
> 1. Get the component: **GetComponent<CSimpleHUDComponent>()**, or the menu's.
> 2. Another entity? **FindEntityByName** first. Check both for null.
> 3. HUD: **SetHUDBarValue**, **ShowHUD**, **HideHUD**.
> 4. Menu: **ShowMenu**, **SetMenuLabelText**, **SetMenuSprite**...
> 5. Numbers into text first: format them, then set.


> **Tip**
> To react to a button with no graph, give it a **command:** action and handle the console command.


> **Common Mistake**
> Don't keep a component pointer across levels or game-mode toggles. Look it up again on **GameplayStarted**.


### It works if…

**It works if…**
- The bar or label changes from your code.

*Every setting and node is on the next pages: "3.11 Driving the HUD and menus from code: in detail".*
