# 6.7 HUD, menus and sound: Simple HUD
tags: hud, menus, and, sound, node-reference, svfire, manual, cryengine
about: Simple HUD: Node and pins, Set / Get HUD Bar Sprites, Set / Get HUD Bar Fill Direction, Set Minimap Range, Set Crosshair Texture, Configure Scope Overlay, Visible
status: reference (svfire manual v48)
---
## 6.7 HUD, menus and sound: newer nodes

### Simple HUD

| Node and pins | What it does |
| --- | --- |
| **Set / Get HUD Bar Sprites** ['m', 'Index, Track Sprite, Fill Sprite'] | The pair a bar draws (chapter 2.13). Empty keeps the layout's; none draws nothing. |
| **Set / Get HUD Bar Fill Direction** ['m', 'Index, Direction'] | Right, Left, Up or Down. |
| **Set Minimap Range** ['m', 'In: Element Name, Range. Out: Found'] | Zoom of the layout's minimap: metres from centre to edge, 0 = whole map. |
| **Set Crosshair Texture** ['m', 'In: Texture, Size'] | Crosshair image. Empty: line strokes again; Size 0 keeps the size. |
| **Configure Scope Overlay** ['m', 'In: Texture, Size, Fill Outside'] | Scope image, size (0 fits the screen height), black around it. |
| **Show / Hide Scope Overlay, Is Scope Overlay** **Visible** ['m', 'Shown, Hidden, Visible'] | The full-screen scope image, apart from Show HUD and Show Crosshair. |
