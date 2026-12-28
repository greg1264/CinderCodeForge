# 7.11 C# with CryMonoBridge: C# with CryMonoBridge: in detail, How the pieces fit
tags: with, crymonobridge, built-in, svfire, manual, cryengine
about: CryMonoBridge is the engine's C# plugin, in the CryManaged part of the engine source.
status: reference (svfire manual v48)
---
## 7.11 C# with CryMonoBridge: in detail
CryMonoBridge is the engine's C# plugin, in the CryManaged part of the engine source. It runs Mono, and C# code reaches the engine through it automatically. Game.dll and C# talk to each other through one of three small hooks, Options A to C. This chapter is the CryMonoBridge guide of Sep 29, 2026; its code was checked against the engine's CryManaged and CryCommon source.

### How the pieces fit
**Your C# code**
Assets/*.cs components and plug-ins
**CESharp Core**
Entity, Input, Log, Engine.* wrappers
**SWIG layer**
Global.gEnv, generated from SWIG/*.i
**CryMonoBridge**
Runs Mono, registers internal calls
**Your C++ plugin (Game.dll)** Options A to C
Schematyc components, gEnv calls
gEnv
**Engine: CryCommon interfaces through gEnv**
IEntitySystem, IGameTokenSystem, IRenderer, IPhysicalWorld and the rest
*How C#, the bridge, Game.dll and the engine connect.*
Part 1 is the left column, which works on its own. Part 2 is the sideways arrow between Game.dll and C#.
