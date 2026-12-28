# 1.6 Animation: Wiring it up
tags: animation, character, svfire, manual, cryengine
about: The Switch on the direction is still needed for movement, to call the right Set Velocity.
status: reference (svfire manual v48)
---
### Wiring it up

| Step | Do this |
| --- | --- |
| 1 | Add one Animation Set per weapon. Rename each one in the Components list, for example Animation Set pistol and Animation Set sword, so they are easy to tell apart. |
| 2 | Type the weapon name into Set Names and Group, and the clips' folder into Animation Folder. |
| 3 | When the weapon changes, call **Use Animation Set** with its name. Until it is called, the first set on the entity is used. |
| 4 | Wire the direction name into **Play From Set**'s Name: Direction Changed's Direction, or a variable that holds it, such as moveDIR. |

The Switch on the direction is still needed for movement, to call the right Set Velocity. It is not needed for animation: take the Play From Set nodes off its outputs and feed one Play From Set from the direction itself.
