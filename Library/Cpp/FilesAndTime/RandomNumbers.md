# Random numbers (std::mt19937)
tags: random, rand, random number, mt19937, uniform_int_distribution, uniform_real_distribution, seed, shuffle, random pick, dice, chance
about: Good random numbers: ranges, chances, shuffling, picking.
status: tested (compiled with g++ -std=c++17 -Wall -Wextra -Werror and run)
---
- Make ONE generator and keep it (`static std::mt19937 rng{std::random_device{}()};`). Creating a new one per call gives repeated numbers.
- `uniform_int_distribution<int> d(1, 6)` includes BOTH ends. Real version for floats.
- Fixed seed (`std::mt19937 rng{1234}`) = the same sequence every run: great for testing or replayable levels.
- Avoid `rand() % n`: poor quality and biased.

```cpp
#include <algorithm>
#include <cstdio>
#include <random>
#include <vector>

std::mt19937& Rng()
{
    static std::mt19937 rng{std::random_device{}()};
    return rng;
}

int RandomInt(int lo, int hi) { return std::uniform_int_distribution<int>(lo, hi)(Rng()); }       // lo..hi inclusive
float RandomFloat(float lo, float hi) { return std::uniform_real_distribution<float>(lo, hi)(Rng()); }
bool Chance(float probability) { return RandomFloat(0.0f, 1.0f) < probability; }

int main()
{
    std::printf("dice %d, angle %.1f, crit? %d\n", RandomInt(1, 6), RandomFloat(0.0f, 360.0f), Chance(0.25f));

    std::vector<int> deck{1, 2, 3, 4, 5};
    std::shuffle(deck.begin(), deck.end(), Rng());
    int pick = deck[static_cast<size_t>(RandomInt(0, static_cast<int>(deck.size()) - 1))];
    std::printf("picked %d\n", pick);

    std::mt19937 fixed{1234};                    // same numbers every run
    std::uniform_int_distribution<int> d(0, 99);
    int a = d(fixed), b = d(fixed);
    std::mt19937 again{1234};
    std::printf("repeatable: %d\n", a == d(again) && b == d(again));
    return 0;
}
```
