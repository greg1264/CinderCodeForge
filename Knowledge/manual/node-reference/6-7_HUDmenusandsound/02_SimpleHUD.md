# 6.7 HUD, menus and sound: Simple HUD
tags: hud, menus, and, sound, node-reference, svfire, manual, cryengine
about: C++: CSimpleHUDComponent, in GameTokenSchematyc/GameTokenSchematyc.h.
status: reference (svfire manual v48)
---
### Simple HUD
**C++:** CSimpleHUDComponent, in GameTokenSchematyc/GameTokenSchematyc.h. Get it with GetComponent<CSimpleHUDComponent>() on the entity that has it.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Show HUD** ['m', 'In: Index'] ['m', 'Out: Shown'] | Shows one bar, or every configured bar when Index is 0. |
|  |  |
| **Hide HUD** ['m', 'In: Index'] ['m', 'Out: Hidden'] | Hides one bar, or the whole HUD when Index is 0. |
|  |  |
| **Is HUD Visible** ['m', 'Out: Visible'] | True while the HUD is shown. |
|  |  |
| **Configure HUD Bar** ['m', 'In: Index, Label, Center X, Center Y,'] ['m', 'Width, Height, Text Size'] ['m', 'Out: Success'] | Configures one of six generic HUD bars; negative X/Y means viewport center. |
|  |  |
| **Set HUD Bar Value** ['m', 'In: Index, Value, Maximum'] ['m', 'Out: Success'] | Updates a configured HUD bar's current and maximum counts. |
|  |  |
| **Set HUD Bar Size** ['m', 'In: Index, Width, Height, Text Size'] ['m', 'Out: Success'] | Sets width, height and text size directly; zero on any input leaves it unchanged. |
|  |  |
| **Set HUD Bar Text** ['m', 'In: Index, Text'] ['m', 'Out: Success'] | Overrides the bar's text line; empty restores the generated label. |
|  |  |
| **Set HUD Bar Fill Color** ['m', 'In: Index, R, G, B, A'] ['m', 'Out: Success'] | Colour of bar Index's fill. R, G, B, A as 0 to 1, or 0 to 255. Success is false when there is no bar Index. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Set HUD Bar Background Color** ['m', 'In: Index, R, G, B, A'] ['m', 'Out: Success'] | Colour behind bar Index's fill. R, G, B, A as 0 to 1, or 0 to 255. Success is false when there is no bar Index. |
|  |  |
| **Set HUD Bar Text Color** ['m', 'In: Index, R, G, B, A'] ['m', 'Out: Success'] | Colour of bar Index's text. R, G, B, A as 0 to 1, or 0 to 255. Success is false when there is no bar Index. |
|  |  |
| **Apply HUD Layout** ['m', 'In: Layout File'] ['m', 'Out: Success'] | Applies bar position, size, colour and visibility from a SimpleUI layout file, then reloads it automatically when the file is saved. |
|  |  |
| **Configure Crosshair** ['m', 'In: Center X, Center Y, Size, Gap,'] ['m', 'Thickness, Show Dot'] | Sets crosshair pixel centre, arm length, centre gap, stroke thickness, and centre dot; negative Centre X/Y uses the live viewport centre. |
|  |  |
| **Set Crosshair Color** ['m', 'In: R, G, B, A'] | Colour of the crosshair. R, G, B, A as 0 to 1, or 0 to 255. |
|  |  |
| **Show Crosshair** ['m', 'Out: Shown'] | Shows the crosshair; independent of Show HUD. |
|  |  |
| **Hide Crosshair** ['m', 'Out: Hidden'] | Hides the crosshair. Hidden is true when it was showing. |
|  |  |
