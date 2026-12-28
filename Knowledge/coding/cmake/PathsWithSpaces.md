# Paths with spaces and lists in CMake
tags: path, spaces, quotes, list, semicolon, variable, cmake_current_source_dir, cmake_source_dir, join, copy, separate arguments
about: When to quote a variable, and which of the folder variables to use.
status: compiled and checked with CMake 3.28
---
```cmake
set(ASSETS "${CMAKE_CURRENT_SOURCE_DIR}/a b.txt")            # one path, quoted
if(NOT EXISTS "${ASSETS}")
	message(FATAL_ERROR "missing: ${ASSETS}")
endif()
file(COPY "${ASSETS}" DESTINATION "${CMAKE_BINARY_DIR}/out")

set(FILES one.cpp two.cpp)                                    # a list: really "one.cpp;two.cpp"
list(APPEND FILES three.cpp)
list(LENGTH FILES COUNT)
```

| Variable | Folder |
|---|---|
| CMAKE_SOURCE_DIR | of the topmost project, wrong when yours is a part of another |
| CMAKE_CURRENT_SOURCE_DIR | of this CMakeLists.txt |
| CMAKE_CURRENT_LIST_DIR | of the file being read, also in an included .cmake |
| CMAKE_CURRENT_BINARY_DIR | where this part is built |

- Quote paths always. Quote lists only where one text is meant: `add_executable(x "${FILES}")` looks for one file with that whole name.
- Forward slashes work everywhere. A backslash starts an escape: "C:\new" holds a line break.
- An empty variable in `if(${X} STREQUAL "a")` is an error. Write `if("${X}" STREQUAL "a")`.
