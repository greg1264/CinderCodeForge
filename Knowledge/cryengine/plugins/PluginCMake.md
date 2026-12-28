# Game project CMakeLists.txt (svfire)
tags: plugin, cmake, cmakelists, game plugin, cryengine plugin, add_sources, crygamemodule, uber
about: The game project has ONE CMakeLists.txt in the Code folder. Files are added only inside add_sources blocks; nothing else is touched.
status: reference (matches the app's CMake rules)
---
The game project has **one** `CMakeLists.txt`, in the `Code` folder. `Components` has none.

**Shape of the real file, top to bottom**
```cmake
# engine setup: cmake_minimum_required / set(CRYENGINE_DIR ...) / include(...) / add_subdirectory(...)  -> never touch
start_sources()
sources_platform(ALL)
add_sources("Components_uber.cpp"
	PROJECTS Game
	SOURCE_GROUP "Components"
		"Components/MyComponent.cpp"
		"Components/MyComponent.h"
)
end_sources()

CryGameModule(Game FORCE_SHARED PCH "StdAfx.cpp" SOLUTION_FOLDER "Project")   # correct as it is: never change
# target_include_directories / add_library(svopus ...) / warnings / launcher targets -> never touch
#BEGIN-CUSTOM
#END-CUSTOM
```

**The other blocks (leave them alone)**
- `add_sources("Code_uber.cpp" ... SOURCE_GROUP "Root")`: GamePlugin and StdAfx only.
- `add_sources("GameTokenSchematyc_uber.cpp" ...)`: GameTokenSchematyc only.
- `if(EXISTS ".../CVarOverrides.h")` and `if(EXISTS ".../EngineDefineOverrides.h")` blocks: never touch.
- `add_sources("NoUberFile" ... SOURCE_GROUP "Simple Nodes")`: the `Nodes/` folder (Tools › Simple Nodes).
- A component that includes the whole `GameTokenSchematyc.h` gets its own `add_sources("NoUberFile" ...)` block with a `#` comment line above it.

**Rules**
- Source files go only inside `add_sources(...)` blocks, between `start_sources()` and `end_sources()`.
- One file per line, two tabs in front, in quotes, forward slashes, relative to the Code folder.
- A normal component goes in the `Components_uber.cpp` block: `.cpp` with the other `.cpp` lines, `.h` with the other `.h` lines.
- Never change `start_sources()`, `end_sources()`, `CryGameModule(...)`, `set(...)`, `include(...)` or `add_library(...)`.
- Never use `CryEngineModule` here, and never `sources_platform(ALL File.h File.cpp)`: `sources_platform(ALL)` takes no files.
- After editing, just Build in Visual Studio (ZERO_CHECK re-runs CMake), or right-click Game.cryproject › Open CMake GUI.
- **Never** right-click Game.cryproject › Generate Solution: it rewrites CMakeLists.txt from a folder scan and throws away everything outside `#BEGIN-CUSTOM`.

Sandbox editor plugins are different: they have their own CMakeLists.txt with `CryEditorPlugin(...)` (see Editor plugin skeleton).
