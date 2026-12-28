# 1.6 Animation: Animation: in detail, Animated Mesh and Animation Queue
tags: animation, character, svfire, manual, cryengine
about: Movement animation is driven from the update graph, IPlayerMovement.
status: reference (svfire manual v48)
---
## 1.6 Animation: in detail
Movement animation is driven from the update graph, **IPlayerMovement**. A **Switch [String]** on the current move state picks idle, walk forward, walk backward or a strafe, a second switch swaps walk for run, and **Animation Queue: Play Base Animation** plays it looped. The matching move function runs from the same output, so the pose and the velocity always agree.

### Animated Mesh and Animation Queue
Two components share the job, and the entity needs both. **Animated Mesh** still loads the character: the model, its material and the physics settings the Character Controller uses. **Animation Queue** has no model of its own. It finds the character the Animated Mesh loaded and plays the animations on it.
