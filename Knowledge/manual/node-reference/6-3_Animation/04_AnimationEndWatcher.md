# 6.3 Animation: Animation End Watcher
tags: animation, node-reference, svfire, manual, cryengine
about: C++: CAnimationEndWatcherComponent, in GameTokenSchematyc/GameTokenSchematyc.h.
status: reference (svfire manual v48)
---
### Animation End Watcher
**C++:** CAnimationEndWatcherComponent, in GameTokenSchematyc/GameTokenSchematyc.h. Get it with GetComponent<CAnimationEndWatcherComponent>() on the entity that has it.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Watch Current Animation End** ['m', 'In: Character Slot, Layer, Finish'] ['m', 'Normalized Time'] ['m', 'Out: Watching'] | Call directly after Play Animation; captures the current top non-looped animation and emits once when it ends or is interrupted. |
|  |  |
| **Cancel Animation Watch** ['m', 'Out: Was Watching'] | Stops watching without emitting Watched Animation Finished. |
|  |  |
| **Is Watching Animation** ['m', 'Out: Watching'] | Returns true while a captured animation is being watched. |
|  |  |
| **Get Watched Animation Time** ['m', 'Out: Normalized Time'] | Returns the last normalized time observed for the watched animation. |
|  |  |


| Signal and pins | When it is sent |
| --- | --- |
| **Watched Animation Finished** ['m', 'Pins: Layer, Normalized Time, Reached'] ['m', 'End'] | Sent once when the watched non-looped animation reaches its completion point or is interrupted. |
