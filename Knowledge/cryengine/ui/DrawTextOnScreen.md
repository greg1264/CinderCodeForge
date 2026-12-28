# Write text on the screen
tags: text, draw2dlabel, screen text, label, debug text, font size, drawtext, hud text
about: One line of text in screen space, and its three traps.
status: names checked against the CRYENGINE 5.7 headers (IRenderAuxGeom.h); written for this note, not run in a game
---
```cpp
#include <CryRenderer/IRenderAuxGeom.h>

const float color[4] = { 1.0f, 1.0f, 0.4f, 1.0f };
IRenderAuxText::Draw2dLabel(20.0f, 60.0f, 1.4f, color, false, "Speed: %.1f km/h", speed);
```

Arguments: x, y, size, colour, centred, format, values.

- It lives for one frame. Call it in every update for as long as it should be seen.
- The position is in a virtual screen of 800 x 600, not in pixels. On a wide screen x = 800 is the right edge.
- Text from a player or a file never goes in as the format: `Draw2dLabel(..., "%s", name.c_str())`. A "%" in it crashes otherwise.
- Good for debugging. For a real HUD, draw in pixels: cryengine/ui/PixelsAndVirtualSize.
