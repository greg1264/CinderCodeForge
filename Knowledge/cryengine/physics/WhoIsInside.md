# Which entities are in a box or a sphere
tags: trigger, area, proximity, zone, inside, overlap, box, sphere, getentitiesinbox, enter, leave, radius, explosion
about: Find entities in a volume with physics, then test the exact shape.
status: from the user's own working code (Components/ProximityTrigger.cpp, Components/RadialGravity.cpp)
---
```cpp
IPhysicalEntity** pList = nullptr;
const int types = ent_living | ent_rigid | ent_sleeping_rigid | ent_independent;   // + ent_static when asked for
const int count = gEnv->pPhysicalWorld->GetEntitiesInBox(box.min, box.max, pList, types);
for (int i = 0; i < count && pList != nullptr; ++i)
{
	IEntity* pEntity = gEnv->pEntitySystem->GetEntityFromPhysics(pList[i]);
	if (pEntity == nullptr || pEntity == m_pEntity) continue;
	// the query is a box round the shape: test the shape itself
	if (PointInside(MiddleOf(pEntity))) Consider(pEntity);
}
```

A turned box: bring the point into its own space, then compare with half the size.

```cpp
const Vec3 local = frame.GetInverted().TransformPoint(worldPoint) - m_offset;
const Vec3 half = m_size * 0.5f;
return fabs_tpl(local.x) <= half.x && fabs_tpl(local.y) <= half.y && fabs_tpl(local.z) <= half.z;
```

What goes wrong:
- A big radius: "too many cells requested", and the query finds **nothing**. For something planet sized walk the entity iterator and measure distances.
- The player has no physics while he rides a vehicle: add him by hand.
- Your own children are in the box too: skip everything whose parent chain has m_pEntity.
- pList belongs to the engine: don't delete it, don't keep it after this call.

Enter and leave signals: cryengine/signals/OnlyWhenItChanges.
