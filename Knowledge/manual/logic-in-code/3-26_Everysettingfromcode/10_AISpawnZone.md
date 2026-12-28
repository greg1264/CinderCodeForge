# 3.26 Every setting from code: AI Spawn Zone
tags: every, setting, from, code, logic-in-code, svfire, manual, cryengine
about: Spawn settings count from the next spawn; a group already out keeps what it has.
status: reference (svfire manual v48)
---
### AI Spawn Zone
Spawn settings count from the next spawn; a group already out keeps what it has. Claim Radius counts the next time an AI looks for its team. **CAISpawnZoneComponent** in **Components/AISpawnZone.h**.

```cpp
pZone->SetAIClass("BasicAI");
pZone->SetSpawnCount(6);
pZone->SetZoneTeam(EGameplayTeam::Team2);
pZone->SpawnAIGroup();
```

| Setting | Set | Get |
| --- | --- | --- |
| Enabled | `SetZoneEnabled(bool)` | `GetZoneEnabled()` |
| Team | `SetZoneTeam(EGameplayTeam)` | `GetZoneTeam()` |
| Claim Radius | `SetClaimRadius(float)` | `GetClaimRadius()` |
| AI Class | `SetAIClass(const char*)` | `GetAIClass()` |
| Count | `SetSpawnCount(int)` | `GetSpawnCount()` |
| Spawn Radius | `SetSpawnRadius(float)` | `GetSpawnRadius()` |
| Spawn Distance | `SetSpawnDistance(float)` | `GetSpawnDistance()` |
| Despawn Distance | `SetDespawnDistance(float)` | `GetDespawnDistance()` |
| Debug Logging | `SetDebugLogging(bool)` | `GetDebugLogging()` |
