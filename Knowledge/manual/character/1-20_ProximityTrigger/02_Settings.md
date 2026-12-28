# 1.20 Proximity Trigger: Settings
tags: proximity, trigger, character, svfire, manual, cryengine
about: All filters that are set must pass.
status: reference (svfire manual v48)
---
### Settings

| Property | What it does |
| --- | --- |
| Shape | Box or Sphere. Default Box. |
| Size | Box: metres, full width (X), depth (Y) and height (Z). Default 4, 4, 2. |
| Radius | Sphere: metres. Default 3. |
| Offset | Middle of the shape from the entity's origin, in its own axes. Default 0, 0, 1. |
| Player Only | Only the Local Player counts. Default off. |
| Entity Types | Only entities (or their parents) with one of these Entity Types, comma separated. Empty: any. |
| Team Filter | Any, Neutral, Team 1 (player and allies) or Team 2 (enemies). Any: no filter. |
| Once | Stops after the first Entered (no Left). Reset Trigger arms it again. |
| Check Interval | Seconds between checks; 0 checks every frame. Default 0.1. |
| Enter Channel, Leave Channel | Also send a Named Signal on this channel. Empty: none. |
| Enabled | Off: no checks and no signals. Default on. |
| Debug Draw | Draw the shape in game: yellow empty, green occupied, grey off. |

All filters that are set must pass. Player Only with a Team Filter of Team 2 lets nothing in.
