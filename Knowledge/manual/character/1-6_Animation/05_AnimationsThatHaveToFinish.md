# 1.6 Animation: Animations that have to finish
tags: animation, character, svfire, manual, cryengine
about: A looped walk can be swapped at any time, but a sword swing cannot: the graph needs to know when it is over.
status: reference (svfire manual v48)
---
### Animations that have to finish
A looped walk can be swapped at any time, but a sword swing cannot: the graph needs to know when it is over. **Queue Action Animation** handles that with Action Finished, and lines up several one-shots in turn. The swing now plays like any other one-shot: Player Action Signal's Text into Play From Set (figure 1.11). The mouse interrupt gate and its Input Delay time it (chapter 4.5).

| Input | What it does |
| --- | --- |
| Animation File | The animation to play. |
| Character Slot / Layer | Which character and which animation layer. An action on its own layer plays over the walk. |
| Playback Speed / Blend Time | How fast it runs and how long it blends in. |
| Almost Done Time / Finish Time | Where in the animation, from 0 to 1, the two signals are sent. |


| Signal | Sent when |
| --- | --- |
| Animation Almost Finished | Playback passes Almost Done Time. Start the blend back to idle here. |
| Animation Finished | Playback passes Finish Time, or the animation stops. Reached End says which of the two it was. |

**Cancel Watch** throws away the current watch quietly. Use it when the player interrupts an action, so an old Animation Finished cannot arrive later and restart something.
