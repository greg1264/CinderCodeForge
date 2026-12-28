# Names that clash because files are compiled together
tags: uber file, unity build, anonymous namespace, redefinition, c2084, c2011, helper function, already has a body, namespace
about: Components are compiled in one big file: helpers need a namespace of their own.
status: from the user's own working code (Components/Door.cpp)
---
The project joins the components into Components_uber.cpp. Two files with a helper of the same name then give "already has a body" (C2084) or "redefinition", also in an anonymous namespace.

```cpp
// Named rather than anonymous: this file is in the Components uber file.
namespace DoorDetail
{
bool InGame() { return gEnv != nullptr && gEnv->IsGameOrSimulation(); }
}
```

- Namespace = file name + Detail. Everything that isn't a class member goes in: helpers, constants, the register function.
- No `using namespace` at the top of a file: it leaks into every file after it.
- A missing #include can go unnoticed, because another file in the uber file has it. Include what you use.
- A file that needs GameTokenSchematyc.h or a big library goes in a NoUberFile block of its own.
