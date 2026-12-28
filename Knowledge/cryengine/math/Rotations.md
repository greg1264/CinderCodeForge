# Quat: turn, combine, blend
tags: quat, quaternion, rotation, rotate, slerp, nlerp, combine, inverse, look at, local axis
about: Build, combine and blend rotations, and which side to multiply on.
status: names checked against the CRYENGINE 5.7 headers (Cry_Quat.h); written for this note, not run in a game
---
```cpp
Quat rotation = Quat::CreateRotationZ(DEG2RAD(90.0f));
rotation = Quat::CreateRotationAA(angle, axis);              // round any axis (normalized)
rotation = Quat::CreateRotationVDir(direction);              // +Y looks along direction (normalized)
rotation = Quat::CreateRotationV0V1(from, to);               // turns one direction into the other

const Quat worldTurn = turn * current;                       // turn round the WORLD axis
const Quat localTurn = current * turn;                       // turn round the object's OWN axis
const Vec3 worldOffset = rotation * localOffset;
const Vec3 localPoint = rotation.GetInverted() * (worldPoint - position);

Quat smooth = Quat::CreateNlerp(current, wanted, clamp_tpl(speed * frameTime, 0.0f, 1.0f));
smooth.Normalize();
```

- Multiplying on the wrong side: the plane rolls round the world instead of round itself.
- Normalize after many small steps. Otherwise the object slowly grows or gets skewed.
- `Quat q;` isn't "no rotation". Write `Quat q(IDENTITY);`.
- CreateRotationVDir with a zero vector gives garbage. Check the length first.
