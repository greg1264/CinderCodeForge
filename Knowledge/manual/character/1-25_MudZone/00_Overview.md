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
