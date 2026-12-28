# Follow something smoothly, the same at every frame rate
tags: smooth, follow, damping, lag, chase, ease, exponential, frame rate, movetowards
about: Two ways to ease a value to a target: exponential for cameras, fixed speed for controls.
status: from the user's own working code (Components/BoatDriver.cpp)
---
Exponential (fast when far, slow when near). Never `value += (target - value) * 0.1f`: that depends on the frame rate.

```cpp
const float t = 1.0f - expf(-std::max(0.0f, m_cameraFollowSpeed) * frameTime);
m_cameraPos += (desiredPos - m_cameraPos) * t;
```

Fixed speed (throttle, steering, a gauge):

```cpp
float MoveTowards(float value, float target, float step)
{
	return value < target ? std::min(target, value + step) : std::max(target, value - step);
}
m_throttle = MoveTowards(m_throttle, targetThrottle, m_engine.throttleRate * frameTime);
```

On the first frame (just got in, just teleported) set the value straight to the target, or it flies across the map.
