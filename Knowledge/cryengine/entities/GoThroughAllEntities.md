# Loop over all entities
tags: iterator, getentityiterator, ientityitptr, loop, all entities, nearest, find by component
about: Walk every entity safely, and not change the world while doing it.
status: from the user's own working code (Components/NamedSignals.cpp, Components/Turret.cpp)
---
```cpp
std::vector<EntityId> targets;
IEntityItPtr pIt = gEnv->pEntitySystem->GetEntityIterator();
while (pIt && !pIt->IsEnd())
{
	IEntity* pEntity = pIt->Next();
	if (pEntity == nullptr || pEntity->IsGarbage()) continue;
	if (pEntity->GetComponent<CGameplayTeamComponent>() == nullptr) continue;
	targets.push_back(pEntity->GetId());
}
for (const EntityId id : targets) { /* now send signals, spawn, remove */ }
```

- **Collect first, act after.** A graph that reacts to a signal may spawn or remove entities, and that must not happen under the iterator.
- After acting on one, the next may be gone: GetEntity(id) again and check it.
- It walks the whole level: do it on a timer (cryengine/timing/CheckNowAndThen).
- For your own component type keep a registry (a static list that each component joins in Initialize and leaves in its destructor) and loop over that.
