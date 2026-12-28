# 2.6 Show HUD and Hide HUD
tags: show, hud, and, hide, ui, svfire, manual, cryengine
about: Hide the whole HUD, or just one slot.
status: reference (svfire manual v48)
---

# 2.6 Show HUD and Hide HUD
Hide the whole HUD, or just one slot.

> **Quick start**
> 1. **Hide HUD**, Index **0**: hides everything.
> 2. **Hide HUD**, Index **N**: hides slot N only, bar and texts.
> 3. **Show HUD**, Index N: shows slot N again.
> 4. Example: sword attached, Hide HUD 3. Pistol attached, Show HUD 3.


> **Tip**
> A Simple UI Menu with **Hide HUD While Open** hides and restores the HUD for you.


> **Common Mistake**
> Show HUD N also switches the whole HUD on. After Hide HUD 0 it brings everything back, not just N.


### It works if…

**It works if…**
- Ammo disappears with the sword out and comes back with the pistol.

*Every setting and node is on the next pages: "2.6 Show HUD and Hide HUD: in detail".*

## 2.6 Show HUD and Hide HUD: in detail

| Node | Index 0 | Index N (1-6) |
| --- | --- | --- |
| Hide HUD | Hides the whole HUD. | Hides slot N only: its bar and every text with **Reads bar N**, including Static labels. |
| Show HUD | Shows the whole HUD and switches every slot back on. | Shows slot N, **and** switches the whole HUD on. |
| Because Show HUD N also turns the whole HUD on, calling it after **Hide HUD 0** brings everything back, not just slot N. |  |  |
| Hide and Show survive the automatic layout re-check. Only an actual edit to the layout file resets visibility to what the file says. |  |  |


### Hiding ammo while the sword is out
• In SimpleUI, set **Reads bar 3** on ammo, clip and ammolabel. Save. • Sword attached: **Hide HUD**, Index 3. • Pistol attached: **Show HUD**, Index 3.
While a Simple UI Menu with **Hide HUD While Open** is showing, the HUD is hidden automatically and comes back exactly as it was when the menu closes. No Hide HUD nodes are needed for that (chapter 2.9).

