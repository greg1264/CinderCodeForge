# Casting: static_cast and friends
tags: cast, static_cast, dynamic_cast, reinterpret_cast, const_cast, convert, int to float, float to int, round, truncate, narrowing
about: Convert between types the safe and visible way.
status: tested (compiled with g++ -std=c++17 -Wall -Wextra -Werror and run)
---
- `static_cast<float>(i)`: normal conversions (int<->float, enum<->int, base->derived when you KNOW the type).
- `dynamic_cast<Derived*>(basePtr)`: checks at runtime, returns nullptr if it's not that type (needs a virtual function in the base).
- `reinterpret_cast`: raw memory reinterpretation, almost never needed.
- `const_cast`: removes const. If you need it, the design is usually wrong.
- float -> int cuts off the decimals (2.9 -> 2, -2.9 -> -2). Use `std::lround` to round.
- Avoid C-style `(int)x`: it can silently do any of the above.

```cpp
#include <cmath>
#include <cstdio>

struct Shape { virtual ~Shape() = default; };
struct Circle : Shape { float radius = 2.0f; };
struct Box : Shape {};

int main()
{
    int total = 7, count = 2;
    float avg = static_cast<float>(total) / count;           // 3.5, not 3
    int cut = static_cast<int>(2.9f);                        // 2 (cuts off)
    long rounded = std::lround(2.5f);                        // 3
    std::printf("%.2f %d %ld\n", avg, cut, rounded);

    Shape* shapes[] = {new Circle, new Box};
    for (Shape* s : shapes)
    {
        if (auto* c = dynamic_cast<Circle*>(s))              // nullptr if s is not a Circle
            std::printf("circle r=%.1f\n", c->radius);
        else
            std::printf("not a circle\n");
    }
    for (Shape* s : shapes) delete s;
    return 0;
}
```
