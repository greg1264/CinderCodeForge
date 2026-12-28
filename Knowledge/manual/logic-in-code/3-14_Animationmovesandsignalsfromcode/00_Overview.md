# 3.14 Animation, moves and signals from code
tags: animation, moves, and, signals, from, code, logic-in-code, svfire, manual, cryengine
about: Drive animation and the move queue from your own component.
status: reference (svfire manual v48)
---
# 3.14 Animation, moves and signals from code
Drive animation and the move queue from your own component.

> **Quick start**
> 1. Include **AnimationQueue.h** and **MoveDirectionQueue.h**.
> 2. On **GameplayStarted**, GetComponent both and keep the pointers.
> 3. Keys: **PressDirection** and **ReleaseDirection**.
> 4. Update: **PlayFromSet(GetCurrentDirection())**.
> 5. Weapon change: **UseAnimationSet("sword")**.


> **Tip**
> PlayFromSet is safe to call every frame. It leaves a clip alone while it is still playing.


> **Common Mistake**
> Looking components up in Initialize can return null: they may not exist yet. Wait for GameplayStarted.


### It works if…

**It works if…**
- The walk follows the key held, and attacks play once.

*Every setting and node is on the next pages: "3.14 Animation, moves and signals from code: in detail".*
