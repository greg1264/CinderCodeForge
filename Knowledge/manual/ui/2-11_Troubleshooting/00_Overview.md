# 2.11 Troubleshooting
tags: troubleshooting, ui, svfire, manual, cryengine
about: Something on the HUD or a menu is wrong. Find it fast.
status: reference (svfire manual v48)
---
# 2.11 Troubleshooting
Something on the HUD or a menu is wrong. Find it fast.

> **Quick start**
> 1. Open the console. Look for **[HUD Layout]**, **[UI Menu]** and **[UI Sprite]** lines.
> 2. Saved? A * in a SimpleUI tab title or the graph name means not yet.
> 3. Check the paths: Layout File and Atlas File, from Assets, with forward slashes.
> 4. Art changed? Save it in SimpleUI's Atlas tab, then restart Sandbox.
> 5. Still stuck: find your symptom in the tables on the next pages.


> **Tip**
> A **Log** node after Set HUD Bar Value shows what is really being sent.


> **Common Mistake**
> A number that flickers between two values: two entities write the same slot. Often an old copy of a weapon left in the level.


### It works if…

**It works if…**
- The console has no warnings.

*Every setting and node is on the next pages: "2.11 Troubleshooting: in detail".*
