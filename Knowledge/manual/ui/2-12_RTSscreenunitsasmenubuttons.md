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

## 2.12 RTS screen: units as menu buttons: in detail
The RTS screen is a normal Simple UI Menu page. 2D units are menu buttons: a click picks one, and the graph moves, hides or shows it by name. No map is needed for them. Moves and hides are kept when the layout reloads; they and any grid change go back when game mode ends.

### Positions and cells
A position is the middle of the element in layout pixels: x from the left, y down from the top, in a screen 1080 high. Cells count from 0: column left to right, row top to bottom. With Snap To Grid on, Set Menu Element Position and Move Menu Element To Cursor put the middle on the nearest cell middle; outside the grid it goes to the nearest cell. Set Menu Element Cell works with snap off too.

### Settings (Simple UI Menu)

| Property | What it does |
| --- | --- |
| Snap To Grid | Moves land on the nearest cell middle. Default off. |
| Grid Columns | Cells across. Default 8. |
| Grid Rows | Cells down. Default 8. |
| Grid Element | Panel whose area the grid covers. Empty: the whole screen. |
| Layout File, Atlas File | Now have a browse button that picks the .xml. |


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


### Flow Graph

| Node | Ports |
| --- | --- |
| SimpleUI:MenuElement | Name, Position. Show, Hide, Check, SetPosition, GetPosition, MoveToCursor, GetCursor. Out: Found, Visible, Open, Position. |
| SimpleUI:MenuGrid | GetCell, SetElementCell, GetElementCell, GetCellPosition, SetGrid, GetGrid. |
| SimpleUI:MenuScreenEvents | Clicked, Button, ElementName on every bare-screen click. |

3D units use the live map instead: an interactive Map element with Minimap Markers that have Selectable ticked, click and box selection, right-click orders and Send Signal By Name To Map Selection. The SimpleUI pane can't set the map's interactive fields yet and that side is not tested, so it comes in a later edition.
From C++: CSimpleUIMenuComponent has every node above as a function and Set / Get for the grid settings. SimpleUIMenu::IMenuListener::OnMenuScreenClicked hears screen clicks (AddMenuListener).

## 2.12 RTS screen: 3D units on the map
3D units stay in the world. The menu's **Map** element shows them as Minimap Markers that you can click, box-select and give orders to.

> **Quick start**
> 1. In the menu layout, add a page with a **Map** element (Menu tab, Add map) and make it interactive.
> 2. On every unit, add **Minimap Marker** and tick **Selectable**.
> 3. On the menu's graph, add the signal **Menu Map Clicked**.
> 4. Right click (Button 1) = an order: send the unit to **Position**.
> 5. Ctrl+G, open the map page: left click picks a unit, drag draws a box.


> **Tip**
> **Entity Name** on Menu Map Clicked is the clicked marker's entity name, for example **minimarkerhouse-1**. Feed it into a Switch to give each building its own page.


> **Common mistake**
> Clicks on a unit select nothing: its marker doesn't have **Selectable** ticked. Clicks still report the entity, but only Selectable markers join the selection.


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


### Nodes

| Node | What it does |
| --- | --- |
| **Send Signal By Name To Map Selection** | Sends a named signal (chapter 4.4) to every selected entity: one order to the whole group. |
| **Set / Get Menu Map Center** | Moves the map's view, or reads where it looks. |
| **Get Menu Map Cursor** | The world point under the mouse. |
| **Set / Get Menu Map Range** | The map's zoom in metres (chapter 2.10). |


### Minimap Marker nodes

| Node and pins | What it does |
| --- | --- |
| **Set Marker Enabled** ['m', 'Enabled'] | Shows or hides this entity's blip. |
| **Set / Get Marker Sprite** ['m', 'Sprite'] | The blip art. A name the map's own atlas doesn't have comes from another loaded atlas, usually the HUD's. |
| **Set Marker Color** ['m', 'R, G, B, A'] | Tints the blip. 0 to 1, or 0 to 255 when any value is over 1, so 1, 1, 1, 255 is black: use 1, 1, 1, 1 for white. |
| **Set Marker Selectable** ['m', 'Selectable'] | Lets the marker join map selections, or keeps it out. |

Marker changes made while playing are undone when game mode ends.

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

