# Sum, transform, fill and other numeric helpers
tags: accumulate, sum, total, average, transform, fill, iota, reverse, unique, copy, back_inserter, numeric
about: One-line versions of common loops: totals, converting a list, filling, removing duplicates.
status: tested (compiled with g++ -std=c++17 -Wall -Wextra -Werror and run)
---
- `std::accumulate` (in <numeric>) sums. The start value sets the type: use `0.0f` for floats, not `0`.
- `std::transform` makes a new value for every item, into the same or another container (`std::back_inserter`).
- `std::iota` fills 0,1,2,3...
- `std::unique` only removes NEIGHBOUR duplicates: sort first, then erase(unique(...), end).

```cpp
#include <algorithm>
#include <cstdio>
#include <iterator>
#include <numeric>
#include <vector>

int main()
{
    std::vector<float> times{0.5f, 1.25f, 2.0f};
    float total = std::accumulate(times.begin(), times.end(), 0.0f);   // 0.0f, NOT 0
    std::printf("total %.2f avg %.2f\n", total, total / times.size());

    std::vector<int> ids(5);
    std::iota(ids.begin(), ids.end(), 100);                  // 100..104

    std::vector<int> doubled;
    std::transform(ids.begin(), ids.end(), std::back_inserter(doubled), [](int v) { return v * 2; });

    std::vector<int> tags{3, 1, 3, 2, 1};
    std::sort(tags.begin(), tags.end());
    tags.erase(std::unique(tags.begin(), tags.end()), tags.end());   // 1 2 3

    std::reverse(ids.begin(), ids.end());
    std::printf("%d %d %zu %d\n", ids.front(), doubled.back(), tags.size(), tags.back());
    return 0;
}
```
