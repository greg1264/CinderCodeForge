# Entity links made in Sandbox
tags: link, entity link, getentitylinks, connect entities, pick target, reference, target entity, named link
about: Read the named links the level designer draws from one entity to another.
status: names checked against the CRYENGINE 5.7 headers (IEntity.h); written for this note, not run in a game
---
```cpp
for (IEntityLink* pLink = m_pEntity->GetEntityLinks(); pLink != nullptr; pLink = pLink->next)
{
	if (strcmp(pLink->name, "target") != 0) continue;
	if (IEntity* pTarget = gEnv->pEntitySystem->GetEntity(pLink->entityId))
		m_targets.push_back(pTarget->GetId());
}
```

- Links survive renaming, a name typed into a property doesn't. Better than a "Target Name" property when both entities stand in the level.
- Read them at Begin, not in Initialize: the other entity may not exist yet while the level loads.
- They are for entities placed in the editor. For spawned ones pass the EntityId in a function.
- Entity ids change from one start to the next. Never write one into a file; use the GUID or the name.
