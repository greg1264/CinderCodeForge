# 7.11 C# with CryMonoBridge
tags: with, crymonobridge, built-in, svfire, manual, cryengine
about: C# components, and calls between C# and Game.dll, through the engine's CryMonoBridge plugin.
status: reference (svfire manual v48)
---
# 7.11 C# with CryMonoBridge
C# components, and calls between C# and Game.dll, through the engine's CryMonoBridge plugin.

> **Quick start**
> 1. Put .cs files anywhere under the project's Assets folder, such as Assets/Scripts. No Visual Studio build is needed.
> 2. Start Sandbox. The Console shows Initializing .NET/Mono... and then .NET/Mono Initialization done.
> 3. A C# component is a class that inherits EntityComponent, with a fixed Guid. It shows in Add Component like a C++ one.
> 4. After editing a .cs file, type mono_reload in the Console to recompile without restarting.
> 5. Game.dll and C# talk through console commands (Option A), internal calls (Option B) or a callback (Option C).


> **Tip**
> Start with console commands (Option A). They need no bridge code. Use them for events, not every-frame data, because everything travels as text.


> **Common Mistake**
> No .cs file under Assets. Then Mono never starts, and none of the C++ and C# hooks work either.


### It works if…

**It works if…**
- The Console shows .NET/Mono Initialization done.
- Spin Test is under MyGame in Add Component, and spins in game mode.

*Every setting and node is on the next pages: "7.11 C# with CryMonoBridge: in detail".*
