# C++ project file: CMakeLists.txt for a small program
tags: CMakeLists.txt, cmake, add_executable, project, C++, build
about: The CMake file that builds one C++ program from a .cpp.
status: tested (cmake configure)
---
- `cmake_minimum_required` then `project` then `add_executable`.
- List every .cpp the program needs. Headers are found via includes, not listed here.
- `target_compile_features` asks for a language version.

```cmake
# CMakeLists.txt
cmake_minimum_required(VERSION 3.16)
project(HiApp LANGUAGES CXX)

add_executable(HiApp
    main.cpp
)

target_compile_features(HiApp PRIVATE cxx_std_17)
```
