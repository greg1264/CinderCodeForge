# 1.17 Climbing
tags: climbing, character, svfire, manual, cryengine
about: Hang from ledges, pull up and climb ladders: by itself, from a graph, or from code.
status: reference (svfire manual v48)
---
# 1.17 Climbing
Hang from ledges, pull up and climb ladders: by itself, from a graph, or from code.

> **Quick start**
> 1. Give each ledge or ladder an entity of its own with a **Climb Point**. Put its origin on the top edge, with the red arrow (+Y) pointing into the wall.
> 2. Set **Climb Mode** to Ledge or Ladder, and **Width** to the full length of the edge. Tick **Debug Draw** while you set it up.
> 3. On the player (mplayer), add a **Climber** next to the Character Controller.
> 4. Ctrl+G. Jump at a ledge, or walk up to it facing it: the player grabs it by itself. **W** pulls up, **A/D** shimmy, **Space** lets go.
> 5. Ladders are never grabbed by themselves: call **Try Grab** from your use key (figure 1.41).


> **Tip**
> Nothing grabs at a high ledge? The feet must come within **Grab Distance** of the hang spot. A lip 2.7 m up is just out of the 0.8 default: raise it to 1.2.


> **Common Mistake**
> The red arrow pointing out of the wall. The player must face the way it points, within Grab Angle, so it never grabs. Turn the Climb Point round 180 degrees.


### It works if…

**It works if…**
- With Debug Draw on, the yellow edge sits on the lip and the red arrow points into the wall.
- The Climber's Debug Draw says **Hanging** when you jump at the ledge, and W puts you on top.
- On a ladder W and S climb, and S at the foot steps off.

*Every setting and node is on the next pages: "1.17 Climbing: in detail".*
