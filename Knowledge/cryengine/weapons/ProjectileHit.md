# A projectile that hits once and removes itself
tags: projectile, bullet, rocket, arrow, collision, hit, remove, lifetime, owner, damage, entity_event_collision, explode on hit, disappear
about: Handle the collision of a flying entity: ignore the owner, hit once, remove on the next update.
status: from the user's own working code (GameTokenSchematyc/GameTokenSchematyc.cpp)
---
```cpp
void CShotComponent::ProcessEvent(const SEntityEvent& event)
{
	if (event.event == ENTITY_EVENT_COLLISION)
	{
		if (m_hitProcessed || event.nParam[0] == 0) return;
		const EventPhysCollision* pCollision = reinterpret_cast<const EventPhysCollision*>(event.nParam[0]);
		IEntity* pA = gEnv->pEntitySystem->GetEntityFromPhysics(pCollision->pEntity[0]);
		IEntity* pB = gEnv->pEntitySystem->GetEntityFromPhysics(pCollision->pEntity[1]);
		IEntity* pOther = pA == m_pEntity ? pB : pA;          // null = terrain or a brush
		for (IEntity* p = pOther; p != nullptr; p = p->GetParent())
			if (p->GetId() == m_ownerEntityId) return;        // the shooter: fly on
		m_hitProcessed = true;
		OnHit(pOther, pCollision->pt, pCollision->n);
		m_pendingDestroy = true;                               // not here!
		return;
	}
	if (event.event == ENTITY_EVENT_UPDATE)
	{
		m_remainingLifetime -= event.fParam[0];
		if (m_pendingDestroy || m_remainingLifetime <= 0.0f)
			gEnv->pEntitySystem->RemoveEntity(m_pEntity->GetId());
	}
}
```

What goes wrong:
- Removing the entity inside the collision event: the physics and the hit signal are still using it. Set a flag, remove it in the next update.
- One impact sends several collision events. Without `m_hitProcessed` the target takes the damage two or three times.
- Only remove projectiles that were spawned. One placed in the level and removed in game mode breaks it in Sandbox.
- No collision at all: the mask in GetEventMask lacks ENTITY_EVENT_COLLISION, or the body has no physics.
