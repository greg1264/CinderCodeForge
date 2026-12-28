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

## 4.15 Climbing in a graph: in detail
Two components on two entities. A graph only sees the nodes and signals of the components on its own entity, so the ledge or ladder and the player each get their own set.

| Graph | What its Add list has |
| --- | --- |
| The ledge or ladder entity | Climb Point: a Set and a Get for Enabled, Climb Mode, Width, Height, Hang Offset, Climb Over Offset, Allow Climb Over, Allow Climb Down and Debug Draw. No signals. |
| mplayer, any of its graphs | Climber: Try Grab, Pull Up, Drop, Climb Move, Can Grab, Is Climbing, Get Climb State, Get Climb Point, a Set and a Get for every setting, and the eight climb signals. |


### The use key
The same graph as figure 1.41. Text 2 carries the action's name, so the **use** case only runs for the use key. Try Grab takes whatever is in reach: a ladder, a ledge, or, standing on top, the edge to climb down.
• **Grabbed** is false when nothing is in reach. Leave it unwired, or Branch on it for a "nothing here" sound. • Chapter 4.14's Raycast Signal chain answers the same press. With no Climb Point in reach, Try Grab
does nothing, so cars and doors work as before. • Ledges grab by themselves while jumping (Auto Grab Ledges). Try Grab is their backup, and the only way onto a ladder.

### Animations from the signals
The Climber moves the player but plays nothing. Add each signal you need to the same graph as your other animations, and start the animation from it, as in chapter 1.6.

| Signal | Play |
| --- | --- |
| Ledge Grabbed | The hang idle. |
| Ladder Entered | The ladder idle. |
| Pull Up Started | The pull up. From Ladder true: climbing off the top of a ladder instead. |
| Climb Down Started | Climbing down over the edge. To Ladder says onto a ladder or down to a hang. |
| Pull Up Done, Ladder Exited | Back to the normal move animations. |
| Climb Dropped | The fall. |
| Climb Move Changed | Moving false: the idle again. Right 1 or -1: shimmy right or left. Up 1 or -1: climb the ladder up or down. |
| Climb Move Changed only fires when the movement changes, not every frame, so give it looping animations. Get Climb State says Hanging or Ladder, to pick which idle. |  |


### Set and Get during play
Every Climber and Climb Point setting has a Set and a Get (all of them in chapter 6.11). They work like chapter 4.12: the change shows at once, and Esc puts it back. Block Action Map and Keep Collider wait for the next grab.
Harder climbing on a difficulty button: Set Grab Distance 0.6 and Set Ladder Speed 0.8, on mplayer. A ladder that breaks: Set Climb Point Enabled false in the ladder's own graph. Anyone on it drops.

### When the graph does nothing

| Symptom | Cause and fix |
| --- | --- |
| Try Grab never runs | The Switch case is spelled differently from the action in Text 2. A Log on the use case shows whether it runs. |
| Grabbed is always false | Nothing is in reach. The Climber's Debug Draw says (in reach) when Try Grab would work (chapter 1.17). |
| Stuck in the hang animation on top | Nothing starts the normal animations again: wire Pull Up Done. |
| Climb signals not in the Add list | You are in the ladder's graph. They are on mplayer, under Climber. |


