# 7.11 C# with CryMonoBridge: Gotchas
tags: with, crymonobridge, built-in, svfire, manual, cryengine
about: Most bridge problems come from Mono not running, from timing, or from a C# delegate that has been freed.
status: reference (svfire manual v48)
---
### Gotchas
Most bridge problems come from Mono not running, from timing, or from a C# delegate that has been freed.

| Symptom | Cause | Fix |
| --- | --- | --- |
| No "Initializing .NET/Mono" line in the log, and Part 2 does nothing | No .cs file in Assets and no managed plug-in, so Mono never started | Add any .cs file under Assets |
| C# throws MissingMethodException or an "ECall" error | The internal call ran before C++ registered it (for example in ICryEnginePlugin.Initialize), or a namespace, class or method name doesn't match | Call it from OnGameStart, OnGameplayStart or later, and check the names letter for letter |
| Linker error: unresolved CMonoClass, CMonoMethod or CMonoDomain | Those wrapper classes live inside the bridge module and aren't exported to your plugin | From C++, use only gEnv->pMonoRuntime virtual functions plus Options A to C |
| Crash when C++ fires a callback | The delegate was garbage-collected, or it went stale after mono_reload | Keep it in a static field. After mono_reload, enter game mode again before C++ fires. |
| Crash when calling across from a worker thread | Mono calls must run on the main thread | Queue the event and fire it from your main update |
| C# component disappears from levels after renaming the class | No fixed Guid | Always set Guid in [EntityComponent] |
| UnmanagedFunctionPointer or Marshal not found | Missing using lines | Add using System; using System.Runtime.InteropServices; using CryEngine; |
| C# compile error on newer syntax such as $"..." or => members | The editor's built-in compiler may be older | Use the older syntax shown in this chapter |
| Crash inside RegisterFunctions | Plugin built with a different compiler than the engine (std::function layout differs) | Build your plugin with the same Visual Studio version as the engine (chapter 3.13) |
