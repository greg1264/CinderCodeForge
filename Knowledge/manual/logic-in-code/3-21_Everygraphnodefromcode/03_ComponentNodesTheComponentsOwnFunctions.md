# 3.21 Every graph node from code: Component nodes: the component's own functions
tags: every, graph, node, from, code, logic-in-code, svfire, manual, cryengine
about: A component node is a member function registered in the component's scope (chapter 3.5).
status: reference (svfire manual v48)
---
### Component nodes: the component's own functions
A component node is a member function registered in the component's scope (chapter 3.5). Every one of them is public, so code calls it on the component. Section 6 names the class and header above each component's nodes.

```cpp
#include "Components/Door.h"
```

```cpp
IEntity* pEntity = gEnv->pEntitySystem->FindEntityByName("door1");
CDoorComponent* pDoor = pEntity ? pEntity->GetComponent<CDoorComponent>() : nullptr;
if (pDoor)
{
    pDoor->SetDoorLocked(false);             // Set Door Locked
    float distance = 0.0f;                   // Is In Door Use Range: In Range, Distance
    if (pDoor->IsInUseRange(distance))
        pDoor->ToggleDoor();                 // Toggle Door: false while Locked
}
```

| In the graph | On the component |
| --- | --- |
| A text pin | const Schematyc::CSharedString&. Plain "text" works; Schematyc::CSharedString("text") spells it out. |
| An entity pin | Usually const Schematyc::ExplicitEntityId&: pass Schematyc::ExplicitEntityId(id). One that comes out turns back with static_cast<EntityId>(...). |
| An Animation File pin | Schematyc::AnyLowLevelAnimationName: set its value to the .caf path (chapter 3.14). |
| A drop-down pin | The enum itself: EGameplayTeam::Team2, ESimpleWeaponFireMode::Burst, EBasicAIAction::Chase. |
| Outputs | As for global nodes: the first is the return value, the rest are references. |
