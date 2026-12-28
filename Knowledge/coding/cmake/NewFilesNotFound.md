# I added a .cpp and the linker doesn't see it
tags: add file, new source, unresolved external, glob, configure_depends, cmake run, source list, vcxproj, sources, generate again
about: List new files and run CMake again; what file(GLOB) does and doesn't do.
status: compiled and checked with CMake 3.28
---
```cmake
set(SOURCES
	${SRC}/a.cpp
	# ${SRC}/new.cpp        <- one line per file, then CMake runs by itself at the next build
)
add_executable(listed ${SOURCES})

file(GLOB_RECURSE FOUND CONFIGURE_DEPENDS ${SRC}/*.cpp)          # looks for new files at every build
add_executable(globbed ${FOUND})
```

- A new file in Explorer isn't in the project. You get no "file missing", but LNK2019 for its functions.
- file(GLOB) without CONFIGURE_DEPENDS only looks when CMake runs. New files need a manual run then.
- With a list, a forgotten line shows up in a review. With GLOB, a leftover copy (`Door - Copy.cpp`) is compiled too and gives double definitions.
- Adding the file in Visual Studio changes the .vcxproj, and the next CMake run throws that away.
- CRYENGINE's lists: cryengine/plugins/CMakeFilesNotListed.
