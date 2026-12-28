# 3.11 Driving the HUD and menus from code: Building a HUD with no layout file
tags: driving, the, hud, and, menus, from, code, logic-in-code, svfire, manual, cryengine
about: SimpleUI is the comfortable way, but a bar can be set up entirely in code.
status: reference (svfire manual v48)
---
### Building a HUD with no layout file
SimpleUI is the comfortable way, but a bar can be set up entirely in code. This is how a tool or a debug overlay gets a readout without shipping an .xml:

```cpp
pHUD->ConfigureHUDBar(1, "Heat", 180.0f, 60.0f, 300.0f, 28.0f, 18.0f);
pHUD->SetHUDBarFillColor(1, 0.95f, 0.55f, 0.15f, 1.0f);
pHUD->SetHUDBarValue(1, 0, 100);
```
**ConfigureHUDBar** ignores a width or height at or below 1, so a value that arrives as zero quietly keeps the old size. **SetHUDBarSize** exists for when you want the size and nothing else.
The crosshair is separate from the rest of the HUD, and stays separate in code: **ShowCrosshair** and **HideCrosshair** are not affected by Show HUD or Hide HUD, and negative centre coordinates mean "use the live viewport centre".

```cpp
pHUD->ConfigureCrosshair(-1.0f, -1.0f, 10.0f, 4.0f, 2.0f, true);
pHUD->SetCrosshairColor(1.0f, 1.0f, 1.0f, 0.85f);
pHUD->ShowCrosshair();
```
