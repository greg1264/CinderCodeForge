# Modern C++ practices that matter in CryEngine
tags: modern c++, c++17, c++20, cryengine, smart pointers, move, const, range for
about: Practical modern C++ rules that keep CryEngine components and plugins safe and readable.
status: reference
---
- Prefer `const` and `const&` parameters. CryEngine code is full of mutable state; extra const helps.
- Use range-based for loops. Avoid raw index loops unless you need the index.
- Prefer `std::unique_ptr` / `std::shared_ptr` only when ownership is truly shared; most CryEngine objects are owned by the entity system or by Cry’s own allocators.
- Do not mix Cry’s `IEntity` lifetime with raw `new` / `delete` of components. Let the entity system create and destroy them.
- Avoid exceptions across engine boundaries. CryEngine 5.7 is generally exception-free in game code.
- Use `CRY_ASSERT` / `CryLog` instead of throwing.
- When you need a GUID, always generate a fresh one. Never reuse.

If the AI suggests a C++20 feature that your toolchain does not support, fall back to C++17 equivalents.
