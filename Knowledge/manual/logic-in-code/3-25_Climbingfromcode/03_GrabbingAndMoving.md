# 3.25 Climbing from code: Grabbing and moving
tags: climbing, from, code, logic-in-code, svfire, manual, cryengine
about: Get the Climber from the player.
status: reference (svfire manual v48)
---
### Grabbing and moving
Get the Climber from the player. The calls act at once and return false when they cannot: nothing in reach, not climbing, or Allow Climb Over off.

```cpp
#include "Components/Climb.h"
#include "Components/GlobalNodes.h"
```

```cpp
IEntity* pPlayer = gEnv->pEntitySystem->GetEntity(Nodes::Players::GetLocalPlayer());
CClimberComponent* pClimber = pPlayer
    ? pPlayer->GetComponent<CClimberComponent>() : nullptr;
if (pClimber != nullptr)
{
    Schematyc::ExplicitEntityId point;
    if (pClimber->CanGrab(point))           // point: what Try Grab would take
        pClimber->TryGrab();
```

```cpp
    pClimber->ClimbMove(1.0f, 0.0f);        // shimmy right until...
    pClimber->ClimbMove(0.0f, 0.0f);        // ...this: 0 hands back to the keys
```

```cpp
    if (pClimber->GetClimbState() == EClimbState::Hanging)
        pClimber->PullUp();                 // false when Allow Climb Over is off
}
```
Climb Move holds its value until the next call, like the node. While it is not 0 it wins over the keys.
