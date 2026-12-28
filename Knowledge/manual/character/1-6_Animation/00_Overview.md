# 1.6 Animation
tags: animation, character, svfire, manual, cryengine
about: Play walking, running and one-off moves like a sword swing.
status: reference (svfire manual v48)
---
# 1.6 Animation
Play walking, running and one-off moves like a sword swing.

> **Quick start**
> 1. Keep **Animated Mesh**: it loads the character. Add **Animation Queue** next to it.
> 2. Movement: **Play Base Animation** with **Looped** ticked. Safe to call every frame.
> 3. One-offs: **Queue Action Animation**. They play over the walk, on the Action Layer.
> 4. One **Animation Set** per weapon. Call **Use Animation Set** when the weapon changes.
> 5. Wire the direction name into **Play From Set**.


> **Tip**
> Play movement when the direction changes (**Direction Changed**), not every frame in Update.


> **Common Mistake**
> **Looped** not ticked on a walk: the character flashes to its bind pose every loop. And never wire **Speed** to something that changes every frame, or it restarts every frame.


### It works if…

**It works if…**
- The walk runs smoothly.
- A swing plays while the legs keep walking.
- No **[Animation Queue] could not start** warnings in the console.

*Every setting and node is on the next pages: "1.6 Animation: in detail".*
