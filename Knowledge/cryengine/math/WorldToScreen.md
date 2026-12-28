# Where on the screen is this point?
tags: world to screen, project, marker, health bar above head, screen position, waypoint, projecttoscreen, unproject, behind camera
about: Put a 2D marker over a 3D point and hide it when it is behind the camera.
status: names checked against the CRYENGINE 5.7 headers (IRenderer.h, Cry_Camera.h); written for this note, not run in a game
---
```cpp
const CCamera& camera = gEnv->pSystem->GetViewCamera();
const Vec3 toPoint = worldPos - camera.GetPosition();
if (toPoint.Dot(camera.GetViewdir()) <= 0.0f) return;            // behind the camera: would show up mirrored

float x = 0.0f, y = 0.0f, z = 0.0f;
gEnv->pRenderer->ProjectToScreen(worldPos.x, worldPos.y, worldPos.z, &x, &y, &z);   // 0 to 100, in percent
const float pixelX = x * 0.01f * gEnv->pRenderer->GetOverlayWidth();
const float pixelY = y * 0.01f * gEnv->pRenderer->GetOverlayHeight();
```

- The result is a percentage of the screen, not pixels. To be sure, test a point straight ahead: it must give 50 and 50.
- Without the "behind" test the marker of something behind you appears in front of you.
- To keep a marker at the edge of the screen, clamp pixelX and pixelY with a margin.
- Is it hidden by a wall? That is a ray, see cryengine/physics/LineOfSight.
