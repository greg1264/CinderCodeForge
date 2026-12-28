# From a ray hit to the entity and its component
tags: ray hit, pcollider, getentityfromphysics, entity, component, hit, parent, damage, character capsule
about: Get the entity that was hit, also for character capsules, and find a component on it or on what it belongs to.
status: from the user's own working code (Components/PlayerAbilities.cpp)
---
```cpp
IEntity* ResolveEntity(IPhysicalEntity* pCollider)
{
	if (pCollider == nullptr) return nullptr;
	if (IEntity* pEntity = gEnv->pEntitySystem->GetEntityFromPhysics(pCollider)) return pEntity;
	// Character Controller capsules aren't always returned by it: match the physics pointer.
	IEntityItPtr pIt = gEnv->pEntitySystem->GetEntityIterator();
	while (pIt && !pIt->IsEnd())
	{
		IEntity* pCandidate = pIt->Next();
		if (pCandidate != nullptr && pCandidate->GetPhysics() == pCollider) return pCandidate;
	}
	return nullptr;   // terrain or a brush: world geometry has no entity
}
```

The part that was hit is often a child (a held gun, a door handle, a wheel). Walk up for the component you want:

```cpp
for (IEntity* p = pHit; p != nullptr; p = p->GetParent())
	if (CDoorComponent* pDoor = p->GetComponent<CDoorComponent>())
		return pDoor;
```

- nullptr is normal: check it. "Hit something" and "hit an entity" are two different things.
- To skip your own body when a second proxy of it is hit, add hit.pCollider to the skip list and cast again (at most a few times).
