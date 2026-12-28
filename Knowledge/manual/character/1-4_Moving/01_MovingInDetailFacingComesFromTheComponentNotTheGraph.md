# 1.4 Moving: Moving: in detail, Facing comes from the component, not the graph
tags: moving, character, svfire, manual, cryengine
about: Each direction has its own graph function: FMoveWalkForward, FMoveWalkBackward, FMoveStrafeLeft and FMoveStrafeRight.
status: reference (svfire manual v48)
---
## 1.4 Moving: in detail
Each direction has its own graph function: **FMoveWalkForward**, **FMoveWalkBackward**, **FMoveStrafeLeft** and **FMoveStrafeRight**. A function starts at **Begin** and ends at **Return**, so the update graph can call one without repeating its nodes.

### Facing comes from the component, not the graph
**Get Character Forward Direction** and **Get Character Right Direction** return the body's live horizontal direction with any tilt removed, so a slope or a knock cannot send the player sideways. **Build Character Move** **Direction** does both at once when you want to hand it a forward amount and a right amount and get one direction back.
