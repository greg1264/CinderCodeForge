# 1.13 Doors: A hundred doors
tags: doors, character, svfire, manual, cryengine
about: • Make one door entity and place it a hundred times.
status: reference (svfire manual v48)
---
### A hundred doors
• Make **one** door entity and place it a hundred times. Every copy shares its graph; each has its own Door
properties in the level. A door with logic of its own, a quest door say, gets its own entity. • Cost: a door standing still does nothing per frame worth measuring. Per use press, each listening door checks "is this me?", which is a few comparisons. • Graphs that must tell one door from another should compare **Entity**, not names. Entity ids are always unique; names are only unique while nobody copies a door.
