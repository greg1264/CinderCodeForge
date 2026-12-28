# 2.7 The Atlas Editor: The Atlas Editor: Model to sprite, Making one, Views
tags: the, atlas, editor, ui, svfire, manual, cryengine
about: Pack > Model to sprite renders a model into sprites with real see-through edges: top-down RTS units, inventory and weapon icons.
status: reference (svfire manual v48)
---
## 2.7 The Atlas Editor: Model to sprite
**Pack > Model to sprite** renders a model into sprites with real see-through edges: top-down RTS units, inventory and weapon icons. It uses the engine's own renderer, inside SimpleUI.

### Making one

| Step | Do this |
| --- | --- |
| 1 | **File**: pick a .cgf, .cga, .chr, .skin or .cdf under Assets. |
| 2 | **View**: pick a starting view (below). Drag in the live view to turn the camera; the wheel zooms. |
| 3 | Set the **Sprite** part: size, smoothing, framing and facings. |
| 4 | **Capture**. The sprites show under Captured. |
| 5 | **Add to atlas** (or **Save as PNG...**). Then Save the atlas. |


### Views

| View | For |
| --- | --- |
| Top-down, front faces up (RTS) | Units on a 2D map. |
| 3/4 RTS, seen from behind | Classic RTS units. |
| 3/4 front-left, 3/4 front-right | Inventory icons. |
| Left side, Right side | Weapon icons. |
| Like the Asset Browser | The same look as Sandbox's thumbnails. |
