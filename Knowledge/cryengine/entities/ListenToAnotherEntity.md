# Hear the events of another entity
tags: entity event listener, addeventlistener, ientityeventlistener, other entity, removed, watch entity, onentityevent
about: Get told when some other entity moves, hides or is removed.
status: names checked against the CRYENGINE 5.7 headers (IEntity.h); written for this note, not run in a game
---
```cpp
class CWatcherComponent final : public IEntityComponent, public IEntityEventListener
{
	virtual void OnEntityEvent(IEntity* pEntity, const SEntityEvent& event) override
	{
		if (event.event == ENTITY_EVENT_DONE) m_watchedId = INVALID_ENTITYID;     // it is being removed
	}

	void Watch(IEntity* pOther)
	{
		StopWatching();
		m_watchedId = pOther->GetId();
		pOther->AddEventListener(ENTITY_EVENT_DONE, this);
	}

	void StopWatching()
	{
		if (IEntity* pOther = gEnv->pEntitySystem->GetEntity(m_watchedId))
			pOther->RemoveEventListener(ENTITY_EVENT_DONE, this);
		m_watchedId = INVALID_ENTITYID;
	}

	virtual void OnShutDown() override { StopWatching(); }
	EntityId m_watchedId = INVALID_ENTITYID;
};
```

- Always remove the listener in OnShutDown. Otherwise the engine calls into a component that no longer exists.
- One AddEventListener per event; it takes a single event, not a mask.
- For "is it still there?" you need no listener. GetEntity(id) == nullptr says so.
