# Entities near a point
tags: near, nearby, radius, proximity, queryproximity, box, find entities, around, explosion targets, search, all entities, within metres, range
about: Ask the entity grid for a box instead of walking every entity in the level.
status: names checked against the CRYENGINE 5.7 headers (IEntitySystem.h); written for this note, not run in a game
---
```cpp
SEntityProximityQuery query;
query.box = AABB(center - Vec3(radius), center + Vec3(radius));
gEnv->pEntitySystem->QueryProximity(query);

for (int i = 0; i < query.nCount; ++i)
{
	IEntity* pEntity = query.pEntities[i];
	if (pEntity == nullptr || pEntity == m_pEntity || pEntity->IsGarbage()) continue;
	if ((pEntity->GetWorldPos() - center).GetLengthSquared() > radius * radius) continue;   // box to sphere
	m_found.push_back(pEntity->GetId());
}
```

- Copy ids first, act afterwards. Spawning or removing inside the loop changes what the query points at.
- `query.pEntityClass` limits it to one class, `query.nEntityFlags` to entities with those flags.
- Entities with ENTITY_FLAG_NO_PROXIMITY are never in the result.
- For things with physics only, GetPhysicalEntitiesInBox or GetEntitiesInBox is the other way: cryengine/physics/WhoIsInside.
