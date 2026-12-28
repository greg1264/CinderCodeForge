# 1.27 Screen Kiosk: video and menus on a mesh
tags: screen, kiosk, video, and, menus, mesh, character, svfire, manual, cryengine
about: Screen Kiosk: plays a video or shows a Simple UI menu on a mesh in the world, and can light the room with the screen's colour.
status: reference (svfire manual v48)
---

# 1.27 Screen Kiosk: video and menus on a mesh
Screen Kiosk: plays a video or shows a Simple UI menu on a mesh in the world, and can light the room with the screen's colour.

> **Quick start**
> 1. Entity with a **Mesh**. Use a PLANE mesh: it works best. Add **Screen Kiosk** (Game > UI).
> 2. **Source** Video, pick the **Video File** (.mpg). Leave **Auto Play** and **Loop** on.
> 3. Ctrl+G: the video plays on the plane; its sound fades out past **Sound Range** (15 m).
> 4. A menu instead: **Source** Menu, add **Simple UI Menu** to the same entity, aim at the screen and press use.


> **Tip**
> Leaving game mode puts the mesh's own material back. The kiosk only swaps a copy, so the material file never changes.


> **Common Mistake**
> The screen keeps its old look: the material needs a Diffuse texture to swap, and Sub Material has to point at the right sub-material. The log says which.


### It works if…

**It works if…**
- The log says [Screen Kiosk] <entity>: video <file> (size) on material <mtl>.
- In a dark room the walls take on the video's colour.
- A menu button you aim at and use sends Menu Button Clicked on that entity's graph.

*Every setting and node is on the next pages: "1.27 Screen Kiosk: in detail".*

## 1.27 Screen Kiosk: in detail
Video: MPEG-1 (.mpg) files, played only in game mode. Menu: the Simple UI Menu on the same entity draws onto the mesh, 1080 px tall, as wide as the mesh's shape. Using it = the named raycast signal (Raycast Name) with a key from Keys while you aim at the screen.

| Group | Settings (defaults) |
| --- | --- |
| Video | **Source** Video / Menu, **Video File** (picker), **Auto Play** on, **Loop** on, **Volume**, **Sound Range** 15 m (0 = heard everywhere), **Sub Material** 0. |
| Menu | **Menu Use Action** (Click Button, Else Full Screen / Click Button / Open Full Screen / Nothing), **Menu** **Use Range** 6 m, **Raycast Name** raycast, **Keys** use, **Menu Turn**, **Menu Back Side**, **Menu Offset** 0.005. |
| Light | **Screen Light** on, **Light Brightness** 3, **Light Range** 6 m, **Light Angle** 140 (whole cone), **Light** **Distance** 0.1 m, **Light Smoothing** 0.25 s, **Menu Light Color** 0.6, 0.7, 1, **Light Bounce (SVOGI)** on, **Light Shadows** on. |


### How the screen light works
- A projector light in the kiosk's own entity slot, in front of the screen, aimed out of it.
- Video: its colour is the average of each new frame. Menu: Menu Light Color.
- **Light Bounce (SVOGI)** puts it in the dynamic GI list, so the bounce lights the room too.
- Why not a glowing material: SVOGI only takes glow from static brushes, never from a live picture.


> **Common Mistake**
> Old kiosks saved before the light existed may show Screen Light unticked or Brightness 0. New properties don't fill on saved entities: type them in once.


### Nodes

| Node and pins | What it does |
| --- | --- |
| **Play / Pause / Stop / Restart** | Pause holds the frame; Stop closes the video and puts the mesh's own material back. |
| **Set Video, Set Volume, Is Playing** ['m', 'Path; Volume; Playing'] | Swap the clip or its volume. |
| **Set Source** ['m', 'Source'] | Switch between Video and Menu in game. |
| **Use Screen / Click Screen / Open Full Screen** | The use key from a graph: same as aiming and pressing it. |
| **Is Aimed At, Get Aimed Button** ['m', 'Aimed At; Button Name'] | Which menu button the crosshair is on. |
| **Set Screen Light, Set Light Brightness** ['m', 'On; Brightness'] | Switch or dim the screen light. |
| **Set Menu Light Color** ['m', 'R, G, B (0 to 1 or 0 to 255)'] | Light colour while a menu shows. |
| **Video Finished (signal)** | The end of a clip with Loop off. It stays on its last frame. |


### Engine change: menu text on the screen
Text on a menu screen needs one renderer file: RenderDll/XRenderD3D9/D3DRenderAuxGeom.cpp (Engine_KioskText1). Font triangles in 3D now use the text shader instead of the plain textured one. Edited only: no CMake, build the renderer project in the engine solution.
From C++: **CScreenKioskComponent** in Components/ScreenKiosk.h: the same calls as the nodes, Set / Get for every setting (put back when game mode ends), SetOnFinished and GetLightColor. ScreenKiosk::SetAimScreenPoint sets the aim point; Screen Raycast already calls it.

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

## 1.27 Screen Kiosk: camera mode in detail
The kiosk asks the renderer for a picture from **Camera Entity**'s position and direction. The renderer draws it at the end of the frame, after the main view, as a second full view of the world with its own pipeline. The camera entity has already moved that frame, so the picture never lags behind it.

| Property | Meaning |
| --- | --- |
| **Camera Entity** | The entity the picture is taken from: its position and its forward direction. Any entity works: a Camera entity, a prop, the player. |
| **Width / Height** | Picture size in pixels. 1280 x 720 is HD. |
| **FPS** | How many times a second the picture is redrawn. Each redraw is a whole extra view, so keep this low: 25 looks smooth on a screen. |
| **FOV** | Field of view in degrees. |
| **Far** | How far the camera sees, in metres. Shorter is cheaper. |


### Full view or cheap view

| Console | What the picture has |
| --- | --- |
| `r_CameraTextureFull 1` (default) | Full view: terrain, sky, shadows, full colour. The picture comes out tone-mapped and ready for the display. |
| `r_CameraTextureFull 0` | Cheap view: objects only, a black sky with stars, no terrain and no shadows. |

It switches live: no restart needed.

### Node and C++

| Node and pins | What it does |
| --- | --- |
| **Set Camera Entity** ['m', 'Entity'] | Changes which entity the screen sees through, while the game runs. |

From C++: **CScreenKioskComponent** has Set / Get for every camera setting and **GetCameraTextureId()**, the picture's texture id.

> **Engine change**
> **RenderDll** (Engine_CameraTexture5c): RendererCVars.h/.cpp, DriverD3D.h/.cpp, D3DFXPipeline.cpp, D3DRendPipeline.cpp.
> **Cry3DEngine** (Engine_CameraTexture6): 3dEngine.h/.cpp, 3DEngineRender.cpp, LightEntity.h/.cpp, 3DEngineLight.cpp. The 3D engine treats the camera view as a *secondary* pass: particles, wind and the frame counter don't tick twice, and the main view's motion blur and anti-aliasing don't smear.
> Edited only: no CMake. Split screen (9.3) is built on the same change.


### Known limits
- Shadows in the camera picture reach only as far as the dynamic shadow cascades.
- Places only the camera sees don't drive streaming: their textures may stay blurry.
- Global post effects apply to the camera picture too.
- Each camera keeps its own sun shadow cache (about 110 MB in the first test's log).
- A glowing (Emittance) screen material on top of the display-ready picture can look too bright.


