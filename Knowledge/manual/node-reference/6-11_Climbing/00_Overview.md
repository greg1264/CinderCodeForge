# 6.11 Climbing
tags: climbing, node-reference, svfire, manual, cryengine
about: Climb Point and Climber: every node and signal, with the C++ that runs it.
status: reference (svfire manual v48)
---
# 6.11 Climbing
Climb Point and Climber: every node and signal, with the C++ that runs it.

> **Quick start**
> 1. **Climb Point** goes on its own entity, one per ledge or ladder. Its nodes are Set and Get pairs.
> 2. **Climber** goes on the player. Its nodes grab, move and let go, and its signals report each step.
> 3. In C++: CClimbPointComponent and CClimberComponent in **Components/Climb.h**. Signals: IClimbListener.


> **Tip**
> Can Grab costs one search, so it is fine to call every frame for a "Press E to climb" prompt.


> **Common Mistake**
> Calling Climb Move only on key press. It holds the value until the next call, so send 0 on release or the player keeps climbing.


### It works if…

**It works if…**
- Try Grab gives Grabbed true when the Climber's Debug Draw says (in reach).
- Get Climb State reads Hanging while hanging, and None once on top.

*Every setting and node is on the next pages: "6.11 Climbing: in detail".*
