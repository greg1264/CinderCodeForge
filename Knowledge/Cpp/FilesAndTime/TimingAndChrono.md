# Measuring time with std::chrono
tags: chrono, time, timer, timing, stopwatch, milliseconds, seconds, steady_clock, duration, delta time, benchmark, profile, sleep, frame time
about: Measure how long code takes, and make simple timers.
status: tested (compiled with g++ -std=c++17 -Wall -Wextra -Werror and run)
---
- Use `std::chrono::steady_clock` for measuring (it never jumps backwards). `system_clock` is for the date/time of day.
- `duration_cast<milliseconds>(end - start).count()` gives a number.
- `std::chrono::duration<float>(end - start).count()` gives seconds as a float (delta time).
- In the engine, use the engine's frame time (`gEnv->pTimer->GetFrameTime()`) for gameplay; chrono is for measuring your own code.

```cpp
#include <chrono>
#include <cstdio>
#include <thread>
#include <vector>

class Stopwatch
{
public:
    Stopwatch() : m_start(std::chrono::steady_clock::now()) {}
    float Seconds() const { return std::chrono::duration<float>(std::chrono::steady_clock::now() - m_start).count(); }
    long long Ms() const
    {
        return std::chrono::duration_cast<std::chrono::milliseconds>(std::chrono::steady_clock::now() - m_start).count();
    }
    void Reset() { m_start = std::chrono::steady_clock::now(); }
private:
    std::chrono::steady_clock::time_point m_start;
};

int main()
{
    Stopwatch sw;
    std::vector<int> v;
    for (int i = 0; i < 1000000; ++i) v.push_back(i);
    std::printf("filling took %lld ms\n", sw.Ms());

    sw.Reset();
    std::this_thread::sleep_for(std::chrono::milliseconds(20));
    float dt = sw.Seconds();
    std::printf("slept about %.2f s\n", dt);
    return 0;
}
```
