# 3.25 Climbing from code: Settings in play
tags: climbing, from, code, logic-in-code, svfire, manual, cryengine
about: Each setting has a Set and a Get node, and the same pair in C++.
status: reference (svfire manual v48)
---
### Settings in play
Each setting has a Set and a Get node, and the same pair in C++. A change made in game mode goes back when game mode ends. Values below 0 become 0, and Grab Angle stays between 0 and 180. A public member you write yourself, such as m_grabDistance, is not put back.

| Setting | C++ (CClimberComponent) |
| --- | --- |
| Enabled | `SetClimberEnabled(bool) / GetClimberEnabled()` |
| Auto Grab Ledges | `SetAutoGrabLedges(bool) / GetAutoGrabLedges()` |
| Auto Grab On Ground | `SetAutoGrabOnGround(bool) / GetAutoGrabOnGround()` |
| Keyboard Input | `SetKeyboardInput(bool) / GetKeyboardInput()` |
| Block Action Map | `SetBlockActionMap(const Schematyc::CSharedString&)` `/ GetBlockActionMap()` |
| Grab Distance, Grab Angle | `SetGrabDistance(float), SetGrabAngle(float)` `and their Gets` |
| Attach Time | `SetAttachTime(float) / GetAttachTime()` |
| Shimmy Speed, Ladder Speed | `SetShimmySpeed(float), SetLadderSpeed(float)` `and their Gets` |
| Climb Over Time, Climb Down Time | `SetClimbOverTime(float), SetClimbDownTime(float)` `and their Gets` |
| Up Climbs Over, Down Exits Ladder | `SetUpClimbsOver(bool), SetDownExitsLadder(bool)` `and their Gets` |
| Regrab Delay | `SetRegrabDelay(float) / GetRegrabDelay()` |
| Freeze Mouse Yaw | `SetFreezeMouseYaw(bool) / GetFreezeMouseYaw()` |
| Keep Collider | `SetKeepCollider(bool) / GetKeepCollider()` |
| Debug Draw | `SetClimberDebugDraw(bool) / GetClimberDebugDraw()` |

Freeze Mouse Yaw takes effect at once, even mid climb. Keep Collider and Block Action Map take effect at the next grab.

| Setting | C++ (CClimbPointComponent) |
| --- | --- |
| Enabled | `SetClimbPointEnabled(bool) / GetClimbPointEnabled()` |
| Climb Mode | `SetClimbMode(EClimbMode) / GetClimbMode()` |
| Width, Height | `SetClimbWidth(float), SetClimbHeight(float)` `and their Gets` |
| Hang Offset, Climb Over Offset | `SetHangOffset(const Vec3&), SetClimbOverOffset(const Vec3&)` `and their Gets` |
| Allow Climb Over, Allow Climb Down | `SetAllowClimbOver(bool), SetAllowClimbDown(bool)` `and their Gets` |
| Debug Draw | `SetClimbPointDebugDraw(bool) / GetClimbPointDebugDraw()` |
