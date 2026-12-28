# 1.17 Climbing: The Climber
tags: climbing, character, svfire, manual, cryengine
about: Add it to the player entity.
status: reference (svfire manual v48)
---
### The Climber
Add it to the player entity. Its defaults work for a Mixamo-sized character; most levels only need Grab Distance.

| Property | What it does |
| --- | --- |
| Enabled | Can grab. Turning it off while climbing makes it drop. Default on. |
| Auto Grab Ledges | Grabs a ledge in reach by itself while in the air. Never a ladder. Default on. |


| Property | What it does |
| --- | --- |
| Auto Grab On Ground | Also while standing, facing the ledge. A ledge you just let go of waits until you step out of reach. Default on. |
| Keyboard Input | W, A, S, D and Space work while climbing, with no wiring. Default on. |
| Block Action Map | This action map is off while climbing, so the normal move and jump keys stop. Camera pitch pauses with it. Empty leaves it alone. Default inputbindings. |
| Grab Distance | Metres from the feet to the hang spot, or the ladder, that still counts as in reach. Default 0.8. |
| Grab Angle | Degrees the body may face away from the wall and still grab. 180 grabs facing any way. Default 60. |
| Attach Time | Seconds to slide and turn onto the hang spot after grabbing. Default 0.2. |
| Shimmy Speed | Metres per second sideways along a ledge or ladder. Default 0.8. |
| Ladder Speed | Metres per second up and down a ladder. Default 1.2. |
| Climb Over Time | Seconds to pull up. Match your pull up animation. Default 1.2. |
| Climb Down Time | Seconds to climb down over the edge from on top. Default 1. |
| Up Climbs Over | Up pulls up from a ledge, and climbs off the top of a ladder. Default on. |
| Down Exits Ladder | Down at the foot of a ladder steps off. Default on. |
| Regrab Delay | Seconds after letting go before anything can be grabbed again. Default 0.4. |
| Freeze Mouse Yaw | The mouse cannot turn the body while climbing. Default on. |
| Keep Collider | Pauses the Character Controller but keeps its capsule, so raycasts still hit the player. Off switches physics fully off, like Vehicle Driver. Default on. |
| Debug Draw | The climb state on screen, and a line to the Climb Point in reach. Default off. |
