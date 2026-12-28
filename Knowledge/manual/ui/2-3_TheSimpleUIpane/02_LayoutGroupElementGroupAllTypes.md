# 2.3 The SimpleUI pane: Layout group, Element group (all types)
tags: the, simpleui, pane, ui, svfire, manual, cryengine
about: Ref width / Ref height are the screen size you design at (1920 x 1080).
status: reference (svfire manual v48)
---
### Layout group
**Ref width / Ref height** are the screen size you design at (1920 x 1080). In game, sizes scale with the real screen height, and each element stays pinned to its anchor corner. **Safe inset** sets the dashed guide. **Snap to** **grid** and **Grid** control snapping. **Preview font** only changes the editor preview.

### Element group (all types)

| Field | Meaning |
| --- | --- |
| Name | Shown in the list. For a bar, it is also the bar's label in game. |
| Anchor | Which screen corner, edge or centre the element is pinned to. |
| Keep screen position | When ticked, changing the anchor rewrites the offset so the element stays put. |
| Anchor to nearest corner | Picks the closest of the nine anchors in one click. |
| Offset X / Y | Distance from the anchor, in reference pixels. |
| Visible | Starting visibility from the layout. |
| Colour / Alpha | Main colour and opacity. The copy button copies the float values. |
| Shadow pass / px / a | Drop shadow on or off, its distance and its opacity. |
