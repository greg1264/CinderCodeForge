# 7.3 Physics
tags: physics, built-in, svfire, manual, cryengine
about: Bodies, colliders, ragdolls, cloth, physical particles, areas, water and thrusters.
status: reference (svfire manual v48)
---
# 7.3 Physics
Bodies, colliders, ragdolls, cloth, physical particles, areas, water and thrusters.

> **Quick start**
> 1. One physics owner per entity: Rigidbody for objects, Character Controller for walking characters.
> 2. Give it a shape: a Mesh with physics, or a Box, Capsule, Cylinder or Sphere Collider.
> 3. Rigidbody Type Static never moves; Rigid is simulated.
> 4. Push it with ApplyImpulse, or set SetVelocity; a character with AddVelocity or ChangeVelocity.
> 5. Collisions: tick Send Collision Signal, then use On Collision.


> **Tip**
> IsOnGround and AddVelocity on Character Controller are the jump: Add keeps the run speed, Set would replace it.


> **Common Mistake**
> Rigidbody and Character Controller on the same entity. They cannot share one; neither can Vehicle Physics or the physics Area with them.


### It works if…

**It works if…**
- The object falls, rests and collides as expected in game mode.
- On Collision fires once Send Collision Signal is ticked.

*Every setting and node is on the next pages: "7.3 Physics: in detail".*
