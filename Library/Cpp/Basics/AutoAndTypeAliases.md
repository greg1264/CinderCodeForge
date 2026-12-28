# auto, using and type aliases
tags: auto, using, typedef, alias, decltype, type deduction, auto&, const auto&
about: Let the compiler work out long types, and give long types short names.
status: tested (compiled with g++ -std=c++17 -Wall -Wextra -Werror and run)
---
- `auto x = expr;` copies the value with the type of expr (drops const and &).
- `auto&` keeps a reference, `const auto&` a read-only reference (best in range-for over big items).
- `using Name = LongType;` makes a short name (modern form of typedef).
- Use auto when the type is obvious or very long (iterators, lambdas). Write the type when it helps the reader (numbers).

Common mistakes:
- `auto i = 0;` is int, `auto f = 0.5;` is double (not float).

```cpp
#include <cstdio>
#include <map>
#include <string>
#include <vector>

using ScoreTable = std::map<std::string, std::vector<int>>;   // short name for a long type

int main()
{
    ScoreTable scores;
    scores["ana"] = {10, 20};
    scores["bob"] = {5};

    for (const auto& [name, list] : scores)      // const auto& = no copies
        std::printf("%s has %zu scores\n", name.c_str(), list.size());

    auto it = scores.find("ana");                // std::map<...>::iterator, way too long to write
    if (it != scores.end()) it->second.push_back(30);

    auto half = 0.5;                             // double
    auto halfF = 0.5f;                           // float
    std::printf("%zu %zu\n", sizeof(half), sizeof(halfF));
    std::printf("ana now has %zu scores\n", scores["ana"].size());
    return 0;
}
```
