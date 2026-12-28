# 2.12 RTS screen: units as menu buttons: Nodes and signal
tags: rts, screen, units, menu, buttons, ui, svfire, manual, cryengine
about: Nodes and signal: Node and pins, Set Menu Element Visible, Is Menu Element Visible, Set / Get Menu Element Position, Move Menu Element To Cursor, Get Menu Cursor, Set / Get Menu Grid
status: reference (svfire manual v48)
---
### Nodes and signal

| Node and pins | What it does |
| --- | --- |
| **Set Menu Element Visible** ['m', 'In: Element Name, Visible. Out: Found'] | Shows or hides every button, panel, label, field or map with this name. A hidden button can't be clicked. |
| **Is Menu Element Visible** ['m', 'In: Element Name. Out: Visible'] | False when hidden or nothing has that name. |
| **Set / Get Menu Element Position** ['m', 'Element Name, Position'] | Middle of the element, layout pixels; z ignored. |
| **Move Menu Element To Cursor** ['m', 'In: Element Name. Out: Moved'] | Middle under the mouse. False when the menu is closed. |
| **Get Menu Cursor** ['m', 'Out: Open, Position'] | The mouse in layout pixels. |
| **Set / Get Menu Grid** ['m', 'Snap To Grid, Columns, Rows, Grid'] ['m', 'Element'] | All four grid settings together. |
| **Get Menu Grid Cell** ['m', 'In: Position. Out: Inside, Column, Row'] | Which cell a position is in. Inside is false outside the grid. |
| **Set / Get Menu Element Cell** ['m', 'Element Name, Column, Row, Found'] | Puts an element on a cell, or reads its cell. |
| **Get Menu Grid Cell Position** ['m', 'In: Column, Row. Out: Position'] | Middle of a cell in layout pixels. |
| **Menu Screen Clicked (signal)** ['m', 'Button, Position, Element Name'] | A click on bare screen (no button, field or map): 0 left, 1 right; the topmost element under it, e.g. the board panel. |
