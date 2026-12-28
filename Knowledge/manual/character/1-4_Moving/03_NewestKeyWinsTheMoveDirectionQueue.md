# 1.4 Moving: Newest key wins: the Move Direction Queue
tags: moving, character, svfire, manual, cryengine
about: The variables in chapter 1.3 let keys work together.
status: reference (svfire manual v48)
---
### Newest key wins: the Move Direction Queue
The variables in chapter 1.3 let keys work together. For a character that moves one way at a time, with the latest key in charge and a release handing control back to a key still held, **Move Direction Queue** keeps the list of held keys for the graph.
Hold W: forward. Press A: strafe left. Press D: strafe right. Release D: back to strafe left. Release A: forward. Release W: idle.

| Property | Meaning |
| --- | --- |
| Directions | The action names that count as movement, comma separated. Default walkforward,walkbackward,strafeleft,straferight. Other names are ignored. |
| Idle Name | What is reported when no movement key is held. Default idle. |
| Current Direction | Shows the direction in charge while the game runs. For watching, not setting. |


| Node | What it does |
| --- | --- |
| Press Direction (Name) | A key went down: its direction goes to the front and is now in charge. |
| Release Direction (Name) | A key came up: its direction is taken out. The newest key still held takes over, or Idle Name when none is. |
| Clear Directions | Forgets every held key. Use it when releases may have been missed, for example when a menu opens. |
| Get Current Direction | The newest held direction, or Idle Name. |
| Get Held Count | How many movement keys are held right now. |
| Direction Changed (signal) | Direction and Previous. Sent when the direction in charge changes, at most once a frame, from the component's own update. |

**Wiring it into the existing graph**

| Step | Do this |
| --- | --- |
| 1 | In On Action Pressed, pass Action Name to **Press Direction**. Names not in Directions are ignored, so it does not need its own Switch. |
| 2 | In On Action Released, do the same with **Release Direction**. |
| 3 | Handle **Direction Changed**: Set [sdirection] from Direction. The Update graph switches on sdirection and calls FMoveWalkForward, FMoveStrafeLeft and the rest; idle stops the player. |

Nothing is deleted. The press and release graphs keep writing their Boolean variables as before.
Why a variable as well as the signal: a signal's outputs only exist in the graph that received it. The Update graph cannot read Direction from Direction Changed, but it can read the variable that graph set.
