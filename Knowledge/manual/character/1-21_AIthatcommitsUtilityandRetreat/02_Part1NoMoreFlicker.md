# 1.21 AI that commits: Utility and Retreat: Part 1: no more flicker
tags: that, commits, utility, and, retreat, character, svfire, manual, cryengine
about: Never delayed by Min Action Time: leaving Idle or Patrol, Chase to Attack, going to Hurt or Dead, and any graph Set Basic AI Action.
status: reference (svfire manual v48)
---
### Part 1: no more flicker

| Property | What it does |
| --- | --- |
| Min Action Time (Action Controller) | Seconds an action is kept before the Brain, Weapon or Utility may switch it. Default 0.75; 0 is off. A request in the meantime is applied once the time is up. |
| Resume Margin (Navigator) | After stopping at Stopping Distance it moves again only once the destination is this many metres further. Default 0.75. |
| Resume Chase Margin (Basic AI Weapon) | Auto Attack: metres past Attack Range before it chases again. Default 2. |

Never delayed by Min Action Time: leaving Idle or Patrol, Chase to Attack, going to Hurt or Dead, and any graph Set Basic AI Action. Dead is only left when a graph says so.
