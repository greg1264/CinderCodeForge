# 1.27 Screen Kiosk: video and menus on a mesh: Screen Kiosk: camera mode in detail
tags: screen, kiosk, video, and, menus, mesh, character, svfire, manual, cryengine
about: The kiosk asks the renderer for a picture from Camera Entity's position and direction.
status: reference (svfire manual v48)
---
## 1.27 Screen Kiosk: camera mode in detail
The kiosk asks the renderer for a picture from **Camera Entity**'s position and direction. The renderer draws it at the end of the frame, after the main view, as a second full view of the world with its own pipeline. The camera entity has already moved that frame, so the picture never lags behind it.

| Property | Meaning |
| --- | --- |
| **Camera Entity** | The entity the picture is taken from: its position and its forward direction. Any entity works: a Camera entity, a prop, the player. |
| **Width / Height** | Picture size in pixels. 1280 x 720 is HD. |
| **FPS** | How many times a second the picture is redrawn. Each redraw is a whole extra view, so keep this low: 25 looks smooth on a screen. |
| **FOV** | Field of view in degrees. |
| **Far** | How far the camera sees, in metres. Shorter is cheaper. |
