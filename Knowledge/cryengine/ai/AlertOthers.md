# One AI warns the others
tags: alert, warn, group, squad, alarm, help, call friends, shared target
about: Pass on a target to friends nearby without alarming the whole map.
status: from the user's own working code (GameTokenSchematyc/GameTokenSchematyc.cpp)
---
```cpp
void CGuardComponent::AlertFriends(EntityId targetId)          // only when it saw the target itself
{
	const float radiusSq = m_alertRadius * m_alertRadius;
	for (CGuardComponent* pOther : AllGuards())
	{
		if (pOther == this || pOther->HasTarget()) continue;
		if ((pOther->GetEntity()->GetWorldPos() - m_pEntity->GetWorldPos()).GetLengthSquared() > radiusSq) continue;
		pOther->ReceiveAlert(targetId);
	}
}

void CGuardComponent::ReceiveAlert(EntityId targetId)
{
	m_targetId = targetId;
	m_timeSinceSeen = 0.0f;       // counts as just seen, so it has time to get there
}                                 // and it does NOT call AlertFriends
```

- An alerted AI never passes the alert on. Otherwise one sighting wakes every AI in the level, one after another.
- Check the team first, or enemies warn each other's victims.
- Keep a static list that components join in Initialize and leave in OnShutDown. That is much cheaper than walking all entities.
