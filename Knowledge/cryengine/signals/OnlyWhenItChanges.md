# One signal per change, no flicker
tags: entered, left, changed, state, once, edge, flicker, hysteresis, spam, enter leave
about: Remember the last answer and only send when it is a different one.
status: from the user's own working code (Components/InRange.cpp, Components/ProximityTrigger.cpp)
---
```cpp
const bool inside = Check();
const bool changed = inside != m_inside || (!m_hasState && inside);   // already standing there at the start counts as entering
m_inside = inside;
m_hasState = true;
if (!changed) return;
```

With several visitors keep the list of ids from last time: in the old and not in the new = left, in the new and not in the old = entered. Send **left first**, so a count is right when two swap places.

Against flicker at the edge, one of these:
- two borders (in at 5 m, out at 6 m),
- it has to hold for a short time (0.15 s) before it counts,
- slack both ways for "stand" and "run".

"Lost" goes before "Found" when a target changes. A removed entity counts as having left: its id is still valid to send, the entity isn't there any more.
