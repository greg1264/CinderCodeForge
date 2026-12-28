# Different settings for Debug and Release
tags: generator expression, debug, release, config, cmake_build_type, compile definitions, profile, multi config, $<config>, ndebug
about: Why if(CMAKE_BUILD_TYPE) does nothing in Visual Studio, and what works.
status: compiled and checked with CMake 3.28
---
Visual Studio builds all configurations from one CMake run. At that time nobody knows yet whether it is Debug or Release, so CMAKE_BUILD_TYPE is empty.

```cmake
target_compile_definitions(game PRIVATE
	$<$<CONFIG:Debug>:MYGAME_CHECKS=1>
	$<$<NOT:$<CONFIG:Debug>>:MYGAME_CHECKS=0>)

target_compile_options(game PRIVATE $<$<CXX_COMPILER_ID:MSVC>:/W4 /permissive->)

add_custom_command(TARGET game POST_BUILD
	COMMAND ${CMAKE_COMMAND} -E copy_if_different $<TARGET_FILE:game> ${CMAKE_BINARY_DIR}/out_$<CONFIG>.bin
	VERBATIM)
```

- `if(CMAKE_BUILD_TYPE STREQUAL "Debug")` is right for Ninja and Makefiles, and silently false in Visual Studio.
- Generator expressions are filled in while building. message() shows them as plain text.
- `$<TARGET_FILE:game>` is the finished file with its folder. Never put "Debug/game.exe" together by hand.
- CRYENGINE's third configuration is called Profile. `NOT Debug` covers both that and Release.
