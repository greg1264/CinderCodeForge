# 3.25 Climbing from code: Climb Points from code
tags: climbing, from, code, logic-in-code, svfire, manual, cryengine
about: Climb Points from code (3.25 Climbing from code)
status: reference (svfire manual v48)
---
### Climb Points from code

```cpp
// Close every ladder while the alarm is on
for (CClimbPointComponent* pPoint : CClimbPointComponent::GetAll())
{
    if (pPoint->GetClimbMode() == EClimbMode::Ladder)
        pPoint->SetClimbPointEnabled(false);   // anyone on it drops
}
```

```cpp
// Where would the feet hang on this ledge?
if (CClimbPointComponent* pLedge = CClimbPointComponent::Find(ledgeId))
{
    const Vec3 hang = pLedge->ToWorld(pLedge->GetHangOffset());
}
```
