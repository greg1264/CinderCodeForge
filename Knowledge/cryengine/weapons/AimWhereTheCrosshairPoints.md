# The gun shoots beside the crosshair
tags: aim, crosshair, muzzle, camera ray, parallax, third person, shoot direction, converge, aim point, bullets, miss, beside the crosshair
about: Find the point under the crosshair with the camera, then aim the muzzle at that point.
status: from the user's own working code (GameTokenSchematyc/GameTokenSchematyc.cpp)
---
The camera and the muzzle stand in different places. Firing along the camera direction from the muzzle misses by that distance. So: camera ray first, then muzzle to the point it found.

```cpp
const CCamera& camera = gEnv->pSystem->GetViewCamera();
const Vec3 eye = camera.GetPosition();
const Vec3 look = camera.GetViewdir();
Vec3 aimPoint = eye + look * m_range;                       // nothing hit: far away, straight ahead

ray_hit hit;
const int hits = gEnv->pPhysicalWorld->RayWorldIntersection(eye, look * m_range, ent_all,
	rwi_stop_at_pierceable | rwi_colltype_any(geom_colltype_ray | geom_colltype0 | geom_colltype_player),
	&hit, 1, skipCount > 0 ? skip : nullptr, skipCount);
if (hits > 0 && hit.dist >= m_aimMinRange) aimPoint = hit.pt;

const Vec3 shotDirection = (aimPoint - muzzle).GetNormalizedSafe(look);
```

What goes wrong:
- In third person the camera stands behind the character. A hit closer than `m_aimMinRange` lies behind the muzzle and turns the shot backwards, so near hits don't count.
- The skip list needs the player and the gun, or the ray stops at the back of the player's head.
- A turret has no camera: give the direction from outside instead of reading the view camera.
