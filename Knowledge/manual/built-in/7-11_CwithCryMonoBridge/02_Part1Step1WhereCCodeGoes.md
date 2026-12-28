# 7.11 C# with CryMonoBridge: Part 1, Step 1: where C# code goes
tags: with, crymonobridge, built-in, svfire, manual, cryengine
about: Put your .cs files anywhere inside the project's Assets folder.
status: reference (svfire manual v48)
---
### Part 1, Step 1: where C# code goes
Put your .cs files anywhere inside the project's Assets folder. The editor finds and compiles them on startup. You don't need a Visual Studio build.
1. Create a folder such as Assets/Scripts/. 2. Add a .cs file (Step 2 has one to copy). 3. Start Sandbox. The Console shows Initializing .NET/Mono... and then .NET/Mono Initialization done. 4. Compile errors appear in the Console with file and line. 5. After you edit a .cs file, type mono_reload in the Console to recompile without restarting.
**Why this works:** at startup the bridge checks the Assets folder for .cs files (MonoRuntime.cpp, HasScriptFiles). If it finds none, Mono never starts, and none of Part 2 works either.
The other route is a prebuilt C# DLL listed in the .cryproject as a plug-in of type EPluginType::Managed. The Assets route is simpler to start with.
