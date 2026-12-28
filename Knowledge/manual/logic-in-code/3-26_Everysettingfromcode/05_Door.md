# 3.26 Every setting from code: Door
tags: every, setting, from, code, logic-in-code, svfire, manual, cryengine
about: Kind, angle, offsets and time act on the next movement frame.
status: reference (svfire manual v48)
---
### Door
Kind, angle, offsets and time act on the next movement frame. Start Open and Locked are read only when the game starts; during play call OpenDoor() and SetDoorLocked() instead. **CDoorComponent** in **Components/Door.h**.

```cpp
IEntity* pEntity = gEnv->pEntitySystem->FindEntityByName("door1");
if (CDoorComponent* pDoor = pEntity ? pEntity->GetComponent<CDoorComponent>() : nullptr)
{
    pDoor->SetOpenAngle(-110.0f);    // swing the other way
    pDoor->SetOpenTime(0.5f);
    pDoor->SetKeys("use,e");
    pDoor->OpenDoor();
}
```

| Setting | Set | Get |
| --- | --- | --- |
| Door Kind | `SetDoorKind(EDoorKind)` | `GetDoorKind()` |
| Open Angle | `SetOpenAngle(float)` | `GetOpenAngle()` |
| Hinge Offset | `SetHingeOffset(Vec3)` | `GetHingeOffset()` |
| Slide Offset | `SetSlideOffset(Vec3)` | `GetSlideOffset()` |
| Open Time | `SetOpenTime(float)` | `GetOpenTime()` |
| Start Open | `SetStartOpen(bool)` | `GetStartOpen()` |
| Locked | `SetStartLocked(bool)` | `GetStartLocked()` |
| Auto Close | `SetAutoClose(float)` | `GetAutoClose()` |
| Listen To Raycast | `SetListenToRaycast(bool)` | `GetListenToRaycast()` |
| Auto Toggle | `SetAutoToggle(bool)` | `GetAutoToggle()` |
| Raycast Name | `SetRaycastName(text)` | `GetRaycastName()` |
| Keys | `SetKeys(text)` | `GetKeys()` |
| Range Target | `SetRangeTarget(text)` | `GetRangeTarget()` |
| Use Range | `SetUseRange(float)` | `GetUseRange()` |
| Locked right now | `SetDoorLocked(bool)` | `IsDoorLocked()` |
