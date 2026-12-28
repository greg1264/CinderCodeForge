# 1.17 Climbing: Three ways to drive it
tags: climbing, character, svfire, manual, cryengine
about: All three work at the same time, so use as many as you like.
status: reference (svfire manual v48)
---
### Three ways to drive it
All three work at the same time, so use as many as you like.

| Way | What you do |
| --- | --- |
| By itself | Nothing to wire. **Auto Grab Ledges** grabs a ledge in reach while in the air, **Auto** **Grab On Ground** also while standing and facing it. **Keyboard Input** reads W, A, S, D and Space while climbing. |
| By graph | The Climber's nodes: Try Grab, Pull Up, Drop, Climb Move, Can Grab, and a Set and Get for every setting. Its signals tell the graph each step, for animations. |
| From C++ | Every node is a public function on the component, and every signal can be heard with **IClimbListener**. Chapter 3.25. |

When a graph or code sends a Climb Move that is not 0, it wins over the keys until it is set back to 0.
