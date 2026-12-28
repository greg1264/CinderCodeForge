# 2.12 RTS screen: units as menu buttons: Mouse on an interactive map, Map element settings in the layout, 2.12 RTS screen: map nodes and signals, Signals on the menu's graph
tags: rts, screen, units, menu, buttons, ui, svfire, manual, cryengine
about: interactive, zoomWheel, zoomMin (20), zoomMax (0), dragPan, keyPan, edgePan, panSpeed, selectBox, selectSprite, selectScale.
status: reference (svfire manual v48)
---
### Mouse on an interactive map

| Mouse | Effect |
| --- | --- |
| Left click | Selects the marker under the cursor. Shift adds it to, or takes it out of, the selection. |
| Left drag | Box select: every Selectable marker inside the box. |
| Right click | An order. Menu Map Clicked with Button 1 and the world Position. |
| Wheel | Zoom. |
| Middle drag | Pan. |


### Map element settings in the layout
interactive, zoomWheel, zoomMin (20), zoomMax (0), dragPan, keyPan, edgePan, panSpeed, selectBox, selectSprite, selectScale. Selected markers get a selection ring under them.

## 2.12 RTS screen: map nodes and signals

### Signals on the menu's graph

| Signal and pins | When it comes |
| --- | --- |
| **Menu Map Clicked** ['m', 'Map Name, Button, Position, Entity, Entity Name'] | Every click on a map. Button 0 left, 1 right. Position is the world point under the cursor. Entity and Entity Name are the clicked marker's entity, empty on bare ground. |
| **Menu Map Selection Changed** | After the selection changes: a click, Shift click or a box. |
