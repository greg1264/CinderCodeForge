# Is it in view? The angle to a thing
tags: look angle, facing, in view, fov, cone, dot, acos, in front, behind, angle between
about: The angle between where someone looks and where a thing is.
status: from the user's own working code (Components/InRange.cpp)
---
```cpp
Vec3 toPoint = MiddleOf(pAt) - eye;                                   // cryengine/physics/MiddleOfAnEntity
if (toPoint.GetLengthSquared() < 0.0001f) return true;
toPoint.Normalize();
const float cosAngle = clamp_tpl(forward.Dot(toPoint), -1.0f, 1.0f);  // clamp: 1.0000001 makes acos fail
return RAD2DEG(acos_tpl(cosAngle)) <= maxDegrees;
```

- eye and forward: for the player from the camera (cryengine/physics/RayFromCrosshair), for others GetWorldPos() and GetForwardDir().
- maxDegrees is to **one** side: 30 means a cone of 60.
- Faster in a loop: compare cosAngle with cos_tpl(DEG2RAD(maxDegrees)) and leave the acos out. A bigger cosine = nearer to the middle, which is also a good score for "what does he look at most".
