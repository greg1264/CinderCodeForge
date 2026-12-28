# 2.7 The Atlas Editor: The settings
tags: the, atlas, editor, ui, svfire, manual, cryengine
about: Add to atlas packs it into free space, like Add image files (same-name question included).
status: reference (svfire manual v48)
---
### The settings

| Field | What it does |
| --- | --- |
| Shape | Circle, Ring, Box, Rounded box, Pill, Diamond, Arrow (up), Crosshair, Crosshair ring, Gradient. |
| Sprite name, Width, height | The name in the atlas and the size in pixels. |
| Fill, alpha / Fill colour | Filled on or off, its colour and opacity. |
| Fade to, Fade alpha, Top to bottom | Gradient: the end colour and direction. |
| Outline, alpha / Outline colour | Outline width (0 = none), opacity and colour. |
| Line width | Ring band; crosshair lines. |
| Corner radius | Rounded box and gradient corners. |
| Gap / tick | Crosshair: clear space around the centre. Crosshair ring: length of the four ticks. |
| Centre dot | A dot in the middle of a crosshair. |
| Soft edge px | Blurs the edge outwards: a glow on a circle, a soft shadow box. The shape shrinks to make room. |
| Set nine-slice margins | Boxes and pills get margins that keep corners crisp when stretched; pills scale with height. |
| Also make _hover, _press, _disabled | Lighter, darker and grey see-through copies with the same margins: menu button state art. |

**Add to atlas** packs it into free space, like Add image files (same-name question included). **Save as PNG...** writes a file instead.

> **Tip**
> White art can't get lighter, so a white button's _hover looks like the normal one. For white, tinted buttons the game's own hover tint is enough.
