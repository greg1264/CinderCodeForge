# 1.13 Doors: Two ways to open it
tags: doors, character, svfire, manual, cryengine
about: Pick one per door. Both at once toggle it twice per press, and it never moves.
status: reference (svfire manual v48)
---
### Two ways to open it
Pick one per door. Both at once toggle it twice per press, and it never moves.

| Way | Set up | Use it when |
| --- | --- | --- |
| From the player's graph, like Enter Vehicle | Auto Toggle off. playerinteractions: door case, Is Door Locked, Branch, Toggle Door with the raycast's Entity. | The player decides what use does. svfire does this. |
| By itself | Listen To Raycast and Auto Toggle on. Keys, Range Target and Use Range decide. | A door that needs no graph at all. |

Toggle Door refuses a Locked door by itself as well: Done is false and the door's graph gets **Locked Door** **Tried**. The Is Door Locked branch is there so the player's graph can answer too, for example with a message.
