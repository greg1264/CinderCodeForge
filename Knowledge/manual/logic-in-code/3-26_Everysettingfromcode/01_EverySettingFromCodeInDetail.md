# 3.26 Every setting from code: Every setting from code: in detail
tags: every, setting, from, code, logic-in-code, svfire, manual, cryengine
about: Every Properties setting of the components below has a Set and a Get on the component class.
status: reference (svfire manual v48)
---
## 3.26 Every setting from code: in detail
Every Properties setting of the components below has a Set and a Get on the component class. They are the code side of the Set and Get nodes (chapter 4.12). Set > Components (chapter 3.17) writes the property directly and may leave it changed after Esc; these setters always put it back.

```cpp
#include "Components/AimZoom.h"
#include "Components/GlobalNodes.h"
```

```cpp
IEntity* pPlayer = gEnv->pEntitySystem->GetEntity(Nodes::Players::GetLocalPlayer());
CAimZoomComponent* pZoom = pPlayer
    ? pPlayer->GetComponent<CAimZoomComponent>() : nullptr;
if (pZoom != nullptr)
{
    pZoom->SetZoomFov(15.0f);                 // = Set Zoom FOV
    pZoom->SetUseScopeOverlay(false);
    pZoom->SetSightOffset(Vec3(0, 0, 0.1f));
    const float fov = pZoom->GetZoomFov();    // 15 until game mode ends
}
```
An entity that is not the player is found by name: **gEnv->pEntitySystem->FindEntityByName("door1")**.
