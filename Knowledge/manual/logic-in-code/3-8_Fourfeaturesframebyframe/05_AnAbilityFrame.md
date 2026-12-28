# 3.8 Four features, frame by frame: An ability frame
tags: four, features, frame, logic-in-code, svfire, manual, cryengine
about: Player Abilities shows the whole shape in one Update, in a deliberate order: • Flush first.
status: reference (svfire manual v48)
---
### An ability frame
Player Abilities shows the whole shape in one Update, in a deliberate order:

```cpp
// Signals queued last frame go out first, never from inside a node call.
FlushSignals();
```

```cpp
const float frameTime = event.fParam[0];
m_mana = min(m_maxMana, m_mana + m_manaRegen * frameTime);
```

```cpp
for (int i = 0; i < kSlotCount; ++i)
{
    m_cooldownLeft[i] = max(0.0f, m_cooldownLeft[i] - frameTime);
```

```cpp
    if (m_activeLeft[i] > 0.0f)                 // a buff running down
    {
        m_activeLeft[i] -= frameTime;
        if (m_activeLeft[i] <= 0.0f)
            queue an Ability Ended signal for slot i;
    }
}
```

```cpp
// Key presses are only noted in the input callback and acted on here.
for (int i = 0; i < kSlotCount; ++i)
    if (m_keyPressed[i]) { m_keyPressed[i] = false; /* try to use it */ }
```
• **Flush first.** Last frame's signals go out before this frame's state changes, so a graph never sees a signal
about a state that has already moved on. • **Clamp instead of branching. max(0, x - dt)** ends a countdown without a special case, and a cooldown that is already zero costs nothing. • **Duration and cooldown are separate timers.** An ability can be off cooldown while its buff is still running, which is what a player expects and what one timer cannot express. • **The key flag is cleared as it is read.** Two presses in one frame count once, and a press during a loading hitch cannot queue up and fire twice.
None of these four features are complicated. What they have in common is where the decisions sit: values stored when they arrive, time advanced in one place, appearance worked out at draw time from that state, and anything that could re-enter the engine deferred to the next update. Written that way, a feature stays correct when the frame rate changes, when the window resizes, and when a graph does something unexpected in the middle of it.
