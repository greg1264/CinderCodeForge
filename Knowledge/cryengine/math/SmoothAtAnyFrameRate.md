# Smooth movement that is the same at 30 and 144 fps
tags: smooth, lerp, easing, damping, frame rate independent, exponential, follow, interpolate, jitter, fps
about: Why "lerp by 0.1 every frame" is wrong and what to write instead.
status: compiled and checked with g++ 13 (plain C++ part)
---
```cpp
// wrong: depends on the frame rate
// m_value += (wanted - m_value) * 0.1f;

// right: the same curve at every frame rate
const float t = 1.0f - expf(-m_smoothSpeed * frameTime);      // 5 = soft, 15 = quick
m_value += (wanted - m_value) * t;
```

For a steady speed instead of easing:

```cpp
const float step = m_speed * frameTime;
const float left = wanted - m_value;
m_value = fabsf(left) <= step ? wanted : m_value + (left > 0.0f ? step : -step);   // never past the goal
```

- Works for Vec3 the same way, and with CreateNlerp for rotations.
- The easing version never quite arrives. Set the value when it is close enough, or "arrived" is never true.
- Use the frame time of the event (`event.fParam[0]`), and in a pause it is 0.
- A long hitch: clamp the frame time to 0.1 s, or things jump through walls.
