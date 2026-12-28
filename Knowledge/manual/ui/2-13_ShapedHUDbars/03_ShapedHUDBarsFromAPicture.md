# 2.13 Shaped HUD bars: Shaped HUD bars: from a picture
tags: shaped, hud, bars, ui, svfire, manual, cryengine
about: Step 8 packs both sprites into the layout's atlas (Replace or Keep both on a name clash), saves the atlas, then sets Track sprite, Fill sprite and Fill dir on t
status: reference (svfire manual v48)
---
## 2.13 Shaped HUD bars: from a picture

| Step | Do this |
| --- | --- |
| 1 | **Picture**: any picture. A PNG with a see-through background works best; an outline drawn on white works too. |
| 2 | **Shape from**: Auto, Alpha (pixels more opaque than the first number) or Background (colours further than the second number from the picture's edge colour). **Fill holes** makes an outline drawing solid; **Invert** swaps shape and background. |
| 3 | **Sprite name** makes NAME_track and NAME_fill. **Width, height**: the shape is fitted inside, keeping its proportions. **Width from the shape** removes empty sides. |
| 4 | **Padding, grow**: empty pixels around it; fatter or thinner. **Edge softness**: 1 = crisp. |
| 5 | Track: **Outline** (a white line just inside the edge) and **inside** alpha (0 = see-through, 255 = solid). |
| 6 | Fill: **Keep the picture's colours**, or white for the bar's colour to tint. |
| 7 | **Match the bar's width to the shape**, then check **On the HUD** with the Value slider and Fill dir. |
| 8 | **Add to atlas and use on the bar**. Save the layout. |

Step 8 packs both sprites into the layout's atlas (Replace or Keep both on a name clash), saves the atlas, then sets Track sprite, Fill sprite and Fill dir on the bar and turns its Glow off. **Save as PNGs...** writes the two files instead.
