# 6.3 Animation: Animation Queue
tags: animation, node-reference, svfire, manual, cryengine
about: C++: CAnimationQueueComponent, in Components/AnimationQueue.h.
status: reference (svfire manual v48)
---
### Animation Queue
**C++:** CAnimationQueueComponent, in Components/AnimationQueue.h. Get it with GetComponent<CAnimationQueueComponent>() on the entity that has it.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Play Base Animation** ['m', 'In: Animation File, Looped, Blend Time,'] ['m', 'Speed'] | Movement animation on layer 0. Does nothing if this animation is already playing, so it is safe to call every frame. Blend Time 0 uses Default Blend Time; Speed 0 means 1. |
|  |  |
| **Queue Action Animation** ['m', 'In: Animation File, Blend Time, Speed'] | One-shot animation on Action Layer. Plays now if nothing else is, otherwise waits for the current one to finish. Blend Time 0 uses Default Blend Time; Speed 0 means 1. |
|  |  |
| **Clear Action Queue** ['m', 'No pins'] | Drops every action still waiting; the one playing now finishes normally. |
|  |  |
| **Is Action Playing** ['m', 'Out: Playing'] | True while an action animation is playing. |
|  |  |
| **Use Animation Set** ['m', 'In: Set Name'] ['m', 'Out: Found'] | Weapon changed: uses the Animation Set whose Set Names lists this name, and replays the current movement slot from it. Found is false when no set has that name (the current set stays). |
|  |  |
| **Play From Set** ['m', 'In: Name'] ['m', 'Out: Found'] | Plays the slot with this Name from the current Animation Set. One Shot slots are queued on Action Layer, the rest play on layer 0 and are safe to call every frame. Found is false when the set has no such slot or it has no animation. |
|  |  |
| **Set Running** ['m', 'In: Running'] | On: slots play their Run Animation (or Animation at Run Speed). Changing it replays the current movement slot straight away. |
|  |  |


| Signal and pins | When it is sent |
| --- | --- |
| **Action Started** ['m', 'Pins: Animation File, Still Waiting'] | Sent when a queued action animation starts playing. |


| Signal and pins | When it is sent |
| --- | --- |
| **Action Finished** ['m', 'Pins: Animation File, Reached End, Queue'] ['m', 'Empty'] | Sent when an action animation finishes or is cut off. |
