# 5.17 Engine change: game flow nodes: When it goes wrong
tags: engine, change, game, flow, nodes, tools, svfire, manual, cryengine
about: When it goes wrong: Symptom, Game build fails on IGameFlowNodes.h
status: reference (svfire manual v48)
---
### When it goes wrong

| Symptom | Cause and fix |
| --- | --- |
| NOT registered: ... has no game flow nodes | CMake wasn't run before building CrySchematyc. Run it, build again. |
| Game build fails on IGameFlowNodes.h | The engine change isn't unzipped yet: Game includes the new header. |
| My Sequentializer doesn't replace the built-in one | Templates and Save as new make a new GUID. Only the game's Sequentializer.cpp keeps the built-in's GUID. |
