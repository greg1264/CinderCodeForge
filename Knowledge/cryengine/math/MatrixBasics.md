# Matrix34: position, rotation and scale in one
tags: matrix34, transform, local to world, world to local, transformpoint, transformvector, inverse, scale, translation
about: Go from local to world and back, and take a matrix apart.
status: names checked against the CRYENGINE 5.7 headers (Cry_Matrix34.h); written for this note, not run in a game
---
```cpp
const Matrix34& world = pEntity->GetWorldTM();
const Vec3 muzzle = world.TransformPoint(Vec3(0.0f, 0.8f, 0.1f));       // a point: position counts
const Vec3 forward = world.TransformVector(Vec3(0.0f, 1.0f, 0.0f));     // a direction: position doesn't
const Vec3 local = world.GetInverted().TransformPoint(worldPoint);

const Matrix34 built = Matrix34::Create(scale, rotation, position);      // Vec3, Quat, Vec3
const Vec3 position = world.GetTranslation();
const Vec3 right = world.GetColumn0(), front = world.GetColumn1(), up = world.GetColumn2();
```

- `parent * child` in this order: first the child's own transform, then the parent's.
- With a scaled entity the columns aren't of length 1. Normalize them before you use them as directions.
- `Quat(world)` from a scaled matrix is wrong. Take `pEntity->GetWorldRotation()`, or orthonormalize first.
- GetInvertedFast is only for matrices without scale.
