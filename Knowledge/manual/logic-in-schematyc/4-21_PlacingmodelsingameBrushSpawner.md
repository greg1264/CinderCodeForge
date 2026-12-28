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

## 4.21 Placing models in game: Brush Spawner: in detail
Brush Spawner lets the player build in game: hay bales, fences, walls. It needs no graph to work, but a graph picks the model and can place from any key.

| Part of the graph | What it does |
| --- | --- |
| Interact Signal, Switch on Text | Something sends interact with the model's name in Text: a menu button or an item. Each case is one model. |
| Set Brush Model | Model: the .cgf to place. It changes the ghost at once. |
| Start Placing | The ghost appears. Placing Changed (true) is sent. |
| Raycast Signal, Branch on Bool, Switch on Text 2 | The player used something (Text 2 = use) while the ray hit. |
| Branch on the variable | Only place while a brush is selected (selectbrusg in the figure). |
| Place Piece | Puts a piece where the ghost is. Placed is false when the ray finds no terrain or the cell is taken. |


### Settings

| Property | What it does |
| --- | --- |
| Model | The .cgf the ghost shows and Place Piece puts down. |
| Ghost Material, Blocked Material | Optional: a see-through green for the ghost, red where it cannot go. Empty uses the model's own. |
| Placed Types | Entity Types each piece gets, e.g. placed,wall. Default placed. |
| Grid Size | Snap step in metres on X and Y, lined up with world 0,0. Default 0.5. |
| Height Offset | Metres above the terrain. Default 0. |
| Rotate Step | Degrees per turn. Default 90. |
| Max Distance | Furthest the ray looks for terrain. Default 20 m. |
| Keep Placing | On: the ghost stays after placing. Off: one piece, then it stops. Default on. |
| One Per Cell | A cell with a piece in it is blocked. Default on. |
| Solid | Pieces block movement and the raycast. Default on. |
| Automatic Input | Place, Rotate and Cancel Key work with no wiring. Default on. |
| Place / Rotate / Cancel Key | Key names: mouse1, r, x. |
| Action Map | Keys are ignored while it is off, e.g. a menu is open. Default inputbindings. |
| Debug Draw | Green or red grid cell under the ghost. |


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

## 4.21 Brush Spawner: in pictures

