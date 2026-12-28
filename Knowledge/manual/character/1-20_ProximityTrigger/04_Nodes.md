# 1.20 Proximity Trigger: Nodes
tags: proximity, trigger, character, svfire, manual, cryengine
about: From C++: CProximityTriggerComponent in Components/ProximityTrigger.h has every node as a function and Set / Get for every setting.
status: reference (svfire manual v48)
---
### Nodes

| Node and pins | What it does |
| --- | --- |
| **Is Entity Inside** ['m', 'In: Entity. Out: Inside'] | True if it was inside at the last check. |
| **Get Inside Count** ['m', 'Out: Count'] | How many are inside. |
| **Get Inside Entity** ['m', 'In: Index. Out: Entity'] | 0 = the one inside longest; none when out of range. |
| **Set / Is Trigger Enabled** ['m', 'Enabled'] | Off stops checks. On starts fresh: anyone already inside fires Entered. |
| **Reset Trigger** | Forgets who is inside and turns checks on, also after Once fired. |
| **Set / Get Trigger ...** ['m', 'Shape, Size, Radius, Offset, Player Only,'] ['m', 'Entity Types, Team Filter, Once, Check'] ['m', 'Interval, Enter Channel, Leave Channel,'] ['m', 'Debug Draw'] | One pair per setting. A Set goes back to the Properties value when game mode ends. |

From C++: CProximityTriggerComponent in Components/ProximityTrigger.h has every node as a function and Set / Get for every setting. IProximityTriggerListener with ProximityTriggerSignals::AddListener hears the four signals with no graph (pass a trigger id to hear only that one).
