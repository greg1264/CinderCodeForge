# Can A see B? A ray that skips both
tags: line of sight, see, visible, ray, raycast, rayworldintersection, skip list, wall, blocked, eye height, target, sight
about: Cast a ray between two entities that isn't stopped by either of them.
status: from the user's own working code (Components/InRange.cpp, Components/Turret.cpp)
---
```cpp
const Vec3 eye = pFrom->GetWorldPos() + Vec3(0.0f, 0.0f, eyeHeight);      // origin is at the feet
const Vec3 aim = pTarget->GetWorldPos() + Vec3(0.0f, 0.0f, targetHeight);
const Vec3 ray = aim - eye;                                                 // direction AND length
if (ray.GetLengthSquared() < 0.0001f) return true;

IPhysicalEntity* skipList[2];
int skipCount = 0;
if (IPhysicalEntity* p = pFrom->GetPhysics())   skipList[skipCount++] = p;
if (IPhysicalEntity* p = pTarget->GetPhysics()) skipList[skipCount++] = p;

ray_hit hit;
const int hitCount = gEnv->pPhysicalWorld->RayWorldIntersection(
	eye, ray, ent_all,
	rwi_stop_at_pierceable | rwi_colltype_any(geom_colltype_ray | geom_colltype0 | geom_colltype_player),
	&hit, 1, skipCount > 0 ? skipList : nullptr, skipCount);
return hitCount <= 0;   // nothing in between
```

- The second argument is direction times length, not an end point.
- Only walls may hide things: use `ent_terrain | ent_static` with `rwi_stop_at_pierceable`. People and loose objects then never block the view.
- The looker's held weapon and other children have physics of their own: add GetChild(i)->GetPhysics() to the skip list.
- A ray is the dear part: check distance, type and angle first.
