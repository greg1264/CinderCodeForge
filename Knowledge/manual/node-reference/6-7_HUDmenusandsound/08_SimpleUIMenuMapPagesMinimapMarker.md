# 6.7 HUD, menus and sound: Simple UI Menu: map pages, Minimap Marker, Voice (global)
tags: hud, menus, and, sound, node-reference, svfire, manual, cryengine
about: Simple UI Menu: map pages, Minimap Marker, Voice (global): Node and pins, Set Menu Map Range, Set / Get Menu Map Center, Get Menu Map Cursor, Node and pins, Set Marker Sprite, Node and pins
status: reference (svfire manual v48)
---
### Simple UI Menu: map pages

| Node and pins | What it does |
| --- | --- |
| **Set Menu Map Range** ['m', 'In: Map Name, Range. Out: Found'] | Zoom of every map element with this name; 0 shows the whole map. |
| **Set / Get Menu Map Center** ['m', 'Map Name, Position, Found'] | Pans the map so Position is in the middle. |
| **Get Menu Map Cursor** ['m', 'In: Map Name. Out: Over, Position'] | Ground point under the mouse. Over is false off the map. |


### Minimap Marker

| Node and pins | What it does |
| --- | --- |
| **Set Marker Sprite** ['m', 'In: Sprite'] | The marker's sprite in the map's atlas. |


### Voice (global)

| Node and pins | What it does |
| --- | --- |
| **Set Talk Threshold** ['m', 'In: Threshold'] | Mic level that counts as talking, 0 to 1 (default 0.05). |
| **Set Mic Loopback** ['m', 'In: On. Out: Success'] | Hear your own mic through Opus, as others would. For testing. |
