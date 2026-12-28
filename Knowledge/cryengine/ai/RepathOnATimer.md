# Pathfinding eats the frame rate
tags: repath, pathfinding, performance, navigateto, every frame, timer, chase, moving target, slow
about: Ask for a new path a few times a second and only when the target really moved.
status: from the user's own working code (GameTokenSchematyc/GameTokenSchematyc.cpp)
---
```cpp
m_repathTimer -= frameTime;
if (m_repathTimer > 0.0f) return;
m_repathTimer = std::max(0.05f, m_repathInterval);        // e.g. 0.3 s

Vec3 moved = destination - m_lastDestination;
moved.z = 0.0f;
if (m_moving && moved.GetLengthSquared() < m_repathDistance * m_repathDistance) return;

pNavigation->NavigateTo(destination);
m_lastDestination = destination;
m_moving = true;
```

- The timer must also count before the first path worked. If it only starts "once moving", an AI that can't reach its goal asks for a path every frame.
- "Repath now" sets the timer to 0 and leaves the work to the next update. Called from a graph every frame it would otherwise be a path request per frame again.
- Many AIs spawned together all repath in the same frame. Start each timer at `cry_random(0.0f, m_repathInterval)`.
