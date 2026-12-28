# Check a few times a second, not every frame
tags: timer, interval, performance, update, check interval, expensive, slow, frame rate, poll
about: A countdown for work that needn't run every frame: distances, searches, rays.
status: from the user's own working code (Components/InRange.cpp, Components/Turret.cpp)
---
```cpp
m_timer -= event.fParam[0];
if (m_timer > 0.0f) return;
m_timer = std::max(0.0f, m_checkInterval);     // 0.1 to 0.5 s is plenty for ranges and searches
Check();
```

- Movement, aiming and input stay on every frame.
- Set m_timer to 0 when a setting changes, so it looks again at once.
- Inside the check the cheapest test goes first: distance, then type, then angle, the ray last and only for one that would win.
- Compare squared distances (GetLengthSquared, GetSquaredDistance) in long loops.
