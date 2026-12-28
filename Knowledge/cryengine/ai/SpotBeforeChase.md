# See the player only in front and in sight
tags: view angle, field of view, cone, notice, detect, sight, stealth, behind, vision, forget target
about: Distance first, then angle, then the ray, and forget a lost target only after a while.
status: from the user's own working code (GameTokenSchematyc/GameTokenSchematyc.cpp)
---
```cpp
bool CanSpot(IEntity* pSelf, IEntity* pOther, float range, float viewAngleDegrees)
{
	const Vec3 to = pOther->GetWorldPos() - pSelf->GetWorldPos();
	const float distanceSq = to.GetLengthSquared();
	if (distanceSq > range * range) return false;                              // cheapest check first
	const Vec3 forward = pSelf->GetForwardDir();
	const float cosHalf = cosf(DEG2RAD(viewAngleDegrees * 0.5f));
	if (to.GetNormalizedSafe(forward).Dot(forward) < cosHalf) return false;     // behind or beside
	return HasLineOfSight(pSelf, pOther);                                        // the ray last
}
```

- Spotting needs the angle. Keeping a target doesn't: once seen it is tracked in every direction, or the player shakes the AI off by stepping sideways.
- Out of sight is not forgotten: count `m_timeSinceSeen` and drop the target after a few seconds. A tree must not end the fight.
- Only walls hide people: cast the ray with `ent_terrain | ent_static`.
- Search 3 or 4 times a second, not every frame. See cryengine/physics/LineOfSight for the ray.
