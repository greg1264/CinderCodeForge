# 4.15 Climbing in a graph: Set and Get during play, When the graph does nothing
tags: climbing, graph, logic-in-schematyc, svfire, manual, cryengine
about: Every Climber and Climb Point setting has a Set and a Get (all of them in chapter 6.11).
status: reference (svfire manual v48)
---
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
