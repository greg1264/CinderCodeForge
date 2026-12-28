# 4.21 Placing models in game: Brush Spawner: Nodes and signals
tags: placing, models, game, brush, spawner, logic-in-schematyc, svfire, manual, cryengine
about: From C++: CBrushSpawnerComponent in Components/BrushSpawner.h has every node as a function, Set and Get for every property, and IBrushSpawnerListener with Brush
status: reference (svfire manual v48)
---
### Nodes and signals

| Node and pins | What it does |
| --- | --- |
| **Start / Stop / Toggle Placing** | Shows or hides the ghost. |
| **Is Placing** ['m', 'Out: Placing'] | True while the ghost is up. |
| **Place Piece** ['m', 'Out: Placed, Entity'] | Places a piece where the ghost is. Entity is the new piece. |
| **Rotate Piece** | Turns the ghost by Rotate Step. |
| **Set / Get Brush Model** ['m', 'In / Out: Model'] | What gets placed. |
| **Remove Last Piece** ['m', 'Out: Removed'] | Takes away the newest piece this spawner placed: an undo. |
| **Placing Changed (signal)** ['m', 'Placing'] | True when the ghost came up, false when it went away. |
| **Piece Placed (signal)** ['m', 'Entity, Position, Model'] | A piece was placed: the new entity, its grid point and its model. |

From C++: CBrushSpawnerComponent in Components/BrushSpawner.h has every node as a function, Set and Get for every property, and IBrushSpawnerListener with BrushSpawnerSignals::AddListener for the two signals.
