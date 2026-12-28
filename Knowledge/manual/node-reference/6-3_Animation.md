# 6.3 Animation
tags: animation, node-reference, svfire, manual, cryengine
about: Movement and one-shot animations, Animation Sets, and knowing when an animation ends.
status: reference (svfire manual v48)
---

# 6.3 Animation
Movement and one-shot animations, Animation Sets, and knowing when an animation ends.

> **Quick start**
> 1. Animation Queue and the Animation Sets go on the character. Add Animation End Watcher or Watched Animation Player when a graph must know an animation finished.
> 2. In C++: #include "Components/AnimationQueue.h" or "Components/AnimationSet.h".
> 3. Animation File pins take Schematyc::AnyLowLevelAnimationName: set its value to the .caf path (chapter 3.14).
> 4. To move every set to another character's folder at once: Nodes::Animations::SetCharacterFolder (chapter 3.20).


> **Tip**
> Play Base Animation, and Play From Set for any slot that is not One Shot, do nothing when that animation is already playing, so they are safe to call every frame.


> **Common Mistake**
> GetComponent<CAnimationSetComponent>() gives only the first set, and a character has one per weapon. Use CAnimationSetComponent::GetSetsOnEntity (chapter 3.14).


### It works if…

**It works if…**
- The animation plays from code as it does from the node.
- Action Finished still reaches the graph when code queued the action.

*Every setting and node is on the next pages: "6.3 Animation: in detail".*

## 6.3 Animation: in detail
One heading per component, with its C++ class and header. Get the component from the entity that has it, check it is not nullptr, then call the function under the node.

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


### Animation Set
**C++:** CAnimationSetComponent, in Components/AnimationSet.h. Get it with GetComponent<CAnimationSetComponent>() on the entity that has it.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Set Animation Folder** ['m', 'In: Folder'] | Where this set finds its clips by name, e.g. objects/Characters/demon/pistol (a comma list works too). Leaving game mode puts the Properties value back. |
|  |  |
| **Get Animation Folder** ['m', 'Out: Folder'] | The Animation Folder this set is using now. |
|  |  |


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


### Watched Animation Player
**C++:** CWatchedAnimationPlayerComponent, in Components/WatchedAnimationPlayer.h. Get it with GetComponent<CWatchedAnimationPlayerComponent>() on the entity that has it.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **PlayWatchedAnimation** ['m', 'In: Animation File, Character Slot, Layer,'] ['m', 'Playback Speed, Blend Time, Almost Done'] ['m', 'Time, Finish Time'] | Starts a one-shot animation and keeps watching it after this graph execution ends. |
|  |  |
| **CancelWatch** ['m', 'No pins'] | Cancels the active watch without emitting a delayed signal. |
|  |  |


