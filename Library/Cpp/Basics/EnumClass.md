# enum class and enum to text
tags: enum, enum class, enumeration, state, switch enum, enum to string, underlying type, flags
about: Named choices (states, modes) that the compiler checks, plus turning them into text.
status: tested (compiled with g++ -std=c++17 -Wall -Wextra -Werror and run)
---
- Prefer `enum class State { Idle, Walk };` over plain `enum`: names don't leak and don't silently turn into ints.
- Use it as `State::Idle`. Convert to int with `static_cast<int>(s)`.
- A `switch` on an enum with no `default:` makes the compiler warn when you forget a case.
- Pick the storage size: `enum class Flags : uint8_t`.

Common mistakes:
- Plain `enum` values clash (two enums both with `None`).
- Adding `default:` hides the "forgot a case" warning.

```cpp
#include <cstdint>
#include <cstdio>

enum class State : uint8_t { Idle, Walk, Run, Dead };

const char* ToText(State s)
{
    switch (s)                 // no default: compiler warns if a new state is not handled
    {
    case State::Idle: return "Idle";
    case State::Walk: return "Walk";
    case State::Run:  return "Run";
    case State::Dead: return "Dead";
    }
    return "?";
}

float SpeedFor(State s)
{
    switch (s)
    {
    case State::Walk: return 2.0f;
    case State::Run:  return 6.0f;
    case State::Idle:
    case State::Dead: return 0.0f;
    }
    return 0.0f;
}

int main()
{
    State s = State::Walk;
    std::printf("%s at %.1f m/s (value %d)\n", ToText(s), SpeedFor(s), static_cast<int>(s));

    s = static_cast<State>(2);      // from a number (e.g. loaded from a file) - check the range first!
    std::printf("%s\n", ToText(s));
    return 0;
}
```
