# Threads, mutex and atomic (basics)
tags: thread, std::thread, mutex, lock_guard, atomic, race condition, multithreading, join, background work, async, future
about: Run work in the background without corrupting shared data.
status: tested (compiled with g++ -std=c++17 -Wall -Wextra -Werror and run)
---
- Data used by several threads needs protection: `std::mutex` + `std::lock_guard` around every read/write, or `std::atomic` for single numbers/flags.
- Always `join()` (or detach) a std::thread before it is destroyed, or the program aborts.
- `std::async` + `future.get()` is the easy way to run one job and get its result.
- In CRYENGINE, game objects/entities must only be touched on the main thread; do pure calculations in workers and hand results back.

```cpp
#include <atomic>
#include <cstdio>
#include <future>
#include <mutex>
#include <thread>
#include <vector>

int main()
{
    std::atomic<int> counter{0};
    std::mutex logMutex;
    std::vector<int> results;

    std::vector<std::thread> workers;
    for (int t = 0; t < 4; ++t)
    {
        workers.emplace_back([t, &counter, &logMutex, &results]()
        {
            for (int i = 0; i < 1000; ++i) ++counter;          // atomic: safe without a lock
            std::lock_guard<std::mutex> lock(logMutex);        // lock while touching the vector
            results.push_back(t);
        });
    }
    for (auto& w : workers) w.join();                          // wait for all

    auto job = std::async(std::launch::async, []() { long long s = 0; for (int i = 1; i <= 100; ++i) s += i; return s; });
    std::printf("counter %d, results %zu, sum %lld\n", counter.load(), results.size(), job.get());
    return 0;
}
```
