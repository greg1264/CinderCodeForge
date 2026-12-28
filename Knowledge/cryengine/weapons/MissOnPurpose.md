# AI accuracy: miss in a believable way
tags: accuracy, spread, cone, miss, random direction, ai shooting, recoil, inaccuracy
about: Turn the shot off its true direction by a random angle.
status: from the user's own working code (GameTokenSchematyc/GameTokenSchematyc.cpp)
---
Don't leave the shot out. Fire it wide: the player should see rounds go past.

```cpp
Vec3 Spread(const Vec3& direction, float maxDegrees)
{
	const float angle = DEG2RAD(maxDegrees) * cry_random(0.25f, 1.0f);   // never a tiny miss that hits anyway
	const float roll = cry_random(0.0f, gf_PI2);

	Vec3 up(0.0f, 0.0f, 1.0f);
	if (fabs_tpl(direction.Dot(up)) > 0.99f) up = Vec3(1.0f, 0.0f, 0.0f);  // shooting straight up or down
	const Vec3 right = direction.Cross(up).GetNormalizedSafe(Vec3(1.0f, 0.0f, 0.0f));
	const Vec3 realUp = right.Cross(direction);
	const Vec3 offset = (right * cosf(roll) + realUp * sinf(roll)) * tanf(angle);
	return (direction + offset).GetNormalizedSafe(direction);
}
```

- Roll the dice once per shot, not every frame, or a burst jitters around the target.
- `cry_random` needs `#include <CryMath/Random.h>`.
- The cross product with "up" is zero when shooting straight up. The 0.99 check catches that.
