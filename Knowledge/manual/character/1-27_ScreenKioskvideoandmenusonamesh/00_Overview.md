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
