# Is it near enough? Without the square root
tags: distance, squared distance, getlengthsquared, radius, near, in range, compare distance, 2d distance
about: Compare squared distances, and ignore the height where it doesn't matter.
status: from the user's own working code (GameTokenSchematyc/GameTokenSchematyc.cpp)
---
```cpp
const Vec3 to = pOther->GetWorldPos() - m_pEntity->GetWorldPos();
if (to.GetLengthSquared() <= m_radius * m_radius) { }        // both sides squared

float bestSq = m_range * m_range;                             // the nearest of many
for (IEntity* pCandidate : candidates)
{
	const float distanceSq = (pCandidate->GetWorldPos() - origin).GetLengthSquared();
	if (distanceSq >= bestSq) continue;
	bestSq = distanceSq;
	pBest = pCandidate;
}
```

- Mixing the two is the usual mistake: `GetLengthSquared() < m_radius` makes a 10 m radius work like 3 m.
- An entity's position is at its feet. For "the same floor" compare z on its own.
- Walking and turning want the flat distance: set `to.z = 0.0f` first.
- For a big object the middle can be far away while you stand next to it. Take the distance to its box.
