# Turn around a hinge or pivot that isn't the origin
tags: rotate, rotation, hinge, pivot, swing, door, lid, lever, angle, degrees, quat
about: Swing an entity about a point of its own: rotation and position change together.
status: from the user's own working code (Components/Door.cpp)
---
SetRotation turns round the entity's origin. For any other pivot, move the entity as well so that the pivot stays where it is:

```cpp
// hingeOffset: the pivot in the entity's own space
const Vec3 hinge = m_closedPos + m_closedRot * m_hingeOffset;
const Quat rotation = m_closedRot * Quat::CreateRotationZ(DEG2RAD(m_openAngle) * t);
const Vec3 position = hinge - rotation * m_hingeOffset;
m_pEntity->SetPosRotScale(position, rotation, m_closedScale);
```

- Angles in Properties are degrees, the engine wants radians: DEG2RAD going in, RAD2DEG coming out.
- `start * turn` turns about the entity's own axis, `turn * start` about the world's.
- For endless spinning, multiply on every frame and call rotation.Normalize(), or it slowly shears:

```cpp
Quat rotation = m_pEntity->GetRotation() * Quat::CreateRotationAA(DEG2RAD(step), m_axis.GetNormalized());
rotation.Normalize();
m_pEntity->SetRotation(rotation);
```

- An axis of 0,0,0 can't be normalized: check GetLengthSquared() first and warn once.
