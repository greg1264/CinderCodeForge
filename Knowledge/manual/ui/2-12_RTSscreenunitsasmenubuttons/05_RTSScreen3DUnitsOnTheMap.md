# 2.12 RTS screen: units as menu buttons: RTS screen: 3D units on the map
tags: rts, screen, units, menu, buttons, ui, svfire, manual, cryengine
about: 3D units stay in the world.
status: reference (svfire manual v48)
---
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
