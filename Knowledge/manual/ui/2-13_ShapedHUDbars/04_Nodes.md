# 2.13 Shaped HUD bars: Nodes
tags: shaped, hud, bars, ui, svfire, manual, cryengine
about: On the Simple HUD component.
status: reference (svfire manual v48)
---
### Nodes
On the Simple HUD component. Index is the bar's slot, 1 to 6.

| Node and pins | What it does |
| --- | --- |
| **Set HUD Bar Sprites** ['m', 'In: Index, Track Sprite, Fill Sprite. Out:'] ['m', 'Success'] | Draws this pair from the HUD's atlas. Empty keeps the layout's sprite for that part; none draws nothing. |
| **Get HUD Bar Sprites** ['m', 'In: Index. Out: Found, Track Sprite, Fill Sprite'] | The names it draws now: a Set change, else the layout's, else bar_bg /bar_fill. |
| **Set HUD Bar Fill Direction** ['m', 'In: Index, Direction. Out: Success'] | Right, Left, Up or Down. |
| **Get HUD Bar Fill Direction** ['m', 'In: Index. Out: Direction'] | A Set change, else the layout's Fill dir. |

Set changes stay through Apply HUD Layout and go back when game mode ends.
From C++: **CSimpleHUDComponent** in GameTokenSchematyc.h has SetHUDBarSprites, GetHUDBarSprites, SetHUDBarFillDirection and GetHUDBarFillDirection (EHUDBarFill Right, Left, Up, Down).
