# 1.27 Screen Kiosk: video and menus on a mesh: Known limits
tags: screen, kiosk, video, and, menus, mesh, character, svfire, manual, cryengine
about: - Shadows in the camera picture reach only as far as the dynamic shadow cascades.
status: reference (svfire manual v48)
---
### Known limits
- Shadows in the camera picture reach only as far as the dynamic shadow cascades.
- Places only the camera sees don't drive streaming: their textures may stay blurry.
- Global post effects apply to the camera picture too.
- Each camera keeps its own sun shadow cache (about 110 MB in the first test's log).
- A glowing (Emittance) screen material on top of the display-ready picture can look too bright.
