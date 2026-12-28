# 4.15 Climbing in a graph: Animations from the signals
tags: climbing, graph, logic-in-schematyc, svfire, manual, cryengine
about: The Climber moves the player but plays nothing.
status: reference (svfire manual v48)
---
### Animations from the signals
The Climber moves the player but plays nothing. Add each signal you need to the same graph as your other animations, and start the animation from it, as in chapter 1.6.

| Signal | Play |
| --- | --- |
| Ledge Grabbed | The hang idle. |
| Ladder Entered | The ladder idle. |
| Pull Up Started | The pull up. From Ladder true: climbing off the top of a ladder instead. |
| Climb Down Started | Climbing down over the edge. To Ladder says onto a ladder or down to a hang. |
| Pull Up Done, Ladder Exited | Back to the normal move animations. |
| Climb Dropped | The fall. |
| Climb Move Changed | Moving false: the idle again. Right 1 or -1: shimmy right or left. Up 1 or -1: climb the ladder up or down. |
| Climb Move Changed only fires when the movement changes, not every frame, so give it looping animations. Get Climb State says Hanging or Ladder, to pick which idle. |  |
