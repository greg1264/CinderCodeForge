# 3.24 AI enemies and teams from code: AI enemies and teams from code: in detail
tags: enemies, and, teams, from, code, logic-in-code, svfire, manual, cryengine
about: Every graph piece of chapter 1.16 has a C++ call.
status: reference (svfire manual v48)
---
## 3.24 AI enemies and teams from code: in detail
Every graph piece of chapter 1.16 has a C++ call. Component nodes are public functions on their component; the global ones are in GlobalNodes.h with the rest (chapter 3.21). Chapter 6.5 lists every AI node with its full signature.

| Graph | C++ |
| --- | --- |
| Gameplay Teams::Set Entity Team | `bool Nodes::GameplayTeams::SetEntityTeam(EntityId entity,` `EGameplayTeam team);` |
| Gameplay Teams::Get Entity Team | `EGameplayTeam Nodes::GameplayTeams::GetEntityTeam(EntityId entity);` |
| Set Gameplay Team | `void CGameplayTeamComponent::SetTeam(EGameplayTeam team);` |
| Spawn AI Group | `int32 CAISpawnZoneComponent::SpawnAIGroup();` |
| Despawn AI Group | `void CAISpawnZoneComponent::DespawnAIGroup();` |
| Set Zone Team | `void CAISpawnZoneComponent::SetZoneTeam(EGameplayTeam team);` |
| Set Basic AI Target | `bool CBasicAIBrainComponent::SetTarget(const` `Schematyc::ExplicitEntityId& entity);` |
| Alert Basic AI Allies | `int32 CBasicAIBrainComponent::AlertAllies();` |
| Set Basic AI Enabled | `void CBasicAIBrainComponent::SetEnabled(bool enabled);` |
| Set / Get AI Brain View Angle and the rest | `void CBasicAIBrainComponent::SetAiBrainViewAngle(float v);` `float CBasicAIBrainComponent::GetAiBrainViewAngle() const;` |
| Get Basic AI Weapon | `Schematyc::ExplicitEntityId` `CBasicAIWeaponComponent::GetAiWeaponEntity() const;` |
| Send Last Team Raycast Hit | `bool CScreenRaycastComponent::SendLastTeamRaycastHit(float damage);` |
| Input::Set Player Input Enabled | `bool Nodes::Input::SetPlayerInputEnabled(const char* actionMap, bool` `enabled);` |
| Signals: Target Found, Team Raycast Hit and the rest | `struct IAISignalListener; AISignals::AddListener(this);` |
