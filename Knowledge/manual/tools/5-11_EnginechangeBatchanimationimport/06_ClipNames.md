# 5.11 Engine change: Batch animation import: Clip names
tags: engine, change, batch, animation, import, tools, svfire, manual, cryengine
about: An Animation Set finds a clip by <group>_<slot>.caf in its folder (chapter 1.6), and every character's folders use the same names (chapter 1.14).
status: reference (svfire manual v48)
---
### Clip names
An Animation Set finds a clip by **<group>_<slot>.caf** in its folder (chapter 1.6), and every character's folders use the same names (chapter 1.14). Type those names in the Clip name column, so nothing needs renaming afterwards:

| FBX file | Clip name | Clip |
| --- | --- | --- |
| pistol idle.fbx | pistol_idle | pistol_idle.caf |
| pistol walk.fbx | pistol_walkforward | pistol_walkforward.caf |
| pistol walk backward.fbx | pistol_walkbackward | pistol_walkbackward.caf |
| pistol run.fbx | pistol_runforward | pistol_runforward.caf |
| Use the underscore: pistol idle.caf, with a space, is a different file to the engine. Two rows may not share a Clip name, and \ / : * ? " < > \| are refused. A file with more than one take keeps the take in each clip's name, so the clips stay apart. |  |  |
