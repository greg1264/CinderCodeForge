# The wrong camera, or none
tags: active camera, camera component, activate, multiple cameras, getviewcamera, black screen, switch camera, isactive
about: Switch between camera components and read what the player really sees.
status: works like CRYENGINE 5.7's own default component (CameraComponent.h); not run in a game
---
```cpp
m_pCarCamera->Activate();                                   // the others go off
if (!m_pPlayerCamera->IsActive()) { }

m_pPropCamera->EnableAutomaticActivation(false);            // doesn't grab the view when it is created

const CCamera& view = gEnv->pSystem->GetViewCamera();       // whatever is on screen now
const Vec3 eye = view.GetPosition();
const Vec3 look = view.GetViewdir();
```

- Several camera components: each one activates itself when it is created unless that is switched off. The last one wins, and which one is last changes with the level.
- When the entity with the active camera is removed, activate another one first. The view hangs at the last place or falls to the origin otherwise.
- Aim and sight tests take the view camera, not "the player's camera component". They stay right in cutscenes and vehicles.
- In Sandbox outside game mode GetViewCamera is the editor's camera.
