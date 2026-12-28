# React to a collision
tags: collision, entity_event_collision, eventphyscollision, hit, impact, bump, impulse, contact, crash, sound on hit
about: Read who hit whom, where and how hard, and calm down the flood of events.
status: from the user's own working code (GameTokenSchematyc/GameTokenSchematyc.cpp)
---
```cpp
Cry::Entity::EventFlags CBumpComponent::GetEventMask() const { return ENTITY_EVENT_COLLISION; }

void CBumpComponent::ProcessEvent(const SEntityEvent& event)
{
	if (event.event != ENTITY_EVENT_COLLISION || event.nParam[0] == 0) return;
	const EventPhysCollision* pHit = reinterpret_cast<const EventPhysCollision*>(event.nParam[0]);
	const int self = gEnv->pEntitySystem->GetEntityFromPhysics(pHit->pEntity[1]) == m_pEntity ? 1 : 0;
	const int other = 1 - self;

	const float speed = (pHit->vloc[self] - pHit->vloc[other]).GetLength();     // m/s at the contact
	const float now = gEnv->pTimer->GetCurrTime();
	if (speed < m_minSpeed || now - m_lastHitTime < 0.2f) return;
	m_lastHitTime = now;
	IEntity* pOther = gEnv->pEntitySystem->GetEntityFromPhysics(pHit->pEntity[other]);   // null = world
}
```

- The event comes for both entities, and pEntity[0] is not always "me".
- A body lying on the ground sends contacts again and again. Use a lowest speed and a pause between two.
- Nothing arrives: static against static never collides, and the mask must hold ENTITY_EVENT_COLLISION.
- Don't spawn, remove or signal inside the event if you can wait for the next update.
