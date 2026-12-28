# 1.27 Screen Kiosk: video and menus on a mesh: Node and C++
tags: screen, kiosk, video, and, menus, mesh, character, svfire, manual, cryengine
about: From C++: CScreenKioskComponent has Set / Get for every camera setting and GetCameraTextureId(), the picture's texture id.
status: reference (svfire manual v48)
---
### Node and C++

| Node and pins | What it does |
| --- | --- |
| **Set Camera Entity** ['m', 'Entity'] | Changes which entity the screen sees through, while the game runs. |

From C++: **CScreenKioskComponent** has Set / Get for every camera setting and **GetCameraTextureId()**, the picture's texture id.

> **Engine change**
> **RenderDll** (Engine_CameraTexture5c): RendererCVars.h/.cpp, DriverD3D.h/.cpp, D3DFXPipeline.cpp, D3DRendPipeline.cpp.
> **Cry3DEngine** (Engine_CameraTexture6): 3dEngine.h/.cpp, 3DEngineRender.cpp, LightEntity.h/.cpp, 3DEngineLight.cpp. The 3D engine treats the camera view as a *secondary* pass: particles, wind and the frame counter don't tick twice, and the main view's motion blur and anti-aliasing don't smear.
> Edited only: no CMake. Split screen (9.3) is built on the same change.
