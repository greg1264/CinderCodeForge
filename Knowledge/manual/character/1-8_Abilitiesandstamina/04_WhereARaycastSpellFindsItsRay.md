# 1.8 Abilities and stamina: Where a Raycast Spell finds its ray
tags: abilities, and, stamina, character, svfire, manual, cryengine
about: The abilities entity has no Screen Raycast of its own.
status: reference (svfire manual v48)
---
### Where a Raycast Spell finds its ray
The abilities entity has no Screen Raycast of its own. When a Raycast Spell is cast, the component looks for one in this order, and uses the first it finds:

| Looks on | In svfire |
| --- | --- |
| The abilities entity itself | Nothing there. |
| The entity it is attached to, then that entity's parent, and so on up | The player, while the orb is in his hand. |
| The entity with Local Player (chapter 1.1) | The player again. This is what makes a spell work even when the orb is not attached. |

The ray then ignores whatever that Screen Raycast ignores, so put the abilities entity's name in one of its Ignore names. mplayer has **@player**, **raycastpistol** and **orb** there; without orb, a spell can stop on the orb in the player's own hand.
