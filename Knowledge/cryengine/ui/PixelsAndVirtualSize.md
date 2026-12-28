# HUD that fits every resolution
tags: resolution, screen size, pixels, scale, 1080, 4k, ultrawide, getoverlaywidth, hud layout, anchor
about: Lay out for one height, scale by the real one, and anchor to edges.
status: from the user's own working code (GameTokenSchematyc/GameTokenSchematyc.cpp)
---
```cpp
const float width = static_cast<float>(gEnv->pRenderer->GetOverlayWidth());
const float height = static_cast<float>(gEnv->pRenderer->GetOverlayHeight());
const float scale = height / 1080.0f;                      // everything was laid out for 1080 lines

const float barWidth = 320.0f * scale;
const float left = 24.0f * scale;                          // from the left edge
const float right = width - 24.0f * scale - barWidth;      // from the right edge
const float centre = (width - barWidth) * 0.5f;
```

- Scale by the height only. Scaling x by the width stretches a circle to an egg on an ultrawide screen.
- Read the size every frame. The window can be resized, and in Sandbox it is the viewport.
- GetOverlayWidth is the size 2D things are drawn in; GetWidth can differ from it.
- Text changes its width. Anchor right-hand text by its right edge rather than measuring it.
