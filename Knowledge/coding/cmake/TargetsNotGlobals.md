# Include folders and libraries in CMake
tags: cmake, target_include_directories, target_link_libraries, include path, private, public, link library, target, cannot open include file
about: Give each target what it needs, instead of setting it for everything.
status: compiled and checked with CMake 3.28
---
```cmake
add_library(tool STATIC ${HERE}/tool.cpp ${HERE}/include/tool.h)
target_include_directories(tool PUBLIC ${HERE}/include)       # also for everybody who links to it
target_compile_features(tool PUBLIC cxx_std_17)

add_executable(game ${HERE}/main.cpp)
target_link_libraries(game PRIVATE tool)                      # brings the include folder along
```

| Word | This target | Those who link to it |
|---|---|---|
| PRIVATE | yes | no |
| PUBLIC | yes | yes |
| INTERFACE | no | yes |

- include_directories and link_libraries work for everything after them and make an order nobody understands.
- "Cannot open include file" is a missing target_include_directories, "unresolved external" a missing target_link_libraries.
- Link to the target name, not to a path ending in .lib. Then Debug and Release fit by themselves.
- PDB, .sln and .vcxproj are made by CMake. Changes in the Visual Studio settings are gone after the next run.
