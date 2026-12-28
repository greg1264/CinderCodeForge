# Templates (generic functions and classes)
tags: template, typename, generic, template function, template class, T, specialization, if constexpr, static_assert, type traits, header only
about: Write a function or class once and use it with many types.
status: tested (compiled with g++ -std=c++17 -Wall -Wextra -Werror and run)
---
- `template <typename T> T Max(T a, T b)`: the compiler makes a version for each type you use.
- Template code must be fully visible where it's used: put the WHOLE template (bodies too) in the header. Otherwise LNK2019.
- `if constexpr` + type traits (<type_traits>) pick code per type at compile time.
- `static_assert` gives a readable error when the type doesn't fit.
- Error messages from templates are long: read the FIRST error, it names your line.

```cpp
#include <cstdio>
#include <string>
#include <type_traits>
#include <vector>

template <typename T>
T Clamp(T v, T lo, T hi) { return v < lo ? lo : (v > hi ? hi : v); }

template <typename T>
class RingBuffer
{
public:
    explicit RingBuffer(size_t size) : m_items(size) {}
    void Push(const T& v) { m_items[m_next] = v; m_next = (m_next + 1) % m_items.size(); if (m_count < m_items.size()) ++m_count; }
    size_t Count() const { return m_count; }
    const T& Newest() const { return m_items[(m_next + m_items.size() - 1) % m_items.size()]; }
private:
    std::vector<T> m_items;
    size_t m_next = 0, m_count = 0;
};

template <typename T>
std::string Describe(const T& v)
{
    if constexpr (std::is_integral_v<T>)            return "int " + std::to_string(v);
    else if constexpr (std::is_floating_point_v<T>) return "float " + std::to_string(v);
    else                                            return "text " + std::string(v);
}

template <typename T>
T Average(const std::vector<T>& v)
{
    static_assert(std::is_arithmetic_v<T>, "Average needs numbers");
    T sum{};
    for (const T& x : v) sum += x;
    return v.empty() ? T{} : sum / static_cast<T>(v.size());
}

int main()
{
    std::printf("%d %.1f\n", Clamp(15, 0, 10), Clamp(-0.5f, 0.0f, 1.0f));
    RingBuffer<float> fps(3);
    for (float f : {58.0f, 60.0f, 61.0f, 59.0f}) fps.Push(f);
    std::printf("count %zu newest %.0f\n", fps.Count(), fps.Newest());
    std::printf("%s | %s | %s\n", Describe(3).c_str(), Describe(2.5).c_str(), Describe("hi").c_str());
    std::printf("avg %.2f\n", Average(std::vector<float>{1, 2, 4}));
    return 0;
}
```
