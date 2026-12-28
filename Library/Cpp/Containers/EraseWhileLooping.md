# Removing items from a vector (and erasing while looping)
tags: erase, remove, remove_if, erase remove idiom, delete from vector, remove while iterating, iterator invalidated, filter, erase_if, swap and pop
about: The safe ways to remove items, including while you loop over the list.
status: tested (compiled with g++ -std=c++17 -Wall -Wextra -Werror and run)
---
- Remove many by a rule: the erase-remove idiom `v.erase(std::remove_if(...), v.end());`.
- Remove while looping with an iterator: `it = v.erase(it);` and only `++it` when you did NOT erase.
- Order doesn't matter? Swap with the last item and `pop_back()`: fastest.
- NEVER erase inside a range-for (`for (auto& x : v)`): crash or skipped items.

```cpp
#include <algorithm>
#include <cstdio>
#include <vector>

void Print(const char* label, const std::vector<int>& v)
{
    std::printf("%s:", label);
    for (int x : v) std::printf(" %d", x);
    std::printf("\n");
}

int main()
{
    std::vector<int> a{1, 2, 3, 4, 5, 6};
    a.erase(std::remove_if(a.begin(), a.end(), [](int x) { return x % 2 == 0; }), a.end());
    Print("odd only", a);

    std::vector<int> b{5, 0, 7, 0, 9};
    for (auto it = b.begin(); it != b.end(); )
    {
        if (*it == 0) it = b.erase(it);     // erase returns the next valid position
        else          ++it;
    }
    Print("no zeros", b);

    std::vector<int> c{10, 20, 30, 40};
    size_t idx = 1;                          // remove index 1, order not important
    c[idx] = c.back();
    c.pop_back();
    Print("swap-pop", c);

    std::vector<int> d{3, 1, 3, 2};
    d.erase(std::remove(d.begin(), d.end(), 3), d.end());   // remove every 3
    Print("no 3s", d);
    return 0;
}
```
