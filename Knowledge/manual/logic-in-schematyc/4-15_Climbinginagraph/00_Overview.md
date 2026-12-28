# 4.15 Climbing in a graph
tags: climbing, graph, logic-in-schematyc, svfire, manual, cryengine
about: Which graph gets which climb nodes, the use key, and animations from the climb signals.
status: reference (svfire manual v48)
---
# 4.15 Climbing in a graph
Which graph gets which climb nodes, the use key, and animations from the climb signals.

> **Quick start**
> 1. The ledge or ladder entity needs no graph. Its **Climb Point** works from Properties alone.
> 2. The climbing nodes are on mplayer, where the **Climber** is: Add, then the Climber group.
> 3. Use key: in playerinteractions, **Player Action Signal**, a **Switch [String]** on Text 2, and the **use** case into **Try Grab**.
> 4. Animations: add the Climber's signals, such as **Ledge Grabbed**, and start the animation from each.
> 5. Change a setting during play with its **Set** node. Esc puts it back.


> **Tip**
> W, A, S, D and Space already work while climbing, with Keyboard Input on. The graph only needs the use key and the animations.


> **Common Mistake**
> Looking for Try Grab in the ladder's graph. A ladder only has the Climb Point's Set and Get nodes (figure 4.9, right). The climbing nodes are on mplayer.


### It works if…

**It works if…**
- Use at the foot of a ladder puts you on it, and Grabbed is true.
- A Log on Ledge Grabbed prints once per grab.
- After Esc, the Properties panel shows the original values.

*Every setting and node is on the next pages: "4.15 Climbing in a graph: in detail".*
