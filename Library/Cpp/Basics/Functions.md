# Functions: parameters, return values, overloads, default arguments
tags: function, parameter, argument, return, overload, default argument, declaration, definition, prototype, multiple return values
about: How to write functions, pass values in and get results out (including several results).
status: tested (compiled with g++ -std=c++17 -Wall -Wextra -Werror and run)
---
- Declare in the .h (`int Add(int a, int b);`), define in the .cpp. A function must be declared before it is used.
- Default arguments go in the declaration only: `void Spawn(int count = 1);`.
- Overloads = same name, different parameter types.
- Return several values with a struct (clearest) or `std::pair`/`std::tuple` + structured bindings.
- Small types by value, big types by `const&`, things to change by `&`.

Common mistakes:
- Writing the default argument in both .h and .cpp: "redefinition of default argument" (C2572).
- A non-void function with a path that doesn't return: undefined behaviour (warning C4715).

```cpp
#include <cstdio>
#include <string>

int Add(int a, int b) { return a + b; }
float Add(float a, float b) { return a + b; }       // overload: different types

void Spawn(const std::string& what, int count = 1)  // default argument
{
    std::printf("spawn %d x %s\n", count, what.c_str());
}

struct MinMax { int min; int max; };                // several results: use a struct

MinMax FindMinMax(const int* values, int count)
{
    MinMax r{values[0], values[0]};
    for (int i = 1; i < count; ++i)
    {
        if (values[i] < r.min) r.min = values[i];
        if (values[i] > r.max) r.max = values[i];
    }
    return r;
}

int main()
{
    std::printf("%d %.2f\n", Add(2, 3), Add(1.5f, 2.25f));
    Spawn("crate");
    Spawn("barrel", 3);

    int data[] = {7, -2, 9, 4};
    auto [lo, hi] = FindMinMax(data, 4);            // structured bindings
    std::printf("min %d max %d\n", lo, hi);
    return 0;
}
```
