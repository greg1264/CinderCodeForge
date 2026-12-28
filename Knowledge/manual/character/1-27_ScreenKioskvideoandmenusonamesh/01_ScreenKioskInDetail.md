# 1.27 Screen Kiosk: video and menus on a mesh: Screen Kiosk: in detail
tags: screen, kiosk, video, and, menus, mesh, character, svfire, manual, cryengine
about: Video: MPEG-1 (.mpg) files, played only in game mode.
status: reference (svfire manual v48)
---
## 1.27 Screen Kiosk: in detail
Video: MPEG-1 (.mpg) files, played only in game mode. Menu: the Simple UI Menu on the same entity draws onto the mesh, 1080 px tall, as wide as the mesh's shape. Using it = the named raycast signal (Raycast Name) with a key from Keys while you aim at the screen.

| Group | Settings (defaults) |
| --- | --- |
| Video | **Source** Video / Menu, **Video File** (picker), **Auto Play** on, **Loop** on, **Volume**, **Sound Range** 15 m (0 = heard everywhere), **Sub Material** 0. |
| Menu | **Menu Use Action** (Click Button, Else Full Screen / Click Button / Open Full Screen / Nothing), **Menu** **Use Range** 6 m, **Raycast Name** raycast, **Keys** use, **Menu Turn**, **Menu Back Side**, **Menu Offset** 0.005. |
| Light | **Screen Light** on, **Light Brightness** 3, **Light Range** 6 m, **Light Angle** 140 (whole cone), **Light** **Distance** 0.1 m, **Light Smoothing** 0.25 s, **Menu Light Color** 0.6, 0.7, 1, **Light Bounce (SVOGI)** on, **Light Shadows** on. |
