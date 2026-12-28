# 5.17 Engine change: game flow nodes: Engine change: game flow nodes: in detail
tags: engine, change, game, flow, nodes, tools, svfire, manual, cryengine
about: A Schematyc function from Game.dll always gets exactly one In and one Out.
status: reference (svfire manual v48)
---
## 5.17 Engine change: game flow nodes: in detail
A Schematyc function from Game.dll always gets exactly one In and one Out. Nodes like Gate or Sequentializer had to live inside CrySchematyc, so each new one meant an engine build. The change adds a small registry to CrySchematyc that Game.dll fills at start: a node described in game code becomes a real Schematyc graph node.
