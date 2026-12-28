# What is the player looking at?
tags: crosshair, camera, view, look at, raycast, ray, use, interact, aim, screen centre, getviewcamera, what the player looks at, from the camera
about: A ray from the camera being drawn, so it matches the crosshair.
status: from the user's own working code (Components/InRange.cpp, Components/InPlayerSight.cpp)
---
```cpp
const CCamera& camera = gEnv->pSystem->GetViewCamera();
const Vec3 eye = camera.GetPosition();
Vec3 forward = camera.GetMatrix().GetColumn1();
forward.NormalizeSafe(Vec3(0.0f, 1.0f, 0.0f));

IPhysicalEntity* pSkip = m_pEntity->GetPhysics();   // the player himself
ray_hit hit;
const int hitCount = gEnv->pPhysicalWorld->RayWorldIntersection(
	eye, forward * m_range, ent_all,
	rwi_stop_at_pierceable | rwi_colltype_any(geom_colltype_ray | geom_colltype0 | geom_colltype_player),
	&hit, 1, pSkip != nullptr ? &pSkip : nullptr, pSkip != nullptr ? 1 : 0);
if (hitCount > 0)
{
	// hit.pt = where, hit.n = the surface's direction, hit.dist = how far, hit.pCollider = whose physics
}
```

- The entity's own forward (GetForwardDir) is not where the player looks: it has no up and down.
- In third person the camera is behind the player: a wall between camera and player is hit first. Measure the use range from the player, not from the camera.
- Without geom_colltype_player in the flags the ray goes through characters.

Next: cryengine/physics/EntityFromRayHit.
