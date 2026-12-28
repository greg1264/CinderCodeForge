# 3.24 AI enemies and teams from code: Switching sides
tags: enemies, and, teams, from, code, logic-in-code, svfire, manual, cryengine
about: Set Entity Team works on any entity, and that entity's graph and any C++ listener still get Gameplay Team Changed.
status: reference (svfire manual v48)
---
### Switching sides
Set Entity Team works on any entity, and that entity's graph and any C++ listener still get Gameplay Team Changed. A change made in game mode goes back when game mode ends. An AI drops a target that is no longer hostile on its next search. GlobalNodes.h only names EGameplayTeam, so Team1 and Team2 need GameTokenSchematyc.h.

```cpp
#include "GameTokenSchematyc/GameTokenSchematyc.h"   // EGameplayTeam's values
#include "Components/GlobalNodes.h"
```

```cpp
// A captured enemy joins the player's side.
Nodes::GameplayTeams::SetEntityTeam(prisonerId, EGameplayTeam::Team1);
```

```cpp
if (Nodes::GameplayTeams::GetEntityTeam(prisonerId) == EGameplayTeam::Team1)
    CryLogAlways("the prisoner fights for the player now");
```

```cpp
// Two teams, no entities needed: Hostile here
const EGameplayRelationship relation =
    CGameplayTeamComponent::Compare(EGameplayTeam::Team1, EGameplayTeam::Team2);
```
