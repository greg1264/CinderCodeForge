# 1.6 Animation: Looped, even when it runs every frame
tags: animation, character, svfire, manual, cryengine
about: Calling Play Base Animation every frame does not keep an animation going.
status: reference (svfire manual v48)
---
### Looped, even when it runs every frame
Calling Play Base Animation every frame does not keep an animation going. Each call only checks whether that animation is still playing, and starts it if it isn't. What happens next depends on **Looped**.

| Looped | What you see |
| --- | --- |
| Ticked | The animation never ends. Every call finds it still playing and does nothing, so the walk runs smoothly for as long as the state lasts. |
| Not ticked | The animation plays once and leaves the layer. For a frame, before the next call starts it again from the beginning, nothing is playing and the character drops to its bind pose. That shows as a shadow-like flash every time the animation reaches its end. |

Tick **Looped** on every movement animation: idle, walk, run and the strafes. Leave it off only for one-shots, and play those with Queue Action Animation or Watched Animation Player instead.
Speed and Looped are part of the check too. If either changes, the animation counts as a new one and restarts. Feed Speed from something that only changes with the move state, like the walk / run variable (1 or 2). Never wire it to a value that changes every frame, such as the velocity, or the animation restarts every frame and flickers the same way.
