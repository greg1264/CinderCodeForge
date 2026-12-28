# std::set, std::unordered_set and std::array
tags: set, unordered_set, unique, duplicates, std::array, fixed size array, contains, insert, membership
about: Keep unique values, and fixed-size arrays that know their size.
status: tested (compiled with g++ -std=c++17 -Wall -Wextra -Werror and run)
---
- `std::unordered_set<T>`: "is this already in there?" checks, no duplicates.
- `insert` returns a pair; `.second` is false if it was already there.
- `std::set<T>`: same but sorted.
- `std::array<T, N>`: fixed size, lives on the stack, knows `.size()`, works with algorithms. Prefer it over `T arr[N]`.

```cpp
#include <array>
#include <cstdio>
#include <set>
#include <string>
#include <unordered_set>

int main()
{
    std::unordered_set<std::string> visited;
    for (const char* room : {"hall", "kitchen", "hall", "cellar"})
    {
        if (visited.insert(room).second) std::printf("new room: %s\n", room);
        else                             std::printf("been in %s\n", room);
    }

    std::set<int> sorted{5, 1, 3, 1};
    for (int v : sorted) std::printf("%d ", v);           // 1 3 5
    std::printf("\n");

    std::array<float, 3> pos{1.0f, 2.0f, 3.0f};
    float sum = 0.0f;
    for (float v : pos) sum += v;
    std::printf("array size %zu sum %.1f\n", pos.size(), sum);
    return 0;
}
```
