# ScreenKiosk component pattern
tags: screenkiosk, video, mpeg, material, pip, kiosk, menu video, entity material
about: Component that plays an MPEG-1 video onto an entity material so a mesh acts as a 2D picture-in-picture screen.
status: reference
---
`ScreenKiosk` (see also the Mine library entry) does the following:

1. Loads / starts an MPEG-1 video (MenuVideo style).
2. Updates a material or render target each frame (or on a timer).
3. Applies that material to a mesh on the entity so it looks like a screen.

Schematyc nodes typically exposed:
- Play
- Pause
- Stop
- Set Video (path or id)

Key points:
- Keep the video decoder / player off the main thread if it is heavy.
- Material update must be safe to call from the render thread or properly queued.
- The component should clean up the video and any temporary textures on destruction.

When extending this pattern, start from the existing `ScreenKiosk.h` / `.cpp` in your game code rather than inventing a new video pipeline.
