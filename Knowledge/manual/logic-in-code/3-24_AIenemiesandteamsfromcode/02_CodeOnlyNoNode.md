# 3.24 AI enemies and teams from code: Code only: no node
tags: enemies, and, teams, from, code, logic-in-code, svfire, manual, cryengine
about: These are public, so C++ can call them, but no node runs them.
status: reference (svfire manual v48)
---
### Code only: no node
These are public, so C++ can call them, but no node runs them. A graph gets the same answer another way, mostly through a signal.

| C++ | What it does |
| --- | --- |
| `static bool CAISpawnZoneComponent::FindTeamFor(EntityId` `entityId, const Vec3& position, EGameplayTeam& outTeam);` | The team the zones would give that entity: the same answer the brain gets. False when no zone reaches it. With the zone's Debug Logging on it prints a claims line. |
| `bool CBasicAIBrainComponent::CanSee(IEntity* pTarget,` `bool useViewCone) const;` | The brain's own sight test: Search Radius and Line Of Sight, plus View Angle when useViewCone is true. |


| C++ | What it does |
| --- | --- |
| `bool CBasicAIBrainComponent::ReceiveAlert(EntityId` `targetId, EntityId fromId);` | Hands it one ally's alert. Taken only while the AI is on, has no target and is hostile to that target; then Basic AI Alerted is sent. |
| `bool CBasicAIWeaponComponent::IsWeaponSpawnPending()` `const; void` `CBasicAIWeaponComponent::RemoveSpawnedWeapon();` | True until the Weapon Class gun is in hand. Remove takes away only the gun it spawned, never one a graph attached. |
| `bool CTeamRaycastHitListenerComponent::ReceiveRaycastHit(` `EntityId attackerEntityId, float damage, const Vec3&` `hitPosition, const Vec3& hitNormal, float hitDistance);` | Lands a hit on this entity. True when the hit is hostile and taken, graph or no graph. |
| `static EGameplayRelationship` `CGameplayTeamComponent::Compare(EGameplayTeam first,` `EGameplayTeam second);` | Two teams against each other, with no entities: Neutral, Friendly or Hostile. |
