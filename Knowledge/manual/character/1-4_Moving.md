# 1.4 Moving
tags: moving, character, svfire, manual, cryengine
about: Make held keys move the player, the way he is facing.
status: reference (svfire manual v48)
---

# 1.4 Moving
Make held keys move the player, the way he is facing.

> **Quick start**
> 1. Make one graph function per direction: **FMoveWalkForward**, **FMoveStrafeLeft**...
> 2. In it, get **Get Character Forward Direction** (or Right).
> 3. Multiply by the speed variable.
> 4. Hand it to **Character Controller: Set Velocity**.
> 5. Call the function from Update while its key is held.


> **Tip**
> Want the newest key in charge instead? Add **Move Direction Queue**. Wire Action Name into **Press** **Direction** and **Release Direction**, then use **Direction Changed**.


> **Common Mistake**
> Missed key releases, for example when a menu opens, leave a direction held. Call **Clear Directions** when the menu opens.


### It works if…

**It works if…**
- W moves the way the player faces.
- A slope or a knock never pushes him sideways.
- With the queue: hold A, press D, release D, and he goes back to A.

*Every setting and node is on the next pages: "1.4 Moving: in detail".*

## 1.4 Moving: in detail
Each direction has its own graph function: **FMoveWalkForward**, **FMoveWalkBackward**, **FMoveStrafeLeft** and **FMoveStrafeRight**. A function starts at **Begin** and ends at **Return**, so the update graph can call one without repeating its nodes.

### Facing comes from the component, not the graph
**Get Character Forward Direction** and **Get Character Right Direction** return the body's live horizontal direction with any tilt removed, so a slope or a knock cannot send the player sideways. **Build Character Move** **Direction** does both at once when you want to hand it a forward amount and a right amount and get one direction back.

### Player Mouse Yaw properties

| Property | Meaning |
| --- | --- |
| Sensitivity | Yaw degrees applied per unit of mouse X. |
| Invert | Reverses the horizontal direction. |
| Enabled | Turns mouse yaw off without removing the component. |
| Automatic Input | The component listens for mouse X itself. With this on, no graph wiring is needed for turning at all. |
| Drive Camera Pitch | Raw mouse Y is passed straight to the Local Camera Pitch component on the same entity. |
| Yaw Only | Rebuilds the body rotation from its Z angle alone, so body tilt from a slope or a collision can never reach the camera. |
| Action Map | Automatic yaw pauses while this action map is disabled, so the mouse stops turning the player while a menu is open. |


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

