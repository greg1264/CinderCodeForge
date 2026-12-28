# 4.14 Worked example: the use key
tags: worked, example, the, use, key, logic-in-schematyc, svfire, manual, cryengine
about: One key, three graphs on mplayer: a car gets you in, a door opens, anything else is ignored.
status: reference (svfire manual v48)
---

# 4.14 Worked example: the use key
One key, three graphs on mplayer: a car gets you in, a door opens, anything else is ignored.

> **Quick start**
> 1. **actionkeys**: the key sends playeraction with the action in Text and Text 2.
> 2. **weapons**: Player Action Signal, pick the distance, then **Raycast From Screen** with **Text 2** = the action.
> 3. Raycast From Screen sends raycast itself, with the hit's Types, name and Entity.
> 4. **playerinteractions**: Raycast Signal, Switch on Text 2 (use), Switch on Type.
> 5. vehicle case: **Enter Vehicle**. door case: **Toggle Door**.


> **Tip**
> Keep steps that only vehicles need, such as Is Vehicle Occupied and the enter-or-exit Sequentializer, inside the vehicle case. A door press then never steps them.


> **Common Mistake**
> A Send Signal By Name left in weapons next to a filled Text 2 sends raycast twice: AI lose double health, and a door toggles open and shut in one press.


### It works if…

**It works if…**
- Use on the car gets you in; use on a door opens it.
- Attack does neither.
- One Log line per press on Raycast Signal.

*Every setting and node is on the next pages: "4.14 Worked example: the use key: in detail".*

## 4.14 Worked example: the use key: in detail
Three graphs on mplayer, joined by two named signals. Each graph only does its own job, and everything the next one needs travels on the signal.

| Graph | Starts from | Does | Sends |
| --- | --- | --- | --- |
| actionkeys | The key | Names the action. | playeraction, Text and Text 2 = the action |
| weapons | Player Action Signal | Picks the cast distance. Raycast From Screen, with Text 2 = the action, casts and sends. | raycast: Type = the hit's Types, Text = name, Text 2 = the action, Number = distance, Entity, Bool = hit, Vector = position |
| playerinteractions | Raycast Signal | Keeps use, sorts by Type, then each case does its own checks. | Nothing: Enter Vehicle, Toggle Door |


### Why each piece is there
• **Raycast From Screen's Text 2**: the action goes in, and the node sends raycast with the hit's Types
already on Type. weapons no longer needs Get Types Of Entity or Send Signal By Name. • **Switch on Text 2**: the same raycast answers the attack key too. Anything that is not use is dropped here. • **Switch on Type**: one case per kind of interactive thing, vehicle and door. Anything without a matching Entity Type is dropped. • **Inside the vehicle case**: Is Vehicle Occupied and the enter-or-exit Sequentializer, then Is Entity In Range (4 m, Line Of Sight so it does not work through a wall), then Enter Vehicle. • **Inside the door case**: Is Door Locked, Branch, Toggle Door (chapter 1.13). • **Enter Vehicle and Toggle Door** take the Entity from Raycast Signal, the same run, so the value is there.
Adding something new to use, such as a chest: give it Entity Type chest, add a chest case to the Type Switch, and wire that case to whatever opens it. Nothing else changes.

### The same key also climbs
playerinteractions has a second chain on the use key: **Player Action Signal**, a **Switch [String]** on Text 2, and the **use** case into **Climber::Try Grab** (figure 1.41). It starts from the key, not from the raycast, because a ladder or ledge does not have to be under the crosshair, only in reach.
Both chains answer the same press. With no Climb Point in reach Try Grab does nothing, so the vehicle and door cases above work as before. Chapter 4.15 has the rest.

