# Namespaces
tags: namespace, using namespace, scope, ::, anonymous namespace, std::, name clash, nested namespace
about: Group names so they don't clash, and keep helper functions private to one .cpp.
status: tested (compiled with g++ -std=c++17 -Wall -Wextra -Werror and run)
---
- `namespace Game { ... }` puts names inside `Game::`.
- Nested in one line: `namespace Game::UI { }` (C++17).
- An unnamed namespace `namespace { }` in a .cpp makes its contents private to that file (like `static`).
- `using namespace std;` in a .cpp is OK-ish; NEVER in a header (it leaks into every file that includes it).
- `::Name` means the global one.

```cpp
#include <cstdio>

namespace Game::Math
{
    constexpr float Pi = 3.14159265f;
    float DegToRad(float deg) { return deg * Pi / 180.0f; }
}

namespace
{
    // only this .cpp can see this helper
    int s_calls = 0;
    void CountCall() { ++s_calls; }
}

int main()
{
    CountCall();
    std::printf("%.4f\n", Game::Math::DegToRad(90.0f));

    using Game::Math::DegToRad;       // bring in just one name
    CountCall();
    std::printf("%.4f, calls %d\n", DegToRad(180.0f), s_calls);
    return 0;
}
```
