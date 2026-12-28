# 3.8 Four features, frame by frame: A layout file changing while the game runs
tags: four, features, frame, logic-in-code, svfire, manual, cryengine
about: Live reload sounds like "check the timestamp and reload".
status: reference (svfire manual v48)
---
### A layout file changing while the game runs
Live reload sounds like "check the timestamp and reload". The interesting part is everything around that:

```cpp
m_layoutPollTimer -= frameTime;
const bool viewportChanged = ...;             // window resized
if (m_layoutPollTimer > 0.0f && !viewportChanged)
    return;
m_layoutPollTimer = 0.5f;
```

```cpp
const string previous = m_layoutDigest;
SHUDBar savedBars[6];                         // keep runtime state
for (int32 i = 0; i < 6; ++i)
    savedBars[i] = m_bars[i];
const bool savedVisible = m_isVisible;
```

```cpp
if (!ApplyLayoutFile(false))
    return;
```

```cpp
if (m_layoutDigest == previous)
    // nothing actually changed: put the saved state back
```
• **Twice a second, not every frame.** Reading a file every frame would be visible in the frame time for no
benefit; half a second is below what feels like a delay while designing. • **A resize forces a re-check immediately**, because positions are worked out from the viewport and waiting half a second there is visible. • **The comparison is a digest of the file's contents**, not its timestamp. Some editors rewrite a file without changing it, and a timestamp check would re-apply the layout each time. • **Runtime state is saved and put back when nothing changed.** Applying a layout writes straight into the bars, including visibility, so without this a poll would quietly undo Hide HUD and every colour set from a graph. This was a real bug, and the comment in the code still says so.
The general lesson is the one the whole file-watching pattern rests on: a reload has to be idempotent. Applying the same file twice must leave the game exactly as it was, or the polling itself becomes a source of bugs.
