# 6.7 HUD, menus and sound: Simple HUD: sprite nodes
tags: hud, menus, and, sound, node-reference, svfire, manual, cryengine
about: Added in ed.36. The other Simple HUD nodes are on pages 501 and 502.
status: reference (svfire manual v48)
---
### Simple HUD: sprite nodes
**Added in ed.36.** The other Simple HUD nodes are on pages 501 and 502. Same component (CSimpleHUDComponent) on the player entity.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Set HUD Sprite** ['m', 'In: Element Name, Sprite'] ['m', 'Out: Found'] | Changes the picture of the layout sprite element with that name, e.g. to the held weapon's name. Empty draws a plain box, none draws nothing. Kept across layout reloads, put back on leaving game mode. Found is false when no sprite element has that name. |
|  |  |
| **Get HUD Sprite** ['m', 'In: Element Name'] ['m', 'Out: Sprite'] | The sprite that element draws right now; empty when there is no sprite element with that name. |
|  |  |
