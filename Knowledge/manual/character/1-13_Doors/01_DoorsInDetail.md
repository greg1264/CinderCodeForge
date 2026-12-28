# 1.13 Doors: Doors: in detail
tags: doors, character, svfire, manual, cryengine
about: Door moves the whole entity it is on, and anything parented under it, such as a handle.
status: reference (svfire manual v48)
---
## 1.13 Doors: in detail
Door moves the whole entity it is on, and anything parented
under it, such as a handle. The mesh needs **Static** physics: it then does not fall, and its collision moves with the door. A door parented to a frame moves relative to the frame.
Entity Type with Types **door** is what sends the door to the door case of the player's Type Switch (chapter 4.14). The Timed Particle here plays smoke when the door is shot (Figure 1.22).
Figure 1.20. A door entity: Door, Entity Type with Types door, the mesh and its physics, and a Timed Particle.
