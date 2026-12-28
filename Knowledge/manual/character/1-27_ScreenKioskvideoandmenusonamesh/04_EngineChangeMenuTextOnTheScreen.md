# 1.27 Screen Kiosk: video and menus on a mesh: Engine change: menu text on the screen
tags: screen, kiosk, video, and, menus, mesh, character, svfire, manual, cryengine
about: Text on a menu screen needs one renderer file: RenderDll/XRenderD3D9/D3DRenderAuxGeom.cpp (Engine_KioskText1).
status: reference (svfire manual v48)
---
### Engine change: menu text on the screen
Text on a menu screen needs one renderer file: RenderDll/XRenderD3D9/D3DRenderAuxGeom.cpp (Engine_KioskText1). Font triangles in 3D now use the text shader instead of the plain textured one. Edited only: no CMake, build the renderer project in the engine solution.
From C++: **CScreenKioskComponent** in Components/ScreenKiosk.h: the same calls as the nodes, Set / Get for every setting (put back when game mode ends), SetOnFinished and GetLightColor. ScreenKiosk::SetAimScreenPoint sets the aim point; Screen Raycast already calls it.
