# 2.12 RTS screen: units as menu buttons
tags: rts, screen, units, menu, buttons, ui, svfire, manual, cryengine
about: A 2D board on a menu page: a background picture, each unit a menu button the graph shows, hides and moves, and an optional snap grid. Schema
status: reference (svfire manual v48)
---
# 2.12 RTS screen: units as menu buttons
A 2D board on a menu page: a background picture, each unit a menu button the graph shows, hides and moves, and an optional snap grid. Schematyc and Flow Graph.

> **Quick start**
> 1. In the Menu Editor, make a page with a background panel and one button per unit (its sprite = the unit's picture).
> 2. For a board, add an invisible panel (sprite none) exactly over the squares. Name it, e.g. board.
> 3. On Simple UI Menu tick **Snap To Grid**, set **Grid Columns**, **Grid Rows** and **Grid Element** = board.
> 4. On **Menu Button Clicked**, keep the Button Name. Then **Move Menu Element To Cursor** with that name.
> 5. **Set Menu Element Visible** hides a unit (dead, inside a building) and shows it again.


> **Tip**
> Grid Element is what makes the grid line up. A whole-screen grid drifts off the board with the screen shape and frame borders; an invisible panel over the squares fits every time.


> **Common Mistake**
> Using your monitor's pixels. Positions are layout pixels from the screen's top-left, 1080 high, and always the middle of the element.


### It works if…

**It works if…**
- Picking a unit and then a square puts the unit in the middle of that square.
- Get Menu Element Cell gives the column and row you expect (from 0).
- After Esc every unit is back where the layout put it.

*Every setting and node is on the next pages: "2.12 RTS screen: units as menu buttons: in detail".*
