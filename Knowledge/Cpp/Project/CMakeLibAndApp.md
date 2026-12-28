# C++ project file: CMakeLists.txt with a library and an app
tags: CMakeLists.txt, cmake, add_library, add_executable, target_link_libraries, project
about: One CMake file that builds a library and a program that uses it.
status: tested (cmake configure)
---
- `add_library` builds the reusable part. `add_executable` builds the program.
- `target_link_libraries` connects them. Prefer the names, not raw paths.
- `target_include_directories` is how the app finds the library headers.

```cmake
# CMakeLists.txt
cmake_minimum_required(VERSION 3.16)
project(HiApp LANGUAGES CXX)

add_library(HiLib
    src/HiLib.cpp
)
target_include_directories(HiLib PUBLIC include)
target_compile_features(HiLib PUBLIC cxx_std_17)

add_executable(HiApp
    src/main.cpp
)
target_link_libraries(HiApp PRIVATE HiLib)
```
