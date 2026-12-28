# 5.17 Engine change: game flow nodes: What a flow node can have
tags: engine, change, game, flow, nodes, tools, svfire, manual, cryengine
about: What a flow node can have: Part, **Flow inputs and outputs**, **Data pins**, **Repeated pins**, **Settings**, **Remembered values**, **No flow input**
status: reference (svfire manual v48)
---
### What a flow node can have

| Part | What it is |
| --- | --- |
| **Flow inputs and outputs** | Any number, up to 64 a side. Each flow input runs the node. |
| **Data pins** | Bool, Int, Float, String, Entity, Vec3. Inputs have defaults. |
| **Repeated pins** | One copy per a setting's value (Out 1 ... Out N), up to 256. |
| **Settings** | Whole numbers in the node's properties panel, saved with the graph. |
| **Remembered values** | Kept for each entity while the game runs. |
| **No flow input** | A data node: it runs when a node reading its outputs runs; the input that changed counts as fired. |
| **A built-in node's GUID** | The game node takes its place, and graphs keep their wires. |
