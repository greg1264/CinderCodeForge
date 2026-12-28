# 1.17 Climbing: From code
tags: climbing, character, svfire, manual, cryengine
about: How to use them is in chapter 3.25, and every node and signal with its full C++ call in 6.11.
status: reference (svfire manual v48)
---
### From code

| In the graph | In C++ |
| --- | --- |
| Try Grab | pClimber->TryGrab(), on CClimberComponent in Components/Climb.h |
| Climb Move | pClimber->ClimbMove(right, up) |
| Set Grab Distance | pClimber->SetGrabDistance(1.2f) |
| Set Climb Point Enabled | pPoint->SetClimbPointEnabled(false), on CClimbPointComponent |
| Ledge Grabbed and the other signals | Derive from IClimbListener and call ClimbSignals::AddListener(this) |

How to use them is in chapter 3.25, and every node and signal with its full C++ call in 6.11.
