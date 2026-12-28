# 1.9 Sound: 2D and 3D
tags: sound, character, svfire, manual, cryengine
about: Each sound is 2D or 3D in the sounds file, not in the graph.
status: reference (svfire manual v48)
---
### 2D and 3D
Each sound is 2D or 3D in the sounds file, not in the graph. The listener is always the camera being rendered.

| Sound | What Play Sound does with it |
| --- | --- |
| 2D | Plays flat, the same everywhere: menu clicks and music. |
| 3D | Plays at the entity and follows it as it moves, quieter with distance between Min Distance and Max Distance. If the entity is removed, its sound stops. |
