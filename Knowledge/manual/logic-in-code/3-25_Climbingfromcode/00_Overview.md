# 3.25 Climbing from code
tags: climbing, from, code, logic-in-code, svfire, manual, cryengine
about: The same climbing in C++: grab, move, let go, change settings, and hear every signal.
status: reference (svfire manual v48)
---
# 3.25 Climbing from code
The same climbing in C++: grab, move, let go, change settings, and hear every signal.

> **Quick start**
> 1. Include **Components/Climb.h**.
> 2. Get the Climber from the player: **GetComponent<CClimberComponent>()**, and check it is not nullptr.
> 3. Call **TryGrab()**, **PullUp()**, **Drop()** or **ClimbMove(right, up)**, the same as the nodes.
> 4. Change a setting with its setter, such as **SetGrabDistance(1.2f)**. It goes back when game mode ends.
> 5. Hear the signals: derive from **IClimbListener**, override the ones you need, and call **ClimbSignals::AddListener(this)**.


> **Tip**
> **CClimbPointComponent::GetAll()** lists every Climb Point in the level, and **Find(id)** gets the one on an entity: no entity search needed.


> **Common Mistake**
> Forgetting **ClimbSignals::RemoveListener(this)** in the destructor. The list keeps the pointer, so the next climb signal calls an object that is gone and the game crashes.


### It works if…

**It works if…**
- TryGrab() returns true and your OnLedgeGrabbed() runs on the next frame.
- IsClimbing() stays true until OnPullUpDone(), OnLadderExited() or OnClimbDropped().
- A value you Set is back to its Properties value after leaving game mode.

*Every setting and node is on the next pages: "3.25 Climbing from code: in detail".*
