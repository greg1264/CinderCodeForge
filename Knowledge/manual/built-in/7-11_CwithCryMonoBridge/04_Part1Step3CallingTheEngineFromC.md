# 7.11 C# with CryMonoBridge: Part 1, Step 3: calling the engine from C#
tags: with, crymonobridge, built-in, svfire, manual, cryengine
about: The API comes in levels.
status: reference (svfire manual v48)
---
### Part 1, Step 3: calling the engine from C#
The API comes in levels. Start with the easy wrappers and drop down a level only when something is missing.

| Level | Where it lives | Example |
| --- | --- | --- |
| Easy wrappers | CESharp/Core/ (Entity, Input, Log, Camera, Physics, Audio) | Entity.Find("Player") |
| Shortcuts to engine systems | Engine.cs | Engine.Console, Engine.Engine3D, Engine.PhysicalWorld, Engine.Timer |
| Raw engine API (SWIG) | Global.gEnv, which mirrors the C++ gEnv | Global.gEnv.pRenderer.GetIRenderAuxGeom() |
| Common calls: |  |  |
|  |  |  |
| **What C# cannot reach:** SWIG only wraps the headers listed in CryMonoBridge/SWIG/*.i. IGameTokens.h is not in that list, so game tokens have no C# API. svfire keeps its lasting values in game tokens (chapter 4.2), so reach them through a small C++ function (Option B). Do the same for anything else that is missing. |  |  |
