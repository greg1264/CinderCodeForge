# GetPos is relative to the parent, GetWorldPos is not
tags: getpos, getworldpos, setpos, setworldtm, parent, child, local, world, transform, offset, matrix34
about: Which position call to use, and how to turn an offset into a world position and back.
status: from the user's own working code (Components/Door.cpp, Components/ProximityTrigger.cpp, Components/EntitySpawner.cpp)
---
- GetPos / SetPos / GetRotation / SetRotation / SetPosRotScale: **relative to the parent** (the same as world when there is none). Use them to move the entity itself: it keeps working when it is parented to something.
- GetWorldPos / GetWorldRotation / GetWorldTM / SetWorldTM: the world. Use them for distances, rays and spawning.

```cpp
const Vec3 inWorld = m_pEntity->GetWorldTM().TransformPoint(m_offset);                       // offset -> world
const Vec3 inMine  = m_pEntity->GetWorldTM().GetInverted().TransformPoint(worldPoint);       // world -> own space
const Vec3 forward = m_pEntity->GetWorldTM().GetColumn1();                                   // +Y is forward
const Vec3 up      = m_pEntity->GetWorldTM().GetColumn2();                                   // +Z is up
```

Sizes and offsets that must not change with the entity's scale: build the frame without it.

```cpp
const Matrix34 frame = Matrix34::Create(Vec3(1.0f), m_pEntity->GetWorldRotation(), m_pEntity->GetWorldPos());
```

What goes wrong: mixing the two (SetPos(GetWorldPos() + ...)) looks right until the entity gets a parent, then it jumps away.
