# std::map and std::unordered_map (lookup by key)
tags: map, unordered_map, dictionary, hash map, key value, lookup, find, insert, emplace, count, contains, erase, operator[], try_emplace
about: Store values by a key (name, id) and find them fast.
status: tested (compiled with g++ -std=c++17 -Wall -Wextra -Werror and run)
---
- `std::unordered_map` = fastest lookup, no order. `std::map` = sorted by key.
- `m[key]` CREATES the entry (with a default value) if it's missing. To only look, use `find`.
- `find` returns `end()` when missing: always check.
- `m.count(key)` is 0 or 1 ("contains" is C++20).
- Loop: `for (const auto& [key, value] : m)`.
- Pointers to map VALUES stay valid when you add items to std::map (not guaranteed for unordered_map after rehash).

```cpp
#include <cstdio>
#include <map>
#include <string>
#include <unordered_map>

int main()
{
    std::unordered_map<std::string, int> ammo;
    ammo["pistol"] = 12;
    ammo.emplace("rifle", 30);
    ammo["pistol"] += 6;

    auto it = ammo.find("shotgun");
    if (it == ammo.end()) std::printf("no shotgun ammo\n");

    if (auto found = ammo.find("rifle"); found != ammo.end())
        std::printf("rifle: %d\n", found->second);

    std::printf("has pistol? %zu\n", ammo.count("pistol"));
    ammo.erase("pistol");

    std::map<int, std::string> byLevel{{3, "boss"}, {1, "rat"}, {2, "wolf"}};   // sorted
    for (const auto& [level, name] : byLevel) std::printf("%d=%s ", level, name.c_str());
    std::printf("\n");

    std::unordered_map<std::string, int> counts;
    for (const char* w : {"a", "b", "a", "c", "a"}) ++counts[w];   // [] creates 0 then adds
    std::printf("a appears %d times, %zu different words\n", counts["a"], counts.size());
    return 0;
}
```
