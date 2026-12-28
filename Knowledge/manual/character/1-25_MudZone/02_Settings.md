# 1.25 Mud Zone: Settings
tags: mud, zone, character, svfire, manual, cryengine
about: Settings: Group, Box, Size, Offset, Follow Terrain, Edge Fade, Enabled
status: reference (svfire manual v48)
---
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
