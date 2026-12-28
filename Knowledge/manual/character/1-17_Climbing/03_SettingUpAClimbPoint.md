# 1.17 Climbing: Setting up a Climb Point
tags: climbing, character, svfire, manual, cryengine
about: Make an entity for the ledge or ladder, add a Mesh if it needs something to see, and add Climb Point from the Game group.
status: reference (svfire manual v48)
---
### Setting up a Climb Point
Make an entity for the ledge or ladder, add a Mesh if it needs something to see, and add **Climb Point** from the Game group. The entity's origin is the top edge: on the lip of a ledge, or where you climb off a ladder, centred along it.
Tick **Debug Draw** and look at it in the level. Tune Hang Offset until your hanging animation's hands sit on the yellow line.

| Colour | Shows |
| --- | --- |
| Yellow | The edge: Width long, centred on the origin. |
| Red arrow | Into the wall: the way the player faces while climbing. |
| Cyan | Where the feet are while hanging at the top: Hang Offset. |
| Green | Ladder only: its sides and its foot. |
| White | Where the feet land after climbing over: Climb Over Offset. |


| Property | What it does |
| --- | --- |
| Enabled | Can be grabbed. Turning it off while someone is on it makes them drop. Default on. |
| Climb Mode | Ledge: hang, shimmy and pull up. Ladder: climb up and down. Default Ledge. |
| Width | Metres along the edge, centred on the origin. Shimmying stops at its ends, so give it the whole length of the ledge. 0 is a single spot. Default 1. |
| Height | Ladder only: how far below the origin the feet can go. Default 3. |
| Hang Offset | Where the feet (the player's origin) are while hanging at the top, from the origin: -Y is out from the wall, -Z is down. Ladder: Y is how far back from the ladder, Z the highest the feet go. Default 0, -0.35, -1.9. |
| Climb Over Offset | Where the feet land after pulling up or climbing off the top. Default 0, 0.5, 0. |
| Allow Climb Over | Can pull up or climb off the top here. Off for a ledge with a wall above it. Default on. |
| Allow Climb Down | Try Grab while standing on top near the edge climbs down onto it. Default on. |
| Debug Draw | Draws the coloured lines, in the editor and in game mode. Default off. |
