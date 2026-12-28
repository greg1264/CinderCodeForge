# 1.13 Doors: Nodes on the door's own graph
tags: doors, character, svfire, manual, cryengine
about: Nodes on the door's own graph: Node, Open Door, Close Door, Toggle Door, Set Door Locked, Is Door Open, Is Door Locked, Set Door Listen To Raycast
status: reference (svfire manual v48)
---
### Nodes on the door's own graph

| Node | What it does |
| --- | --- |
| Open Door, Close Door | Opens or closes it. Done is false when it is Locked. |
| Toggle Door | Opens it if closed, closes it if open, as the raycast does. Done is false when Locked. |
| Set Door Locked | Locks or unlocks it. A locked door only sends Locked Door Tried. |
| Is Door Open | True when it is open or opening. |
| Is Door Locked | True when it is Locked. |
| Set Door Listen To Raycast | Off: the raycast is ignored and Door Raycast stops. |
| Set Door Auto Toggle | Off: the raycast only sends Door Raycast. |
| Set Door Keys | Keys on Text 2 that use the door; empty is any key. |
| Set Door Use Range / Get Door Use Range | Change or read Use Range. |
| Set Door Range Target | Who must be within Use Range, by name; @player works. |
| Is In Door Use Range | In Range right now, and the Distance; -1 when there is no Range Target. |
| The Set nodes go back to the Properties values when game mode ends (chapter 3.16), and leaving game mode puts the door back where it was placed. |  |
