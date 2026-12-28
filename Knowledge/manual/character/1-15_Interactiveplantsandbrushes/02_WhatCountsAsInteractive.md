# 1.15 Interactive plants and brushes: What counts as interactive
tags: interactive, plants, and, brushes, character, svfire, manual, cryengine
about: What counts as interactive: Hit, A plant, not listed, Pickable, A plant, listed, A brush, Anything else, Pickable
status: reference (svfire manual v48)
---
### What counts as interactive

| Hit | Interactive when | Type it arrives with |
| --- | --- | --- |
| A plant, not listed | **Pickable** is ticked in the Vegetation Editor. | Its model file name, such as mv_garden_sorrel. |
| A plant, listed | Pickable is ticked and its model is in Interactive Models. | The Types you set for it. |
| A brush | Its model is in Interactive Models. | The Types you set for it. |
| Anything else | Never: terrain, brushes not listed, plants without Pickable. | None. A plain World Hit, as before. |
|  | **Pickable** is in the Vegetation Editor, on each object of a category. It belongs to the whole group: every copy of mushroom_d painted in the level shares it, including the ones CryLevelGen paints from layers. |  |
|  | Small plants usually have no physics, so a ray passes straight through them. The source-built engine gives each Pickable plant without a solid proxy an invisible box that only rays hit (chapter 3.23). The player still walks through it. |  |
|  | Figure 1.27. The Vegetation Editor with mushroom_d selected and Pickable ticked. |  |
