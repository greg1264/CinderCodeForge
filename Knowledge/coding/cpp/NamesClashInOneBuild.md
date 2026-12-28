# "Already defined" only in the unity build
tags: uber file, unity build, jumbo, redefinition, anonymous namespace, static function, duplicate symbol, lnk2005, c2084, helper function clash
about: Several .cpp files compiled as one share their helpers' names.
status: compiled and checked with g++ 13
---
CRYENGINE compiles many .cpp files as one ("uber files"). Two files with an own `static float Clamp01(float)` or `namespace { const float kSpeed; }` clash then, although each builds fine alone.

```cpp
namespace DoorHelpers                              // named after the file, not anonymous
{
constexpr float kMaxSpeed = 5.0f;
float Limit(float value) { return std::min(value, kMaxSpeed); }
}

float CDoor::Step(float value) { return DoorHelpers::Limit(value); }
```

- The error comes and goes when files are added, because the grouping changes. It isn't the file you just touched.
- `using namespace X;` at the top of a .cpp also counts for all files after it in the group.
- `#define` without `#undef` leaks into the next file.
- A function written in a header needs `inline`, or every .cpp that includes it defines it again (LNK2005).
- The other direction: a missing #include stays unnoticed because another file of the group had it. Test the file alone.
