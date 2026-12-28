# 3.11 Driving the HUD and menus from code: How the two components already talk to each other
tags: driving, the, hud, and, menus, from, code, logic-in-code, svfire, manual, cryengine
about: Hide HUD While Open is worth studying, because the obvious version of it would be wrong.
status: reference (svfire manual v48)
---
### How the two components already talk to each other
**Hide HUD While Open** is worth studying, because the obvious version of it would be wrong. The menu does not find the HUD components and switch them off; it raises a count, and the HUD asks about that count before it draws:

```cpp
// SimpleUIMenu.h
namespace SimpleUIMenu
{
    bool IsHUDSuppressed();   // true while any open menu hides the HUD
    bool IsBlockingInput();   // true while any open menu has the maps off
}
```

```cpp
// in the HUD's draw
if (SimpleUIMenu::IsHUDSuppressed())
    return;
```
Because it is a count rather than a flag, two menus open at once behave correctly, and because the HUD changes none of its own state, it comes back exactly as it was, with the same slots hidden as before. The Vehicle Driver reads **IsBlockingInput** for the same reason, so it never switches an action map back on underneath an open menu.
That is the general shape for one component affecting another: publish a small free function that answers a question, and let the other side ask. Reaching across and writing another component's state is what makes state impossible to restore afterwards.
