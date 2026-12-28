# assert and static_assert
tags: assert, static_assert, debug check, CRY_ASSERT, sanity check, precondition, invariant, NDEBUG, compile time check
about: Catch programmer mistakes early in debug builds and at compile time.
status: tested (compiled with g++ -std=c++17 -Wall -Wextra -Werror and run)
---
- `assert(cond)` stops the program in DEBUG builds when cond is false; it disappears in release. Use it for "this can never happen if my code is right", not for user/file errors.
- `static_assert(cond, "message")` checks at compile time (sizes, type rules).
- CRYENGINE has its own: `CRY_ASSERT(cond)` / `CRY_ASSERT_MESSAGE`. Same idea.
- Never put code with side effects inside assert (`assert(Init())`): in release it isn't run at all.

```cpp
#include <cassert>
#include <cstdint>
#include <cstdio>
#include <vector>

struct PackedVertex { float x, y, z; uint32_t color; };
static_assert(sizeof(PackedVertex) == 16, "GPU layout expects 16 bytes");

float SafeDivide(float a, float b)
{
    assert(b != 0.0f && "caller must not divide by zero");
    return a / b;
}

int Get(const std::vector<int>& v, size_t i)
{
    assert(i < v.size());          // programmer error if this fails
    return v[i];
}

int main()
{
    std::vector<int> v{1, 2, 3};
    bool ok = !v.empty();          // do the work outside the assert
    assert(ok);
    std::printf("%d %.2f %d\n", Get(v, 2), SafeDivide(1.0f, 4.0f), ok);
    return 0;
}
```
