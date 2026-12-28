# Zoom by field of view
tags: fov, field of view, zoom, scope, aim down sights, sniper, sensitivity while zoomed
about: Narrow the field of view smoothly and slow the mouse down with it.
status: works like CRYENGINE 5.7's own default component (CameraComponent.h); not run in a game
---
```cpp
const float wanted = m_zoomed ? m_zoomFov : m_normalFov;                  // degrees, e.g. 25 and 60
m_fov += (wanted - m_fov) * (1.0f - expf(-12.0f * frameTime));
m_pCamera->SetFieldOfView(CryTransform::CAngle::FromDegrees(m_fov));

const float zoomFactor = tanf(DEG2RAD(m_normalFov * 0.5f)) / tanf(DEG2RAD(m_fov * 0.5f));
const float sensitivity = m_sensitivity / zoomFactor;                       // same feel on the target
```

- Without the slower mouse the crosshair jumps past the target when zoomed.
- Remember the normal value when play starts and set it again when it ends, when the weapon is put away and when the player dies.
- Below 5 degrees details flicker and the level streams in late.
- CryEngine's field of view is the vertical one. Values from other engines may be horizontal and look too narrow.
