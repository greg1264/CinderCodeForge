# 1.6 Animation: When an animation will not start
tags: animation, character, svfire, manual, cryengine
about: Animation Queue warns when the Animated Mesh refuses to start an animation: It warns once per file, not every frame, and N says how full that layer's queue is.
status: reference (svfire manual v48)
---
### When an animation will not start
Animation Queue warns when the Animated Mesh refuses to start an animation:

```cpp
[Animation Queue] 'mplayer' could not start '<file>' on layer 0
(N animations already in layer 0); warned once until it starts
```
It warns once per file, not every frame, and N says how full that layer's queue is. Once the animation does start, the warning is armed again.

| Cause | Fix |
| --- | --- |
| N is large: the layer is full | A graph is playing a different movement animation every frame, for example two directions alternating in Update. Play movement when the direction changes (Direction Changed, chapter 1.4), not in Update. |
| N is small | The file is not one this character can play. Check the name and path in the warning. |

Lag together with this warning usually means the graph is fighting itself. Fixing the graph fixes both.
