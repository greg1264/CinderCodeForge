# Random numbers
tags: random, cry_random, rand, seed, chance, probability, random point, shuffle, same random, circle, in a circle
about: Ranges, chances and points in a circle, and how to get the same result twice.
status: names checked against the CRYENGINE 5.7 headers (Random.h); written for this note, not run in a game
---
```cpp
#include <CryMath/Random.h>

const float delay = cry_random(1.5f, 4.0f);             // both ends included
const int index = cry_random(0, count - 1);             // not count!
const bool lucky = cry_random(0.0f, 1.0f) < 0.25f;      // 25 %
const Vec3 anywhere = cry_random_unit_vector<Vec3>() * radius;

const float angle = cry_random(0.0f, gf_PI2);            // a point in a flat circle, evenly spread
const float distance = radius * sqrtf(cry_random(0.0f, 1.0f));
const Vec3 point = center + Vec3(cosf(angle), sinf(angle), 0.0f) * distance;
```

- `cry_random(0, count)` can return count: one past the end of the array.
- `cry_random(0, 1.0f)` doesn't compile: both arguments must be of the same type.
- Without the square root the points crowd in the middle.
- The same result every time (a generated level): use your own generator, `CRndGen generator(seed); generator.GetRandom(0.0f, 1.0f);`, not the shared one.
