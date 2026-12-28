# 4.21 Placing models in game: Brush Spawner: Placing models in game: Brush Spawner: in detail
tags: placing, models, game, brush, spawner, logic-in-schematyc, svfire, manual, cryengine
about: Brush Spawner lets the player build in game: hay bales, fences, walls.
status: reference (svfire manual v48)
---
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
