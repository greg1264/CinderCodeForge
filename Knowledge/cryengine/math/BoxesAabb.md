# Boxes: is a point inside?
tags: aabb, box, contains, inside, overlap, trigger box, obb, rotated box, iscontainpoint, expand
about: Test points against straight and turned boxes.
status: names checked against the CRYENGINE 5.7 headers (Cry_Geo.h); written for this note, not run in a game
---
```cpp
AABB box(center - halfSize, center + halfSize);
const bool inside = box.IsContainPoint(point);
const bool touching = box.IsIntersectBox(other);

AABB all;
all.Reset();                                   // empty; needed before the first Add
all.Add(pointA);
all.Add(otherBox);

// a box turned with the entity: bring the point into the entity's own space
const Vec3 local = m_pEntity->GetWorldTM().GetInverted().TransformPoint(point);
const bool insideTurned = fabs_tpl(local.x) <= half.x && fabs_tpl(local.y) <= half.y && fabs_tpl(local.z) <= half.z;
```

- An AABB never turns. For a door frame at 30 degrees use the second way.
- min must be smaller than max on every axis. A box built the wrong way round contains nothing.
- `AABB(ZERO)` is a real box at the origin and not an empty one. Adding to it pulls every box to the world's middle.
