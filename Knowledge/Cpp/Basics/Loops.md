# Loops: for, range-for, while, break, continue
tags: loop, for, while, do while, range for, foreach, break, continue, iterate, index, reverse loop, nested loop
about: All the loop forms and which one to use.
status: tested (compiled with g++ -std=c++17 -Wall -Wextra -Werror and run)
---
- Range-for when you just visit every item: `for (const auto& item : list)`.
- Index for-loop when you need the position: `for (size_t i = 0; i < v.size(); ++i)`.
- `while (cond)` when you don't know how many times. `do { } while (cond);` runs at least once.
- `continue` jumps to the next round, `break` leaves the loop.
- Backwards with an unsigned index: `for (size_t i = v.size(); i-- > 0; )`.

Common mistakes:
- `for (size_t i = v.size() - 1; i >= 0; --i)` never ends (size_t is never below 0).
- Adding/removing items of a vector inside a range-for over it: see the "erase while looping" entry.

```cpp
#include <cstdio>
#include <vector>

int main()
{
    std::vector<int> v{4, 8, 15, 16, 23, 42};

    for (int value : v) std::printf("%d ", value);                 // every item
    std::printf("\n");

    for (size_t i = 0; i < v.size(); ++i)                           // with position
        std::printf("[%zu]=%d ", i, v[i]);
    std::printf("\n");

    for (size_t i = v.size(); i-- > 0; ) std::printf("%d ", v[i]); // backwards, safe with size_t
    std::printf("\n");

    for (int value : v)
    {
        if (value % 2 != 0) continue;     // skip odd
        if (value > 20) break;            // stop completely
        std::printf("even %d\n", value);
    }

    int tries = 0;
    while (tries < 3) ++tries;
    do { --tries; } while (tries > 0);
    std::printf("tries back to %d\n", tries);

    for (int y = 0; y < 2; ++y)            // nested
        for (int x = 0; x < 3; ++x)
            std::printf("(%d,%d)%s", x, y, x == 2 ? "\n" : " ");
    return 0;
}
```
