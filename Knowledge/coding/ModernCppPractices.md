# Modern C++ practices that matter here
tags: modern c++, c++17, c++20, const, range for, unique_ptr, exceptions, cryengine style
about: Practical modern C++ rules for code that lives next to CryEngine or in plain tools.
status: reference
---
**Prefer**
- `const` and `const&` parameters wherever possible.
- Range-based `for` loops. Use an index loop only when you need the index.
- `std::optional`, `std::string_view` (C++17), and structured bindings when they make the code clearer.
- Return values or out-parameters for errors in game-style code.

**Avoid or use carefully**
- Exceptions across engine boundaries. CryEngine 5.7 game code is generally exception-free. Prefer `CryLog` / `CRY_ASSERT` or simple return codes.
- `std::unique_ptr` / `std::shared_ptr` for objects the entity system or Cry’s allocators already own.
- Raw `new` / `delete` of components. Let the entity system create and destroy them.
- C++20 features if the toolchain or the rest of the codebase is C++17. Fall back to C++17 equivalents.

**GUID rule (always)**
- Every new component type and every `SCHEMATYC_MAKE_ENV_FUNCTION` needs its own fresh GUID.
- Write `{NEW-GUID}` in answers. The app replaces it. Never copy a GUID from another component or from the engine source.

**Example (safe style)**
```cpp
void Process(const std::vector<int>& values)
{
    for (int v : values)
    {
        if (v < 0)
            continue;
        // ...
    }
}
```
