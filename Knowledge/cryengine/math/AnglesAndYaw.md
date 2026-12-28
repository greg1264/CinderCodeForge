# Ang3, degrees and radians
tags: ang3, yaw, pitch, roll, euler, degrees, radians, deg2rad, rad2deg, angle, wrap
about: Read and build rotations from angles without mixing up the units.
status: names checked against the CRYENGINE 5.7 headers (Cry_Quat.h, Cry_Math.h); written for this note, not run in a game
---
```cpp
const Ang3 angles(pEntity->GetRotation());           // radians: x = pitch, y = roll, z = yaw
const float yawDegrees = RAD2DEG(angles.z);

const Quat rotation = Quat::CreateRotationXYZ(Ang3(DEG2RAD(pitch), DEG2RAD(roll), DEG2RAD(yaw)));
const Quat onlyYaw = Quat::CreateRotationZ(DEG2RAD(yaw));
```

- The engine works in radians, properties are read in degrees. Convert in one place, right where the property is used.
- `Ang3(DEG2RAD(m_rotationDegrees))` works with a whole Vec3.
- Don't add to angles frame after frame by reading them back: near 90 degrees pitch they flip. Keep your own yaw and pitch as members and build the rotation from them.
- The camera uses another order: CCamera::CreateOrientationYPR takes yaw in x, pitch in y, roll in z.
