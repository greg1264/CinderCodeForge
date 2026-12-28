# 2.13 Shaped HUD bars
tags: shaped, hud, bars, ui, svfire, manual, cryengine
about: A bar can be any shape: a heart, a body, a curved strip. Two sprites make it: a track for the empty part, and a fill that is cut at the valu
status: reference (svfire manual v48)
---
# 2.13 Shaped HUD bars
A bar can be any shape: a heart, a body, a curved strip. Two sprites make it: a track for the empty part, and a fill that is cut at the value.

> **Quick start**
> 1. In SimpleUI's HUD tab, select the bar.
> 2. In the Bar group click **Bar shape from picture...** and pick a picture (a see-through PNG works best).
> 3. Type a **Sprite name**, then **Add to atlas and use on the bar**.
> 4. Pick **Fill dir**: **Up** for a body or a heart.
> 5. Save the layout, then restart Sandbox so the game loads the new atlas pixels.


> **Tip**
> **Set HUD Bar Sprites** swaps the shape while the game runs (a poisoned body, a broken shield). Empty keeps the layout's sprite.


> **Common Mistake**
> A stretched shape. The bar's Width and Height must match the sprite's shape. Tick **Match the bar's** **width to the shape**, or set Width = Height x the shape's width / height.


### It works if…

**It works if…**
- The shape shows in the HUD preview and in game.
- At 55 / 100 the fill stops halfway, from the Fill dir edge.
- F7 in the Atlas tab finds no missing bar sprites.

*Every setting and node is on the next pages: "2.13 Shaped HUD bars: in detail".*
