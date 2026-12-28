# Variables and basic types
tags: variable, type, int, float, double, bool, char, auto, size_t, uint32_t, int64_t, declare, initialize
about: Which number/text types to use, how to declare and initialize them, and the sizes you can count on.
status: tested (compiled with g++ -std=c++17 -Wall -Wextra -Werror and run)
---
- Always give a variable a starting value. An uninitialized int holds garbage.
- Use `{}` to initialize: `int x{5};` (it refuses narrowing like `int x{2.7};`).
- `int` is 32-bit on Windows. Use `int64_t` / `uint32_t` (from <cstdint>) when the size matters (files, network, IDs).
- `float` has ~7 digits of precision, `double` ~15. Write float literals with an `f`: `1.5f`.
- `size_t` is what `.size()` returns: unsigned, never negative.
- `auto` takes the type from the right side: `auto n = v.size();` is `size_t`.

Common mistakes:
- `float f = 1/3;` is 0, because 1/3 is integer division. Write `1.0f/3.0f`.
- Comparing int with size_t (`for (int i = 0; i < v.size(); ++i)`) gives a signed/unsigned warning: use `size_t i`.

```cpp
#include <cstdint>
#include <cstdio>
#include <vector>

int main()
{
    int count{3};                 // whole number, 32-bit on Windows
    float speed{2.5f};            // 'f' = float literal
    double precise{1.0 / 3.0};    // 15 digits
    bool alive{true};
    char letter{'A'};
    uint32_t id{4000000000u};     // fixed size, unsigned
    int64_t big{9000000000LL};    // fixed size, 64-bit

    std::vector<int> v{1, 2, 3};
    auto n = v.size();            // auto -> size_t

    std::printf("%d %.1f %.5f %d %c %u %lld %zu\n",
                count, speed, precise, alive ? 1 : 0, letter, id, static_cast<long long>(big), n);
    std::printf("sizes: int %zu, long long %zu, float %zu, double %zu\n",
                sizeof(int), sizeof(long long), sizeof(float), sizeof(double));
    return 0;
}
```
