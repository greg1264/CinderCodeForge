# 4.21 Placing models in game: Brush Spawner: Settings
tags: placing, models, game, brush, spawner, logic-in-schematyc, svfire, manual, cryengine
about: Settings: Property, Model, Ghost Material, Blocked Material, Placed Types, Grid Size, Height Offset, Rotate Step
status: reference (svfire manual v48)
---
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
