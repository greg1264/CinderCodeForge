# 2.12 RTS screen: units as menu buttons: RTS screen: units as menu buttons: in detail, Positions and cells
tags: rts, screen, units, menu, buttons, ui, svfire, manual, cryengine
about: The RTS screen is a normal Simple UI Menu page.
status: reference (svfire manual v48)
---
## 2.12 RTS screen: units as menu buttons: in detail
The RTS screen is a normal Simple UI Menu page. 2D units are menu buttons: a click picks one, and the graph moves, hides or shows it by name. No map is needed for them. Moves and hides are kept when the layout reloads; they and any grid change go back when game mode ends.

### Positions and cells
A position is the middle of the element in layout pixels: x from the left, y down from the top, in a screen 1080 high. Cells count from 0: column left to right, row top to bottom. With Snap To Grid on, Set Menu Element Position and Move Menu Element To Cursor put the middle on the nearest cell middle; outside the grid it goes to the nearest cell. Set Menu Element Cell works with snap off too.
