# Which changes need a fresh CMake folder
tags: cmakecache, delete cache, generator changed, reconfigure, build folder, stale, compiler changed, clean, cmake error, does not match
about: What CMake remembers, and when deleting the build folder is the answer.
status: CMake's documented behaviour; not a code example
---
CMakeCache.txt keeps the compiler, the generator, every found library and every option from the first run.

| Changed | Do |
|---|---|
| a source file, CMakeLists.txt | nothing, or run CMake again |
| the default in `option(X "" ON)` | the old value stays: `cmake -DX=ON ...` |
| a library moved or was updated | delete its `..._DIR` entry, or the cache |
| another Visual Studio version, 32/64 bit | a new build folder |
| the source folder was moved or copied | a new build folder |

```

cmake -S . -B build -G "Visual Studio 17 2022" -A x64
cmake --build build --config Release
cmake --fresh -S . -B build
```

- `--fresh` (CMake 3.24 and up) forgets the cache and starts again.
- Always build in an own folder (-B build). A CMakeCache.txt next to the sources spoils every later try, and git picks up hundreds of files.
- "The source ... does not match the source ... used to generate cache" means exactly the last table row.
- Delete only the build folder. Look inside first: some people keep their .sln settings or assets there.
