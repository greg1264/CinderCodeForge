# 1.27 Screen Kiosk: video and menus on a mesh: How the screen light works
tags: screen, kiosk, video, and, menus, mesh, character, svfire, manual, cryengine
about: - A projector light in the kiosk's own entity slot, in front of the screen, aimed out of it.
status: reference (svfire manual v48)
---
### How the screen light works
- A projector light in the kiosk's own entity slot, in front of the screen, aimed out of it.
- Video: its colour is the average of each new frame. Menu: Menu Light Color.
- **Light Bounce (SVOGI)** puts it in the dynamic GI list, so the bounce lights the room too.
- Why not a glowing material: SVOGI only takes glow from static brushes, never from a live picture.


> **Common Mistake**
> Old kiosks saved before the light existed may show Screen Light unticked or Brightness 0. New properties don't fill on saved entities: type them in once.
