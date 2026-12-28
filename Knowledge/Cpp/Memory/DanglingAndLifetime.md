# Object lifetime: dangling pointers, references and iterators
tags: dangling, lifetime, crash, use after free, invalid pointer, iterator invalidation, scope, stack, heap, destroyed, access violation, 0xDDDDDDDD, 0xCDCDCDCD
about: The most common crash causes in C++ and how to avoid them.
status: tested (compiled with g++ -std=c++17 -Wall -Wextra -Werror and run)
---
- Stack objects die at the closing `}` of their block. Pointers/references to them are then dangling.
- `std::vector` re-allocates when it grows: pointers, references and iterators to its elements go bad after push_back/insert/erase/resize. Store indices or ids instead, or reserve first.
- A lambda capturing by reference `[&]` that runs later (callback, thread, timer) uses dead locals. Capture by value, or capture `this` only when the object surely outlives it.
- MSVC debug fill patterns: 0xCDCDCDCD = never initialized heap, 0xDDDDDDDD = already freed, 0xCCCCCCCC = uninitialized stack.

```cpp
#include <cstdio>
#include <functional>
#include <vector>

struct Bullet { float x = 0.0f; };

std::function<int()> MakeCounterGood()
{
    int start = 10;
    return [start]() { return start + 1; };       // copy: safe to call later
    // return [&start]() { return start + 1; };   // WRONG: start dies when this function returns
}

int main()
{
    std::vector<Bullet> bullets(2);

    // WRONG pattern: Bullet* first = &bullets[0]; bullets.push_back({}); first->x = 1;  (first may now be dangling)
    size_t firstIndex = 0;                         // store the index instead
    bullets.push_back(Bullet{});
    bullets[firstIndex].x = 1.0f;

    bullets.reserve(100);                          // after reserve, push_back up to 100 won't move memory
    Bullet* stable = &bullets[0];
    bullets.push_back(Bullet{});
    stable->x = 2.0f;                              // OK: capacity was enough

    auto counter = MakeCounterGood();
    std::printf("%.1f %zu %d\n", bullets[0].x, bullets.size(), counter());
    return 0;
}
```
