# 3.11 Driving the HUD and menus from code: The HUD in code
tags: driving, the, hud, and, menus, from, code, logic-in-code, svfire, manual, cryengine
about: Slots, values and visibility work exactly as chapter 2.4 describes; these are the same six slots a graph writes to.
status: reference (svfire manual v48)
---
### The HUD in code
Slots, values and visibility work exactly as chapter 2.4 describes; these are the same six slots a graph writes to.

```cpp
bool ApplyHUDLayout(const CSharedString& file);       // load a CryHudGen layout
bool SetHUDBarValue(int32 index, int32 value, int32 maximum);
bool SetHUDBarText (int32 index, const CSharedString& text);
bool ShowHUD(int32 index);                           // 0 = the whole HUD
bool HideHUD(int32 index);
bool IsHUDVisible() const;
```
Two details are easy to trip over. **SetHUDBarValue** takes whole numbers on purpose: bars driven from ammo, lives or charges are counts, and an int32 keeps six decimal places from appearing when the same value is turned into text. And a bar has no value in the layout file at all, by design: the file owns how a bar looks, the code owns what it is worth, so the two can never disagree.
