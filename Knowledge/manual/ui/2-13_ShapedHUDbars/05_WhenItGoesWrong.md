# 2.13 Shaped HUD bars: When it goes wrong
tags: shaped, hud, bars, ui, svfire, manual, cryengine
about: When it goes wrong: Symptom, A plain box instead of the shape, The shape looks squashed, A pill-shaped glow around the shape, An old bar fills the wrong way, The fill looks dark
status: reference (svfire manual v48)
---
### When it goes wrong

| Symptom | Cause and fix |
| --- | --- |
| A plain box instead of the shape | The name isn't in Simple HUD's Atlas File, or the game still has the old texture: restart Sandbox after saving the atlas. |
| The shape looks squashed | Bar Width / Height don't match the sprite: Match the bar's width to the shape. |
| A pill-shaped glow around the shape | Glow behind the fill is ticked. |
| An old bar fills the wrong way | Its layout had a Fill dir other than Right, which the game used to ignore. Set it back to Right. |
| The fill looks dark | Keep the picture's colours is on but the bar's Colour isn't white. |
| Icons drawn inside the minimap after Repack | The layout's Atlas image points at a .thmb.png. Clear that field. |
