# A shot that hits at once (ray, not a bullet)
tags: hitscan, shoot, shot, gun, ray, bullet, muzzle, fire, damage, skip shooter, instant hit
about: Fire a ray from the muzzle that can't hit the shooter or the gun itself.
status: from the user's own working code (GameTokenSchematyc/GameTokenSchematyc.cpp)
---
A character can own more than one physical body (movement capsule, body proxies, the gun in the hand). Any of them can swallow the shot, so what belongs to the shooter goes on a skip list and the ray is cast again.

```cpp
bool CGunComponent::CastShot(const Vec3& origin, const Vec3& direction, EntityId shooterId, ray_hit& hit)
{
	IPhysicalEntity* skip[8];
	int skipCount = 0;
	IEntity* pShooter = gEnv->pEntitySystem->GetEntity(shooterId);
	if (pShooter != nullptr && pShooter->GetPhysics() != nullptr) skip[skipCount++] = pShooter->GetPhysics();
	if (m_pEntity->GetPhysics() != nullptr)                       skip[skipCount++] = m_pEntity->GetPhysics();

	for (int pass = 0; pass < 4; ++pass)
	{
		const int hits = gEnv->pPhysicalWorld->RayWorldIntersection(
			origin, direction * m_range, ent_all,
			rwi_stop_at_pierceable | rwi_colltype_any(geom_colltype_ray | geom_colltype0 | geom_colltype_player),
			&hit, 1, skipCount > 0 ? skip : nullptr, skipCount);
		if (hits <= 0) return false;
		IEntity* pHit = gEnv->pEntitySystem->GetEntityFromPhysics(hit.pCollider);
		if (pHit == nullptr || pHit != pShooter) return true;      // wall, terrain or somebody else
		if (skipCount >= 8) return false;
		skip[skipCount++] = hit.pCollider;                          // another part of the shooter: go on
	}
	return false;
}
```

What goes wrong:
- The damage must name the holder, not the gun: the gun has no team, so its hits count as neutral.
- Without `geom_colltype_player` the ray passes through living characters.
- Never put terrain on the skip list, see cryengine/physics/TerrainIsOneBody.
