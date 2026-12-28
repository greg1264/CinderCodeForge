# 1.25 Mud Zone: Mud Zone: in detail
tags: mud, zone, character, svfire, manual, cryengine
about: What counts comes from physics: living = Character (player, AI, animals), wheeled vehicle = Vehicle, rigid body = Object.
status: reference (svfire manual v48)
---
## 1.25 Mud Zone: in detail
What counts comes from physics: living = Character (player, AI, animals), wheeled vehicle = Vehicle, rigid body = Object. Something is in the mud when the ground under its middle is inside the box. Sinking lowers only the MODEL; the physics capsule stays put. Overlapping zones: the deepest wins, and walking from one to the next doesn't pop.
