# Float comparison, clamp, lerp and common math
tags: float, compare float, epsilon, nearly equal, clamp, lerp, interpolate, min, max, abs, fabs, sqrt, pow, floor, ceil, round, fmod, modulo, pi, degrees, radians, integer division
about: Everyday math helpers and the float traps.
status: tested (compiled with g++ -std=c++17 -Wall -Wextra -Werror and run)
---
- Never compare floats with `==` after calculations: `0.1 + 0.2 == 0.3` is false (double), and float results drift the same way after a few steps. Compare with a tolerance.
- Integer division drops the fraction: `7 / 2 == 3`. Make one side float first.
- `%` only works on integers; use `std::fmod` for floats. `%` of a negative number is negative.
- `std::clamp(v, lo, hi)` (<algorithm>, C++17). Lerp: `a + (b - a) * t`.
- Degrees -> radians: `deg * pi / 180`. Most engine/math functions take radians.

```cpp
#include <algorithm>
#include <cmath>
#include <cstdio>

constexpr float Pi = 3.14159265358979f;

bool NearlyEqual(float a, float b, float eps = 1e-5f) { return std::fabs(a - b) <= eps * std::max(1.0f, std::max(std::fabs(a), std::fabs(b))); }
float Lerp(float a, float b, float t) { return a + (b - a) * t; }
float DegToRad(float d) { return d * Pi / 180.0f; }
float WrapAngle(float deg) { float r = std::fmod(deg, 360.0f); return r < 0 ? r + 360.0f : r; }

int main()
{
    double d = 0.1 + 0.2;
    std::printf("0.1+0.2 == 0.3? %d\n", d == 0.3);              // 0: not equal!

    float sum = 0.0f;
    for (int i = 0; i < 10; ++i) sum += 0.1f;                    // ten times 0.1
    std::printf("sum == 1? %d, nearly %d\n", sum == 1.0f, NearlyEqual(sum, 1.0f));

    std::printf("7/2=%d 7/2.0f=%.1f -7%%3=%d\n", 7 / 2, 7 / 2.0f, -7 % 3);
    std::printf("clamp %d lerp %.2f\n", std::clamp(15, 0, 10), Lerp(10.0f, 20.0f, 0.25f));
    std::printf("sin(90deg)=%.2f wrap(-30)=%.0f\n", std::sin(DegToRad(90.0f)), WrapAngle(-30.0f));
    std::printf("floor %.0f ceil %.0f round %.0f sqrt %.1f pow %.0f\n",
                std::floor(2.7), std::ceil(2.1), std::round(2.5), std::sqrt(16.0), std::pow(2.0, 10.0));
    return 0;
}
```
