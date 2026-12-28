# 2.12 RTS screen: units as menu buttons: Flow Graph
tags: rts, screen, units, menu, buttons, ui, svfire, manual, cryengine
about: 3D units use the live map instead: an interactive Map element with Minimap Markers that have Selectable ticked, click and box selection, right-click orders and 
status: reference (svfire manual v48)
---
### Flow Graph

| Node | Ports |
| --- | --- |
| SimpleUI:MenuElement | Name, Position. Show, Hide, Check, SetPosition, GetPosition, MoveToCursor, GetCursor. Out: Found, Visible, Open, Position. |
| SimpleUI:MenuGrid | GetCell, SetElementCell, GetElementCell, GetCellPosition, SetGrid, GetGrid. |
| SimpleUI:MenuScreenEvents | Clicked, Button, ElementName on every bare-screen click. |

3D units use the live map instead: an interactive Map element with Minimap Markers that have Selectable ticked, click and box selection, right-click orders and Send Signal By Name To Map Selection. The SimpleUI pane can't set the map's interactive fields yet and that side is not tested, so it comes in a later edition.
From C++: CSimpleUIMenuComponent has every node above as a function and Set / Get for the grid settings. SimpleUIMenu::IMenuListener::OnMenuScreenClicked hears screen clicks (AddMenuListener).
