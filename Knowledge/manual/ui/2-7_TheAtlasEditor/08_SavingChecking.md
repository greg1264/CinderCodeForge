# 2.7 The Atlas Editor: Saving, Checking
tags: the, atlas, editor, ui, svfire, manual, cryengine
about: - Save writes the atlas XML.
status: reference (svfire manual v48)
---
### Saving
- Save writes the atlas XML. When the Pack tools changed pixels, it writes the game texture (.dds) first.
- Any open HUD or Menu preview that uses this atlas updates straight away.
- In game, restart Sandbox to see new or changed pixels: the game loads each atlas texture once per session.


### Checking
**F7** checks the texture, every sprite and the layouts that use the atlas (page "Check (F7)"). The basic checks it always makes:

| F7 reports | Why it matters |
| --- | --- |
| No texture path | The game won't know which image to load. |
| A sprite has no name | The game skips it. |
| Name used twice | The game keeps the last one. |
| Zero size | The game skips it. |
| Reaches outside the image | The sprite will show edge garbage or nothing. |
| Margins bigger than the sprite | Corners would overlap. |
