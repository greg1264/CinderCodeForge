# CMake: files not listed
tags: cmake, cmakelists, files not listed, sources, start_sources, end_sources, add_sources, add to cmake
about: What the checker looks for and how a missing .h/.cpp is added to the game's CMakeLists.txt.
status: reference (matches the app's CMake rules)
---
**What the app checks**
- Every `.h` / `.cpp` of a component must appear in `Code/CMakeLists.txt`.
- If a file is open or attached and not listed, the checker reports it as missing.
- A file listed twice, or a `.cpp` without its `.h`, is also a mistake.

**How to add the lines**
- Only with EDIT FILE edits that add file lines inside the right `add_sources(...)` block. Never write the whole file, never rewrite a block.
- Normal component: the `Components_uber.cpp` block.
```cmake
		"Components/MyComponent.cpp"
		"Components/MyComponent.h"
```
- A component that includes the whole `GameTokenSchematyc.h` gets its own `add_sources("NoUberFile" ...)` block with a comment line above saying why.
- Simple Nodes (`Nodes/` folder) go in the `NoUberFile` block with `SOURCE_GROUP "Simple Nodes"`.
- Easiest: File › Add files to CMakeLists.txt in the app (or `ADD TO CMAKE` in the answer). It adds the lines and makes a backup.

**Rules**
- Never write a file name you have not seen exists. If the file looks cut off, say so; don't fill in the rest from memory.
- Do not invent CMake macros. Do not change `CryGameModule(...)`.
- After the change, Build in Visual Studio (ZERO_CHECK re-runs CMake). Never use Generate Solution.
