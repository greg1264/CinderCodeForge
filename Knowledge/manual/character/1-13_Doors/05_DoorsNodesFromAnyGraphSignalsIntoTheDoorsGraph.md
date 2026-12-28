# 1.13 Doors: Doors nodes: from any graph, Signals into the door's graph
tags: doors, character, svfire, manual, cryengine
about: Doors nodes: from any graph, Signals into the door's graph: Node (Doors), Open Door, Close Door, Toggle Door, Set Door Locked, Is Door Open, Is Door Locked, Signal, Door Raycast, Key
status: reference (svfire manual v48)
---
### Doors nodes: from any graph

| Node (Doors) | What it does |
| --- | --- |
| Open Door, Close Door, Toggle Door | As above, on the door the Door pin names. Done is false when it is Locked or not a door. |
| Set Door Locked | Locks or unlocks it. Found is false when it is not a door. |
| Is Door Open, Is Door Locked | As above. |
| The Door pin takes the raycast's Entity straight in. A part parented under the door, a handle say, counts as the door. |  |


### Signals into the door's graph

| Signal | Carries, or when |
| --- | --- |
| Door Raycast | The player's raycast named this door, whatever the key or distance. **Key** (Text 2), **Key** **Matches**, **In Range**, **Distance**. Needs Listen To Raycast; Auto Toggle can be off. |
| Door Opening, Door Opened | It started to open; it is fully open. |
| Door Closing, Door Closed | It started to close; it is fully closed. |
| Locked Door Tried | Something tried to open or close it while Locked. Show "Locked" or play a rattle. |
| Signals are sent from the door's own update, never from inside the node that caused them, so a graph answering Door Opened can call Close Door safely. |  |
