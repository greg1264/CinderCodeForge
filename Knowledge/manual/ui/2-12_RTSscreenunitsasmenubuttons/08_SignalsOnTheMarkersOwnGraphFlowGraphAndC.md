# 2.12 RTS screen: units as menu buttons: Signals on the marker's own graph, Flow Graph and C++
tags: rts, screen, units, menu, buttons, ui, svfire, manual, cryengine
about: From C++: SimpleUIMenu::IMenuListener has OnMenuMapClicked and OnMenuMapEntitySelected (AddMenuListener).
status: reference (svfire manual v48)
---
### Signals on the marker's own graph

> **Not built yet**
> These two arrive with Code_MarkerName and Code_MarkerClick1. Both zips are written but not yet built and tested.


| Signal and pins | When it comes |
| --- | --- |
| **Marker Selected** ['m', 'Selected, Menu'] | This marker joined (true) or left (false) the map selection. |
| **Marker Clicked** ['m', 'Button, Position, Map Name, Menu'] | Any click on this marker, Selectable or not. Menu Map Clicked still comes on the menu's graph as well. |


### Flow Graph and C++

| Node | Ports |
| --- | --- |
| **SimpleUI:MenuMapEvents** | The clicks and selection changes, with ClickedEntityName. |
| **SimpleUI:MenuSelection**, **SimpleUI:MenuMap** | The selection and map nodes above. |
| **SimpleUI:MinimapMarker** | The marker settings, SetSelectable included. |
| **SimpleUI:MinimapMarkerEvents** | Selected, Entity, EntityName, Menu, Clicked, Position, MapName for one marker, or every marker when no target is set. |

From C++: **SimpleUIMenu::IMenuListener** has OnMenuMapClicked and OnMenuMapEntitySelected (AddMenuListener). **CMinimapMarkerComponent** has Set / Get for every marker setting.
