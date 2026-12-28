# 1.27 Screen Kiosk: video and menus on a mesh: Nodes
tags: screen, kiosk, video, and, menus, mesh, character, svfire, manual, cryengine
about: Nodes: Node and pins, **Play / Pause / Stop / Restart**, Set Video, Set Volume, Is Playing, **Set Source** ['m', 'Source'], Is Aimed At, Get Aimed Button, Set Screen Light, Set Light Brightness, Set Menu Light Color
status: reference (svfire manual v48)
---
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
