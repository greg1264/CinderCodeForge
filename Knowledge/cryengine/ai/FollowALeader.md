# A companion that follows
tags: follow, companion, leader, escort, ally, pet, stay close, squad
about: Set off a bit later than you stop, and look the leader up again when he is gone.
status: from the user's own working code (GameTokenSchematyc/GameTokenSchematyc.cpp)
---
```cpp
IEntity* CFollowComponent::Leader()
{
	IEntity* pLeader = gEnv->pEntitySystem->GetEntity(m_leaderId);
	if (pLeader != nullptr) return pLeader;
	m_lookupTimer -= m_frameTime;
	if (m_lookupTimer > 0.0f) return nullptr;
	m_lookupTimer = 1.0f;                                       // a name search once a second is enough
	pLeader = gEnv->pEntitySystem->FindEntityByName(m_leaderName.c_str());
	m_leaderId = pLeader != nullptr ? pLeader->GetId() : INVALID_ENTITYID;
	return pLeader;
}
```

- Go when the distance is above Follow Distance + 1 m, stop at Follow Distance. See cryengine/ai/StopAndStartMargin.
- Keep the EntityId, not the pointer: the leader can die or be respawned.
- A fight comes first. Following only starts from calm actions and is dropped when a target turns up.
- Far behind (over 30 m, out of view): put the companion near the leader instead of letting it run after him for minutes.
