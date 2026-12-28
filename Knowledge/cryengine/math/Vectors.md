# Vec3: length, direction, dot and cross
tags: vec3, vector, dot, cross, length, normalize, direction, in front, behind, side, zero vector
about: The handful of vector operations most game code is made of.
status: names checked against the CRYENGINE 5.7 headers (Cry_Vector3.h); written for this note, not run in a game
---
```cpp
const Vec3 to = target - self;                       // points from self to target
const float distance = to.GetLength();
const Vec3 direction = to.GetNormalizedSafe(Vec3(0.0f, 1.0f, 0.0f));   // the fallback for a zero vector

const float ahead = direction.Dot(forward);          // 1 = straight ahead, 0 = beside, -1 = behind
const Vec3 right = forward.Cross(Vec3(0.0f, 0.0f, 1.0f));               // points to the right
const bool onTheRight = to.Dot(right) > 0.0f;

const Vec3 halfway = Vec3::CreateLerp(a, b, 0.5f);
const Vec3 bounced = Vec3::CreateReflection(speed, wallNormal);
const float flat = to.GetLength2D();                 // without the height
```

- Z is up, +Y is forward, +X is right.
- `GetNormalized()` of a zero vector gives nonsense numbers that end up in positions. Use GetNormalizedSafe or NormalizeSafe.
- `a | b` is also the dot product and `a % b` the cross product in Crytek's code. Write Dot and Cross, it reads better.
- `Vec3 v;` isn't zero. Write `Vec3 v(ZERO);`.
