# 1.17 Climbing: By graph
tags: climbing, character, svfire, manual, cryengine
about: Wire only what you need.
status: reference (svfire manual v48)
---
### By graph
Wire only what you need. The use key graph below grabs ladders, and is a good backup for ledges: Player Action Signal, a Switch [String] on Text 2 with a **use** case, into Climber::Try Grab.

| Node | What it does |
| --- | --- |
| Try Grab | Grabs the nearest ledge or ladder in reach. Standing on top near an edge, climbs down onto it instead. Grabbed is false when nothing is in reach. |
| Pull Up | Pulls up from a ledge, or climbs off the top of a ladder from anywhere on it. |
| Drop | Lets go and falls. |
| Climb Move | Right and Up, -1 to 1. Send the value on key press and 0 on release. Right shimmies, Up and Down climb a ladder. |
| Can Grab | Something is in reach right now, and which Climb Point: for a "climb" prompt. |
| Is Climbing, Get Climb State, Get Climb Point | What the Climber is doing now, and on what. |
| Set and Get nodes | A pair for every setting on both components. A Set lasts until game mode ends. |


| Signal | When, and what to do |
| --- | --- |
| Ledge Grabbed | Now hanging. Play the hang animation. |
| Ladder Entered | Now on a ladder. Play the ladder idle. |
| Pull Up Started | Climbing over has started; From Ladder says from where. Play the pull up. |
| Pull Up Done | Standing on top. Physics and normal movement are back. |
| Climb Down Started | Climbing down from on top; To Ladder says onto what. Ledge Grabbed or Ladder Entered follows. |


| Signal | When, and what to do |
| --- | --- |
| Ladder Exited | Stepped off the foot of a ladder. |
| Climb Dropped | Let go, or the Climb Point was turned off or removed. Falling. |
| Climb Move Changed | Started, stopped or changed direction: Moving, Right and Up. Pick the shimmy or climb animation here. |

Every signal but Climb Move Changed carries the Climb Point. With Block Action Map on inputbindings, the move keys stop by themselves. If your graph moves the player some other way, stop it on Ledge Grabbed, Ladder Entered and Climb Down Started, and start it again on Pull Up Done, Ladder Exited and Climb Dropped.
