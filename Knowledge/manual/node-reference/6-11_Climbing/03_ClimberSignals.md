# 6.11 Climbing: Climber signals
tags: climbing, node-reference, svfire, manual, cryengine
about: Sent to the player's graph, then to C++ listeners: derive from IClimbListener and call ClimbSignals::AddListener(this), or AddListener(this, playerId) for one c
status: reference (svfire manual v48)
---
### Climber signals
Sent to the player's graph, then to C++ listeners: derive from IClimbListener and call ClimbSignals::AddListener(this), or AddListener(this, playerId) for one climber.

| Signal and pins | When it is sent, and the IClimbListener call |
| --- | --- |
| **Ledge Grabbed** ['m', 'Climb Point'] | Now hanging from a ledge. Play the hang animation. |
|  |  |
| **Ladder Entered** ['m', 'Climb Point'] | Now on a ladder. Play the ladder idle. |
|  |  |
| **Pull Up Started** ['m', 'Climb Point, From Ladder'] | Climbing over has started; it takes Climb Over Time. From Ladder is true off the top of a ladder. |
|  |  |
| **Pull Up Done** ['m', 'Climb Point'] | Standing on top; physics and normal movement are back. |
|  |  |
| **Climb Down Started** ['m', 'Climb Point, To Ladder'] | Climbing down over the edge from on top; takes Climb Down Time, then Ledge Grabbed or Ladder Entered. |
|  |  |
| **Ladder Exited** ['m', 'Climb Point'] | Stepped off the foot of a ladder; physics and normal movement are back. |
|  |  |
| **Climb Dropped** ['m', 'Climb Point'] | Let go: Drop, Space or S, or the Climb Point was turned off or removed. Falling with physics back on. |
|  |  |


| Signal and pins | When it is sent, and the IClimbListener call |
| --- | --- |
| **Climb Move Changed** ['m', 'Moving, Right, Up'] | Started, stopped or changed direction. Stops at an end even with the key held. Right and Up are -1, 0 or 1. |
|  |  |
