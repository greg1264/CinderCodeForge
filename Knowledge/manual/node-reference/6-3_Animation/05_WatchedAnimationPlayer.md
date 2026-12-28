# 6.3 Animation: Watched Animation Player
tags: animation, node-reference, svfire, manual, cryengine
about: C++: CWatchedAnimationPlayerComponent, in Components/WatchedAnimationPlayer.h.
status: reference (svfire manual v48)
---
### Watched Animation Player
**C++:** CWatchedAnimationPlayerComponent, in Components/WatchedAnimationPlayer.h. Get it with GetComponent<CWatchedAnimationPlayerComponent>() on the entity that has it.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **PlayWatchedAnimation** ['m', 'In: Animation File, Character Slot, Layer,'] ['m', 'Playback Speed, Blend Time, Almost Done'] ['m', 'Time, Finish Time'] | Starts a one-shot animation and keeps watching it after this graph execution ends. |
|  |  |
| **CancelWatch** ['m', 'No pins'] | Cancels the active watch without emitting a delayed signal. |
|  |  |
