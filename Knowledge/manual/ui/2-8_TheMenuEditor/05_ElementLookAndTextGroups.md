# 2.8 The Menu Editor: Element, Look and Text groups
tags: the, menu, editor, ui, svfire, manual, cryengine
about: Element, Look and Text groups: Field, Name, Menu Button Clicked, Set Menu Sprite, Set Menu Label Text, Anchor / Keep screen position, Nearest anchor / Centre across
status: reference (svfire manual v48)
---
### Element, Look and Text groups

| Field | Meaning |
| --- | --- |
| Name | The name **Menu Button Clicked** reports, and the name **Set Menu Sprite** and **Set Menu Label Text** look for. Give every button, every label whose text changes and every panel whose picture changes a clear name. |
| Anchor / Keep screen position | Same as on the HUD: the corner, edge or centre the element is pinned to. |
| Nearest anchor / Centre across | Pick the closest anchor, or centre the element across the screen. |
| Offset X, Y / Width, height | Position and size in reference pixels. |
| Visible | Starting visibility. |
| Sprite | Atlas sprite for the box. **none** draws no box (text-only button); empty draws a plain rectangle. The line below shows which state sprites (hover, press, disabled) the atlas has. |
| Use sprite's own size | Sets width and height to the sprite's rectangle. |
| Tint the art / Tint / Tint alpha | Colour multiplied into the art. Untinted art shows as painted; white art needs a tint to get colour. |
| Text / Font size / Text colour / Text alpha | The text and how it looks. |
| Align | Labels only: left, centre or right. By default it follows the anchor side. |
| Shadow / Shadow px / Shadow a | Drop shadow on or off, its distance and its opacity. |
