# Integer division, overflow and unsigned loops
tags: integer division, unsigned, size_t, underflow, endless loop, overflow, float conversion, narrowing, warning c4018, modulo negative
about: 3 / 4 is 0, and an unsigned number is never below zero.
status: compiled and checked with g++ 13
---
```cpp
const float part = static_cast<float>(health) / maximum;                    // 75 / 100 would be 0
for (int i = static_cast<int>(list.size()) - 1; i >= 0; --i) sum += list[i];    // backwards: signed counter
if (!list.empty() && list[list.size() - 1] == 3) ++sum;                     // size() - 1 of an empty list is huge
const int wrapped = ((index % count) + count) % count;                      // -1 % 5 is -1, wanted is 4
const int rounded = static_cast<int>(std::lround(value));                   // a cast alone cuts: 2
const int64_t big = static_cast<int64_t>(health) * 100000000;               // widen BEFORE multiplying
```

- `for (size_t i = list.size() - 1; i >= 0; --i)` never ends, and reads far outside the list.
- Comparing int with size_t turns -1 into the largest number. The warning C4018 is worth reading.
- `float x = 1 / 3;` is 0. One of the two must be a float: `1.0f / 3`.
- Floats: don't compare with ==. Use `fabsf(a - b) < 0.001f`.
