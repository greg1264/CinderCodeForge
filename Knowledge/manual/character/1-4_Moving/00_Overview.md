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
