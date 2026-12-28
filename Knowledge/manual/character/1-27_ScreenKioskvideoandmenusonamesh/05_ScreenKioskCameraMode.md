# 1.27 Screen Kiosk: video and menus on a mesh: Screen Kiosk: camera mode
tags: screen, kiosk, video, and, menus, mesh, character, svfire, manual, cryengine
about: The screen shows a live view from another entity: a security camera, a picture-in-picture of the player, a view of the car park on a wall.
status: reference (svfire manual v48)
---
## 1.27 Screen Kiosk: camera mode
The screen shows a live view from another entity: a security camera, a picture-in-picture of the player, a view of the car park on a wall.

> **Quick start**
> 1. Build the two engine changes first: **Engine_CameraTexture5c** (RenderDll) and **Engine_CameraTexture6** (Cry3DEngine). No CMake: build both projects in the engine solution (Section 8.9).
> 2. Build Game with **Code_KioskCamera1** and restart Sandbox.
> 3. On the kiosk entity (a **plane** mesh), set **Camera Entity** to the entity to see from.
> 4. Set the picture: **Width** 1280, **Height** 720, **FPS** 25, **FOV** 40, **Far** 50.
> 5. Ctrl+G: the screen shows what that entity sees, with shadows and full colour.


> **Tip**
> Type `r_ShowRenderTarget cameratexture` in the console to see the camera picture on its own (`cameratexture:rgba:8` shows it brighter). Type `r_ShowRenderTarget` with nothing after it to turn it off.


> **Common mistake**
> The screen is almost white with only a faint outline. That was the empty-picture bug of the first build. Check that the RenderDll you built is 5c or later.
> The picture shows up as stripes on a box. Screen mode follows the mesh's own UVs, so a box repeats the picture on every face. Use a plane.


### It works if…

**It works if…**
- The log says it created `$CameraTexture_<entity>` at 1280x720, then **first FULL-VIEW picture drawn**.
- Moving the camera entity moves the picture.
- Terrain, sky and shadows show in the picture (the cheap path has none of them).

*Every setting, node and engine file is on the next page: "1.27 Screen Kiosk: camera mode in detail".*
