# 3.24 AI enemies and teams from code: Hearing the AI in code
tags: enemies, and, teams, from, code, logic-in-code, svfire, manual, cryengine
about: Every AI signal a graph gets, C++ can hear too: the graph first, then each listener, with the same values its pins carry.
status: reference (svfire manual v48)
---
### Hearing the AI in code
Every AI signal a graph gets, C++ can hear too: the graph first, then each listener, with the same values its pins carry. It works on an AI with no graph at all. entity is the one the signal belongs to; for AI Spawned that is the zone, and the new AI is spawned.entity.

```cpp
#include "GameTokenSchematyc/GameTokenSchematyc.h"
#include "Components/AISpawnZone.h"                  // only for OnAISpawned
```

```cpp
class CWaveCounter final : public IAISignalListener
{
public:
    CWaveCounter()  { AISignals::AddListener(this); }        // every entity
    ~CWaveCounter() { AISignals::RemoveListener(this); }
```

```cpp
    void OnTeamRaycastHit(EntityId entity, const STeamRaycastHitSignal& hit) override
    {
        CryLogAlways("%u hit for %.1f", entity, hit.damage);
    }
    void OnBasicAITargetFound(EntityId entity,
                              const SBasicAITargetFoundSignal& found) override
    {
        CryLogAlways("%u sees %u", entity, static_cast<EntityId>(found.targetEntity));
    }
    void OnAISpawned(EntityId zone, const SAISpawnZoneSpawnedSignal& spawned) override
    {
        ++m_spawned;
    }
private:
    int m_spawned = 0;
};
```
One AI only: **AISignals::AddListener(this, aiId)**. A component on the AI passes its own GetEntityId(). The others to override: OnGameplayTeamChanged, OnBasicAITargetLost, OnBasicAIAlerted, OnBasicAIActionChanged, OnBasicAIStartedMoving and OnBasicAIStoppedMoving.
