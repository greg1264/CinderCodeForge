# std::pair, std::tuple, structured bindings and std::optional
tags: pair, tuple, optional, structured bindings, auto [a, b], has_value, value_or, nullopt, maybe value, return two values
about: Return 'two values' or 'maybe a value' cleanly.
status: tested (compiled with g++ -std=c++17 -Wall -Wextra -Werror and run)
---
- `std::pair<A,B>`: two values, `.first` / `.second`.
- Structured bindings: `auto [a, b] = Func();` unpacks a pair, tuple or struct.
- `std::optional<T>`: a value OR nothing. Better than magic values like -1 or nullptr for "not found".
- Check with `if (opt)`; read with `*opt` or `opt.value_or(fallback)`.

```cpp
#include <cstdio>
#include <optional>
#include <string>
#include <tuple>
#include <utility>
#include <vector>

std::pair<int, int> DivMod(int a, int b) { return {a / b, a % b}; }

std::optional<size_t> FindIndex(const std::vector<std::string>& list, const std::string& what)
{
    for (size_t i = 0; i < list.size(); ++i)
        if (list[i] == what) return i;
    return std::nullopt;                    // nothing found
}

std::tuple<std::string, int, float> LoadStats() { return {"Ana", 7, 1.5f}; }

int main()
{
    auto [q, r] = DivMod(17, 5);
    std::printf("17/5 = %d rest %d\n", q, r);

    std::vector<std::string> names{"ann", "bob"};
    if (auto idx = FindIndex(names, "bob")) std::printf("bob at %zu\n", *idx);
    std::printf("zed at %zu (default)\n", FindIndex(names, "zed").value_or(999));

    auto [name, level, speed] = LoadStats();
    std::printf("%s lvl %d speed %.1f\n", name.c_str(), level, speed);
    return 0;
}
```
