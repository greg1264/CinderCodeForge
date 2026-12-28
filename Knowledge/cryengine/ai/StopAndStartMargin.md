# The AI starts and stops all the time
tags: hysteresis, margin, stopping distance, flicker, jitter, chase attack switch, start stop, range edge
about: Use two distances: one to stop, a larger one to start again.
status: from the user's own working code (GameTokenSchematyc/GameTokenSchematyc.cpp)
---
With one distance, a target that stands on the edge switches the AI every frame: walk, stop, walk, stop. The same goes for Chase and Attack.

```cpp
const float stopSq = m_stopDistance * m_stopDistance;
const float resume = m_stopDistance + std::max(0.0f, m_resumeMargin);   // e.g. 1 m further
const float distanceSq = toTarget.GetLengthSquared();

if (m_holding)
{
	if (distanceSq <= resume * resume) return;      // stays put until the target is clearly away
	m_holding = false;
}
else if (distanceSq <= stopSq)
{
	m_holding = true;
	Stop();
	return;
}
Walk();
```

- The same trick fits doors that open by distance, lights, alarms, anything with an edge.
- For actions add a shortest time per action (0.5 s). Remember a request that came too early and carry it out then.
- When picking a target: the new one must be clearly nearer (0.7 × the old distance), or the AI turns between two people.
