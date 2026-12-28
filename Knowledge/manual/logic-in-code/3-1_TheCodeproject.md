# 3.1 The Code project
tags: the, code, project, logic-in-code, svfire, manual, cryengine
about: Where the C++ lives, and how a new file gets built.
status: reference (svfire manual v48)
---

# 3.1 The Code project
Where the C++ lives, and how a new file gets built.

> **Quick start**
> 1. All code is in the project's **Code** folder. It builds into one **Game.dll**.
> 2. New file? Add it to **CMakeLists.txt**, in the group it belongs with.
> 3. Start every .cpp with **#include "StdAfx.h"**.
> 4. Generate the solution from the **.cryproject**.
> 5. Close Sandbox and the launcher, then build **Game** in Visual Studio.


> **Tip**
> F5 in Visual Studio starts the right program with the project already set.


> **Common Mistake**
> Build fails with "file in use"? Sandbox or the launcher still has Game.dll open. Close them first.


### It works if…

**It works if…**
- The build finishes with no errors.
- Your new component shows in Sandbox's Add Component list.

*Every setting and node is on the next pages: "3.1 The Code project: in detail".*

## 3.1 The Code project: in detail
Everything in this section lives in the project's **Code** folder and compiles into one library, **Game.dll**. The engine loads it, and every component and node in it appears in Sandbox and in Schematyc.

```cpp
Code/
  CMakeLists.txt            what gets compiled
  GamePlugin.cpp / .h       the entry point
  StdAfx.cpp / .h           precompiled header
  Components/               one file per component or group of nodes
  GameTokenSchematyc/       the large component and node library
```

### Adding a file
A new .cpp is not compiled until it is named in **CMakeLists.txt**. Add it to the group it belongs with and regenerate the solution:

```cpp
add_sources("Components_uber.cpp"
    PROJECTS Game
    SOURCE_GROUP "Components"
        "Components/MyThing.cpp"
        "Components/MyThing.h"
)
```
The first argument is the uber file the sources are merged into, which is why the whole folder compiles as a handful of translation units rather than twenty. Merging has one catch: everything in an uber file shares one set of includes and one namespace scope. **PlayerAbilities.cpp** is listed under **NoUberFile** for exactly that reason, because it pulls in the whole of GameTokenSchematyc.h and the other files in its group never see it.
Every .cpp in this project starts with **#include "StdAfx.h"**. It is the precompiled header, and the build fails without it.

### Building
• Generate the solution from the .cryproject, then build the **Game** project in Visual Studio. • Sandbox and the launcher load the built Game.dll. Close them before a build, because the DLL is locked
while they run. • The CMakeLists also sets the debugger command on the Editor and GameLauncher targets, so F5 starts the right executable with **-project** already pointed at the .cryproject.

