# 4.21 Placing models in game: Brush Spawner
tags: placing, models, game, brush, spawner, logic-in-schematyc, svfire, manual, cryengine
about: A ghost model follows the screen centre on a snap grid; a key or a graph places a solid piece there. Picked and placed from graphs.
status: reference (svfire manual v48)
---
# 4.21 Placing models in game: Brush Spawner
A ghost model follows the screen centre on a snap grid; a key or a graph places a solid piece there. Picked and placed from graphs.

> **Quick start**
> 1. Add **Brush Spawner** to the player (Game group). Set **Model** to a .cgf.
> 2. From a graph: **Set Brush Model** to pick what to place, then **Start Placing**.
> 3. Aim. The ghost snaps to Grid Size and sits on the terrain. **R** turns it.
> 4. **Left mouse** places a piece (or **Place Piece** from a graph); **X** stops.
> 5. Placed pieces get Entity Type placed, so the raycast signal sees them like doors.


> **Tip**
> Tick **Debug Draw** while setting up: the cell under the ghost is green where it can go and red where it is blocked.


> **Common Mistake**
> Expecting pieces in the save. They are for the play session only: removed when game mode starts or ends, and not written to the save files yet.


### It works if…

**It works if…**
- The ghost follows the crosshair and snaps to the grid.
- A placed piece blocks the player and the raycast hits it.
- X or Stop Placing makes the ghost go away.

*Every setting and node is on the next pages: "4.21 Placing models in game: Brush Spawner: in detail".*
