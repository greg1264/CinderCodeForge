# Sorting and searching (sort, find_if, any_of, min/max)
tags: sort, find_if, any_of, all_of, none_of, count_if, min_element, max_element, binary search, lambda compare, sort by member, stable_sort, nth_element
about: Sort lists by any rule and find things without writing the loops yourself.
status: tested (compiled with g++ -std=c++17 -Wall -Wextra -Werror and run)
---
- `std::sort(v.begin(), v.end(), compare)` where compare(a, b) returns true if a must come BEFORE b.
- `std::find_if` gives an iterator; compare with `end()` before using it.
- `any_of`, `all_of`, `count_if` answer yes/no/how-many questions.
- `min_element`/`max_element` return iterators (check the list isn't empty).
- The compare must be strict (`<`, not `<=`), or sort can crash.

```cpp
#include <algorithm>
#include <cstdio>
#include <string>
#include <vector>

struct Unit { std::string name; int hp; float dist; };

int main()
{
    std::vector<Unit> units{{"orc", 40, 12.0f}, {"elf", 25, 3.5f}, {"troll", 90, 7.0f}};

    std::sort(units.begin(), units.end(), [](const Unit& a, const Unit& b) { return a.dist < b.dist; });
    std::printf("closest: %s\n", units.front().name.c_str());

    auto it = std::find_if(units.begin(), units.end(), [](const Unit& u) { return u.hp > 50; });
    if (it != units.end()) std::printf("first big one: %s\n", it->name.c_str());

    bool anyWeak = std::any_of(units.begin(), units.end(), [](const Unit& u) { return u.hp < 30; });
    auto strong = std::count_if(units.begin(), units.end(), [](const Unit& u) { return u.hp >= 40; });
    auto most = std::max_element(units.begin(), units.end(), [](const Unit& a, const Unit& b) { return a.hp < b.hp; });
    std::printf("any weak %d, strong %ld, toughest %s\n", anyWeak, static_cast<long>(strong), most->name.c_str());

    std::vector<int> nums{5, 2, 9, 1};
    std::sort(nums.begin(), nums.end());                       // smallest first
    bool has9 = std::binary_search(nums.begin(), nums.end(), 9); // only on SORTED data
    std::sort(nums.begin(), nums.end(), std::greater<int>());  // biggest first
    std::printf("has 9 %d, biggest %d\n", has9, nums[0]);
    return 0;
}
```
