# 3.25 Climbing from code: Climbing from code: in detail
tags: climbing, from, code, logic-in-code, svfire, manual, cryengine
about: Every graph piece of chapter 1.17 has a C++ call, on CClimberComponent or CClimbPointComponent in Components/Climb.h.
status: reference (svfire manual v48)
---
## 3.25 Climbing from code: in detail
Every graph piece of chapter 1.17 has a C++ call, on CClimberComponent or CClimbPointComponent in Components/Climb.h. Chapter 6.11 lists every node with its full signature.

| Graph | C++ |
| --- | --- |
| Try Grab | `bool CClimberComponent::TryGrab();` |
| Pull Up | `bool CClimberComponent::PullUp();` |
| Drop | `bool CClimberComponent::Drop();` |
| Climb Move | `void CClimberComponent::ClimbMove(float right,` `float up);` |
| Can Grab | `bool CClimberComponent::CanGrab(` `Schematyc::ExplicitEntityId& climbPoint);` |
| Is Climbing | `bool CClimberComponent::IsClimbing() const;` |
| Get Climb State | `EClimbState CClimberComponent::GetClimbState() const;` |
| Get Climb Point | `Schematyc::ExplicitEntityId` `CClimberComponent::GetClimbPoint() const;` |
| Set / Get Grab Distance and the rest | `void CClimberComponent::SetGrabDistance(float v);` `float CClimberComponent::GetGrabDistance() const;` |
| Set / Get Climb Width and the rest | `void CClimbPointComponent::SetClimbWidth(float v);` `float CClimbPointComponent::GetClimbWidth() const;` |
| Signals: Ledge Grabbed and the rest | `struct IClimbListener;` `ClimbSignals::AddListener(this);` |
