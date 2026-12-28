# 2.3 The SimpleUI pane: The SimpleUI pane: other screen sizes, The choices, What the canvas shows
tags: the, simpleui, pane, ui, svfire, manual, cryengine
about: The game scales a layout by screen height and keeps every element on its anchor's edge.
status: reference (svfire manual v48)
---
## 2.3 The SimpleUI pane: other screen sizes
The game scales a layout by screen height and keeps every element on its anchor's edge. A wide screen spreads the elements out; 4:3 squeezes them in. **Preview on** (HUD and Menu toolbars) shows the layout on another screen shape before you play.

### The choices

| Preview on | Shows |
| --- | --- |
| As designed | The layout's own Ref width x Ref height. The normal view. |
| 16:9, 16:10 | 1920 x 1080 and 1920 x 1200. |
| 21:9, 32:9 | 2560 x 1080, 3440 x 1440 and 3840 x 1080: wide and super-wide. |
| 4:3, 5:4 | 1600 x 1200 and 1280 x 1024: old and square-ish screens. |
| Custom... | Any width and height. The list remembers it. |


### What the canvas shows
- The layout spread over Ref height x screen width / screen height layout pixels: exactly what the game does.
- A dashed outline of the design size, or the note **Narrower than the 1920 x 1080 design**.
- A red box on any element poking off the screen; an edge marker with its name when it is fully off. The status line lists them.
- You can still drag and edit. Offsets are the same on every screen, so a fix made in one preview holds in all of them.
- Falls off on 4:3? Select it and use **Anchor to nearest corner**: it is pinned to the edge it sits near.
