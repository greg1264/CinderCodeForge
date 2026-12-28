# 1.25 Mud Zone
tags: mud, zone, character, svfire, manual, cryengine
about: Mud Zone: a box of mud. Feet and wheels sink, things slow down, footprints and tire ruts appear and busy ground turns rutted, then churned. 
status: reference (svfire manual v48)
---

# 1.25 Mud Zone
Mud Zone: a box of mud. Feet and wheels sink, things slow down, footprints and tire ruts appear and busy ground turns rutted, then churned. The terrain itself is never dug.

> **Quick start**
> 1. Empty entity over the muddy ground. Add **Mud Zone** (Physics).
> 2. Set **Size** (default 20, 20, 2) so the box covers the mud. Tick **Debug Draw** to see it.
> 3. Tracks group: pick a **Footprint Material** and a **Tire Material** (Decal shader).
> 4. Wear Tiles group: pick a **Rutted Material** and a **Churned Material**.
> 5. Ctrl+G, then walk and drive through it.


> **Tip**
> Start with the defaults: characters sink 0.25 m and slow down, cars lose grip on muddy wheels and leave paired ruts, deeper ones when fast.


> **Common Mistake**
> No footprints: the decal material is missing or failed to load. The log warns once per play. Use a material with the Decal shader.


### It works if…

**It works if…**
- Walking in sinks the feet and slows him; leaving brings him back up.
- Footprints alternate left and right behind him.
- A few passes over one spot turn that tile rutted, then churned.

*Every setting and node is on the next pages: "1.25 Mud Zone: in detail".*

## 1.25 Mud Zone: in detail
What counts comes from physics: living = Character (player, AI, animals), wheeled vehicle = Vehicle, rigid body = Object. Something is in the mud when the ground under its middle is inside the box. Sinking lowers only the MODEL; the physics capsule stays put. Overlapping zones: the deepest wins, and walking from one to the next doesn't pop.

### Settings

| Group | Settings (defaults) |
| --- | --- |
| Box | **Size** 20, 20, 2, **Offset**, **Follow Terrain** on (the mud reaches the terrain where it slopes out of the box), **Edge Fade** 1 m (0 = hard edge), **Enabled**, **Debug Draw**. |
| Affects | **Characters** on, **Vehicles** on, **Objects** off. |
| Sink | **Character Depth** 0.25 m, **Object Depth** 0.15, **Vehicle Depth** 0.12 (only with **Sink Vehicle Model**, off), **Still Extra** 0.1 (more while standing still), **Sink Speed** 0.3 m/s, **Rise Speed** 1. |
| Slow | **AI Speed Scale** 0.6 (AI on the Navigator), **Character Drag** 2, **Wheel Grip** 0.4 (1 = no change), **Grip** **Loss Time** 0.3 s, **Grip Recover Time** 3 s, **Vehicle Roll Drag** 0.6, **Object Drag** 1.5. |
| Tracks | **Footprint / Deep Footprint / Tire / Deep Tire Material**, **Footprint Width** 0.3, **Length** 0.4, **Step** **Length** 0.75, **Foot Spacing** 0.3, **Tire Width** 0.35, **Tire Spacing** 1.6, **Tire Segment** 0.8, **Deep At** 0.6 (share of the depth), **Fast Speed** 6 m/s (deep set too), **Max Tracks** 200 (then the oldest is reused), **Track Lifetime** 0 (keep), **Projection Depth** 1, **Sort Priority** 20. |
| Wear Tiles | **Tile Size** 2 m, **Smooth / Rutted / Churned Material** (Smooth usually empty), **Rutted At** 1, **Churned** **At** 3, **Character Wear** 0.25 per metre, **Vehicle Wear** 1.5, **Object Wear** 0.3, **Recover Per Second** 0, **Random Turn** on, **Tile Overlap** 1.2, **Projection Depth** 1, **Sort Priority** 10 (below the tracks). |


> **Common Mistake**
> The car hops in mud: Sink Vehicle Model moves the car's model, and that can move its physics too. Leave it off; the ruts show the mud.


### Nodes

| Node and pins | What it does |
| --- | --- |
| **Is Entity In Mud** ['m', 'In: Entity. Out: In Mud'] | True while that entity is in this zone. |
| **Get Entity Mud** ['m', 'In: Entity. Out: Found, Sink, Slow'] | How far its model is down and how much of the slow it gets right now. |
| **Get In Mud Count / Get In Mud Entity** ['m', 'Count; Index -> Entity'] | Walk the list of what is in the mud. |
| **Set / Is Mud Enabled** ['m', 'Enabled'] | Off: everything in it rises and gets Mud Left. |
| **Add / Get / Reset Mud Wear** ['m', 'Position, Amount'] | Wear by hand (an explosion, a herd). Reset = every tile smooth. |
| **Clear Mud Tracks** | Removes every footprint and rut this zone made. |
| **Set / Get Mud Sink Depth, Slow, Grip, Edge,** **Track Materials, Wear Materials, Size, Debug** **Draw** ['m', "the group's values"] | Change a whole group in game. All of it goes back to the Properties values when game mode ends. |
| **Mud: Is In Mud / Get Mud State** ['m', 'In: Entity. Out: In Mud, Sink, Slow, Zone'] | Global nodes: ask about any entity without knowing the zone. |


### Signals

| Signal and pins | When |
| --- | --- |
| **Mud Entered** ['m', 'Entity, Kind'] | Something stepped or drove in (Kind: Character, Vehicle, Object). |
| **Mud Left** ['m', 'Entity, Kind'] | It went out or was removed. |
| **Mud Wear Changed** ['m', 'Tile, Level, Position'] | A tile switched its look: 0 smooth, 1 rutted, 2 churned. |

From C++: **CMudZoneComponent** in Components/MudZone.h (Set / Get for every group, put back when game mode ends). **IMudZoneListener** with MudZoneSignals::AddListener hears the three signals. MudZones::IsInMud, GetSinkDepth, GetSlow, GetSpeedScale, GetWheelMud and GetZoneOf answer for any entity; the Basic AI Navigator already asks GetSpeedScale.

