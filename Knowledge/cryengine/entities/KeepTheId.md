# Keep the EntityId, never the IEntity pointer
tags: entityid, pointer, dangling, crash, getentity, isgarbage, invalid_entityid, removed, stored
about: An entity can be removed at any moment. A stored pointer to it is a crash waiting to happen.
status: from the user's own working code (Components/EntitySpawner.cpp)
---
```cpp
EntityId m_targetId = INVALID_ENTITYID;                               // member

IEntity* pTarget = gEnv->pEntitySystem->GetEntity(m_targetId);        // every time you need it
if (pTarget == nullptr || pTarget->IsGarbage()) { /* gone */ }
```

Throw the dead ones out of a list before counting:

```cpp
m_spawned.erase(std::remove_if(m_spawned.begin(), m_spawned.end(), [](EntityId id)
{
	const IEntity* pEntity = gEnv->pEntitySystem->GetEntity(id);
	return pEntity == nullptr || pEntity->IsGarbage();
}), m_spawned.end());
```

- The same goes for component pointers of **other** entities. GetComponent<T>() again when you need it.
- On a graph pin an entity is Schematyc::ExplicitEntityId: `static_cast<EntityId>(pin)` and `static_cast<Schematyc::ExplicitEntityId>(id)`.
