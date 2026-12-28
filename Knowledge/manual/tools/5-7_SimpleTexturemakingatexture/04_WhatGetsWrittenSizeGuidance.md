# 5.7 Simple Texture: making a texture: What gets written, Size guidance
tags: simple, texture, making, tools, svfire, manual, cryengine
about: Plain .tif is enough.
status: reference (svfire manual v48)
---
### What gets written

| File | Holds | Used as |
| --- | --- | --- |
| name_diff.tif | Colour | Diffuse |
| name_ddna.tif | Normal in RGB, gloss in alpha | Normal |
| name_displ.tif | Height (tick Also export height) | Height, for parallax |
| name.mtl | A material (tick Also write a material) | See chapter 5.8 |

Plain .tif is enough. Sandbox converts each to .dds the first time it is used, and picks the right settings from the _diff, _ddna and _displ endings.

### Size guidance

| How close | Pixels per metre |
| --- | --- |
| Low: distant or large ground | 256 |
| Medium: most surfaces | 512 |
| High: close-up, first person | 1024 |
| Suggested size is metres covered × pixels per metre, rounded up to a power of two between 256 and 4096. A 2 m ground tile at Medium gives 1024. Memory goes up four times with each step: 4096 costs sixteen times what 1024 does. |  |
