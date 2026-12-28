# 1.17 Climbing: Climbing: in detail
tags: climbing, character, svfire, manual, cryengine
about: Two components do the climbing.
status: reference (svfire manual v48)
---
## 1.17 Climbing: in detail
Two components do the climbing. Neither plays an animation: they move the player and send signals, and the player's graph plays the animations.

| Component | What it is for |
| --- | --- |
| Climb Point | On its own entity, one per ledge or ladder. Says where the edge is, which way is into the wall, and where the feet go. |
| Climber | On the player, next to the Character Controller. Finds Climb Points in reach, grabs them, moves the player along them, and hands control back when the climb ends. |
