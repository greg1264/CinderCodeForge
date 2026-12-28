# Lambdas and captures
tags: lambda, [], capture, [this], [=], [&], closure, anonymous function, callback, mutable, inline function
about: Small inline functions for sorting, callbacks and button clicks, and how captures work.
status: tested (compiled with g++ -std=c++17 -Wall -Wextra -Werror and run)
---
- `[captures](params) { body }`. Captures decide what outside variables the lambda can use.
- `[x]` copies x, `[&x]` refers to x, `[this]` uses the object's members, `[=]`/`[&]` capture everything used (avoid in long-lived callbacks: you can't see what is captured).
- A lambda stored and called LATER must not capture locals by reference.
- `mutable` lets a by-copy capture change its own copy.
- Lambdas can be stored in `auto` (same scope) or `std::function` (to keep/pass around).

```cpp
#include <algorithm>
#include <cstdio>
#include <functional>
#include <vector>

class Button
{
public:
    void OnClick(std::function<void()> handler) { m_handler = std::move(handler); }
    void Click() { if (m_handler) m_handler(); }
private:
    std::function<void()> m_handler;
};

class Menu
{
public:
    Menu() { m_start.OnClick([this]() { ++m_clicks; std::printf("start clicked %d time(s)\n", m_clicks); }); }
    void Simulate() { m_start.Click(); m_start.Click(); }
private:
    Button m_start;
    int m_clicks = 0;
};

int main()
{
    int limit = 3;
    std::vector<int> v{5, 1, 4, 2, 3};
    auto smallCount = std::count_if(v.begin(), v.end(), [limit](int x) { return x < limit; });   // copy of limit

    int total = 0;
    std::for_each(v.begin(), v.end(), [&total](int x) { total += x; });   // reference: changes total

    auto next = [n = 0]() mutable { return ++n; };   // its own counter
    next(); next();

    Menu menu;
    menu.Simulate();
    std::printf("small %ld total %d next %d\n", static_cast<long>(smallCount), total, next());
    return 0;
}
```
