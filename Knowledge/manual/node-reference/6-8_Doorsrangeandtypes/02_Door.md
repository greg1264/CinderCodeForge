# 6.8 Doors, range and types: Door
tags: doors, range, and, types, node-reference, svfire, manual, cryengine
about: C++: CDoorComponent, in Components/Door.h.
status: reference (svfire manual v48)
---
### Door
**C++:** CDoorComponent, in Components/Door.h. Get it with GetComponent<CDoorComponent>() on the entity that has it.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Open Door** ['m', 'Out: Done'] | Opens the door. Done is false when it is Locked. |
|  |  |
| **Close Door** ['m', 'Out: Done'] | Closes the door. Done is false when it is Locked. |
|  |  |
| **Toggle Door** ['m', 'Out: Done'] | Opens it if closed, closes it if open, as the raycast does. Done is false when it is Locked. |
|  |  |
| **Set Door Locked** ['m', 'In: Locked'] | Locked: the raycast and Open, Close and Toggle do nothing but send Locked Door Tried. Back to the Locked property when game mode ends. |
|  |  |
| **Is Door Open** ['m', 'Out: Open'] | True when it is open or opening. |
|  |  |
| **Is Door Locked** ['m', 'Out: Locked'] | True when it is Locked. |
|  |  |
| **Set Door Listen To Raycast** ['m', 'In: Listen'] | Off: the raycast is ignored and Door Raycast stops. Back to the Properties value when game mode ends. |
|  |  |
| **Set Door Auto Toggle** ['m', 'In: Auto Toggle'] | Off: the raycast only sends Door Raycast and the graph decides. Back to the Properties value when game mode ends. |
|  |  |
| **Set Door Keys** ['m', 'In: Keys'] | Keys on Text 2 that use the door, e.g. use or use,e; empty is any key. Back to the Properties value when game mode ends. |
|  |  |
| **Set Door Use Range** ['m', 'In: Use Range'] | Metres Range Target must be within; 0 is any distance. Back to the Properties value when game mode ends. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Get Door Use Range** ['m', 'Out: Use Range'] | Current Use Range. |
|  |  |
| **Set Door Range Target** ['m', 'In: Range Target'] | Who must be within Use Range, by name; @player means the Local Player. Back to the Properties value when game mode ends. |
|  |  |
| **Is In Door Use Range** ['m', 'Out: In Range, Distance'] | True if Range Target is within Use Range right now. Distance is to the nearest point of the door; -1 when there is no Range Target. |
|  |  |


| Signal and pins | When it is sent |
| --- | --- |
| **Door Raycast** ['m', 'Pins: Key, Key Matches, In Range,'] ['m', 'Distance'] | The player's raycast named this door, whatever the key or distance. With Auto Toggle off, decide here whether to Toggle Door. |
| **Door Opening** ['m', 'No pins'] | The door started to open. |
| **Door Opened** ['m', 'No pins'] | The door is fully open. |
| **Door Closing** ['m', 'No pins'] | The door started to close. |
| **Door Closed** ['m', 'No pins'] | The door is fully closed. |
| **Locked Door Tried** ['m', 'No pins'] | The raycast or a graph tried to open or close it while it is Locked. Show \"Locked\" or play a rattle here. |
