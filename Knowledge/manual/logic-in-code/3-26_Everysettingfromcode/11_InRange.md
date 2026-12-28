# 3.26 Every setting from code: In Range
tags: every, setting, from, code, logic-in-code, svfire, manual, cryengine
about: All read on the next check.
status: reference (svfire manual v48)
---
### In Range
All read on the next check. Enabled is only the starting value; SetInRangeEnabled turns checks on and off during play. **CInRangeComponent** in **Components/InRange.h**.

```cpp
pRange->SetRange(4.0f);
pRange->SetLineOfSight(true);
float distance = pRange->GetDistance();
```

| Setting | Set | Get |
| --- | --- | --- |
| Target Name | `SetTargetName(text)` | `GetTargetName()` |
| Range | `SetRange(float)` | `GetRange()` |
| Check Interval | `SetCheckInterval(float)` | `GetCheckInterval()` |
| Line Of Sight | `SetLineOfSight(bool)` | `GetLineOfSight()` |
| Eye Height | `SetEyeHeight(float)` | `GetEyeHeight()` |
| Target Height | `SetTargetHeight(float)` | `GetTargetHeight()` |
| Max Look Angle | `SetMaxLookAngle(float)` | `GetMaxLookAngle()` |
| Enabled | `SetStartEnabled(bool)` | `GetStartEnabled()` |
| Checking right now | `SetInRangeEnabled(bool)` | `IsInRangeEnabled()` |
