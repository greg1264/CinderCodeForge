# 2.14 Starting the game on a menu: Starting the game on a menu: level graph
tags: starting, the, game, menu, ui, svfire, manual, cryengine
about: 1. Game Events::Level Loaded (and Start) into a Switch [String] on Level Name.
status: reference (svfire manual v48)
---
## 2.14 Starting the game on a menu: level graph
1. **Game Events::Level Loaded** (and **Start**) into a **Switch [String]** on Level Name.
2. Case **mainmenu**: set the Simple UI Menu layout file, then **Show Menu**.
3. Default: **Log** the name, then **Hide Menu**.


> **Engine Change**
> The Set [Simple UI Menu.Layout File] node comes from engine change 3.17 (Set on component properties). A stock-engine project doesn't have it (Section 11).
