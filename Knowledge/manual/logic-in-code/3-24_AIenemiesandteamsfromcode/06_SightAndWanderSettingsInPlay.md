# 3.24 AI enemies and teams from code: Sight and wander settings in play
tags: enemies, and, teams, from, code, logic-in-code, svfire, manual, cryengine
about: Each of these has a Set and a Get node, and the same pair in C++.
status: reference (svfire manual v48)
---
### Sight and wander settings in play
Each of these has a Set and a Get node, and the same pair in C++. As with every Set node, a change made in game mode goes back when game mode ends. Values below 0 become 0, and View Angle stays between 0 and 360.

| Setting | C++ (CBasicAIBrainComponent unless named) |
| --- | --- |
| View Angle | `SetAiBrainViewAngle(float) / GetAiBrainViewAngle()` |
| Line Of Sight | `SetAiBrainLineOfSight(bool) / GetAiBrainLineOfSight()` |
| Eye Height | `SetAiBrainEyeHeight(float) / GetAiBrainEyeHeight()` |


| Setting | C++ (CBasicAIBrainComponent unless named) |
| --- | --- |
| Forget After | `SetAiBrainForgetAfter(float) / GetAiBrainForgetAfter()` |
| Alert Radius | `SetAiBrainAlertRadius(float) / GetAiBrainAlertRadius()` |
| Wander Radius, Speed, Pause | `SetAiBrainWanderRadius(float), SetAiBrainWanderSpeed(float),` `SetAiBrainWanderPause(float), and a Get for each` |
| Team Raycast Hits | `CAdvancedWeaponComponent::` `SetAdvancedWeaponTeamRaycastHits(bool) /` `GetAdvancedWeaponTeamRaycastHits()` |


```cpp
// Night falls: a narrow view, a short memory, and the group stays near home
pBrain->SetAiBrainViewAngle(90.0f);
pBrain->SetAiBrainForgetAfter(3.0f);
pBrain->SetAiBrainWanderRadius(8.0f);
const bool blocked = pBrain->GetAiBrainLineOfSight();  // true: terrain and statics hide
```
