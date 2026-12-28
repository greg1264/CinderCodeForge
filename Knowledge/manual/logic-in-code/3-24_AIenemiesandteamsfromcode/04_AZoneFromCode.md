# 3.24 AI enemies and teams from code: A zone from code
tags: enemies, and, teams, from, code, logic-in-code, svfire, manual, cryengine
about: Find the zone's entity and get its component.
status: reference (svfire manual v48)
---
### A zone from code
Find the zone's entity and get its component. SpawnAIGroup() returns how many it spawned, and 0 while its group is already out: with Spawn Distance 0 the zone spawned it at game start. Set Zone Team counts for AIs claimed or spawned after it.

```cpp
#include "Components/AISpawnZone.h"
```

```cpp
IEntity* pZoneEntity = gEnv->pEntitySystem->FindEntityByName("zone_north");
CAISpawnZoneComponent* pZone = pZoneEntity
    ? pZoneEntity->GetComponent<CAISpawnZoneComponent>() : nullptr;
if (pZone != nullptr)
{
    pZone->SetZoneTeam(EGameplayTeam::Team1);   // this group comes as friends
    pZone->DespawnAIGroup();                    // the old group goes, guns too
    pZone->m_count = 6;                         // 64 at most
    const int32 spawned = pZone->SpawnAIGroup();
    CryLogAlways("%d spawned, %d alive", spawned, pZone->GetAIGroupCount());
}
```
The settings are public members: m_count, m_spawnRadius, m_claimRadius and the rest. Set Zone Team is put back when game mode ends; a member you write yourself is not.
