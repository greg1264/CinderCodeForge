# 7.2 Meshes, cameras and input: Debug Draw
tags: meshes, cameras, and, input, built-in, svfire, manual, cryengine
about: Allows drawing debug information to the screen.
status: reference (svfire manual v48)
---
### Debug Draw
Allows drawing debug information to the screen.
**C++:** Cry::DefaultComponents::CDebugDrawComponent, in <DefaultComponents/Debug/DebugDrawComponent.h>.

| Property | What it sets |
| --- | --- |
| Draw Persistent Text | Whether or not to draw the persistent text to screen. |
| Persistent Text | Persistent text to draw to screen. |
| Persistent Text Color | Color of the text to draw to screen. |
| Scale With Camera Distance | — |
| Persistent View Distance | View distance of the persistent text. |
| Persistent Font Size | Size of the persistent font. |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **DrawSphere** ['m', 'In: Position, Radius, Color, Duration'] | Draws a sphere in the world. |
|  |  |
| **DrawDirection** ['m', 'In: Position, Radius, Direction, Color,'] ['m', 'Duration'] | Draws a direction in the world. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **DrawLine** ['m', 'In: Start Position, End Position, Color,'] ['m', 'Duration'] | Draws a line in the world. |
|  |  |
| **DrawPlanarDisc** ['m', 'In: Position, Inner Radius, Outer Radius,'] ['m', 'Color, Duration'] | Draws a planar disc in the world. |
|  |  |
| **DrawCone** ['m', 'In: Position, Direction, Base Radius,'] ['m', 'Height, Color, Duration'] | Draws a cone in the world. |
|  |  |
| **DrawCylinder** ['m', 'In: Position, Direction, Radius, Height,'] ['m', 'Color, Duration'] | Draws a cylinder in the world. |
|  |  |
| **Draw2DText** ['m', 'In: Text, Size, Color, Duration'] | Draws 2D text onto the screen. |
|  |  |
| **DrawText** ['m', 'In: Text, X, Y, Size, Color, Duration'] | Draws 2D text onto a specific part of the screen. |
|  |  |
| **DrawText3D** ['m', 'In: Text, Position, Size, Color, Duration'] | Draws text in the world. |
|  |  |
| **Draw2DLine** ['m', 'In: Start X, Start Y, End X, End Y, Color,'] ['m', 'Duration'] | Draws a 2D line on the screen. |
|  |  |
