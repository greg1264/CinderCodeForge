# Do something after a delay
tags: delay, timer, wait, after seconds, auto close, countdown, remove after, cooldown
about: A float that counts down in Update. No thread, no engine timer.
status: from the user's own working code (Components/Door.cpp, Components/DestroyableMesh.cpp)
---
```cpp
float m_removeTimer = -1.0f;                    // below 0 = off

m_removeTimer = m_removeDelay > 0.0f ? m_removeDelay : -1.0f;   // start it

if (m_removeTimer >= 0.0f)                      // in Update, in game only
{
	m_removeTimer -= event.fParam[0];
	if (m_removeTimer <= 0.0f)
	{
		m_removeTimer = -1.0f;                  // first off, then act: the action may start it again
		DoIt();
	}
}
```

- Switch it off when play starts and ends, and when the reason is gone (the door was closed by hand).
- Auto close counts only while the door is fully open: start it on arrival, not on the order to open.
