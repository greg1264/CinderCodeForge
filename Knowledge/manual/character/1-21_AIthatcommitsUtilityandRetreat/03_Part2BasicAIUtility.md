# 1.21 AI that commits: Utility and Retreat: Part 2: Basic AI Utility
tags: that, commits, utility, and, retreat, character, svfire, manual, cryengine
about: Every Think Interval, while the Brain has a target, it scores each choice from 0 to 1 and the highest wins.
status: reference (svfire manual v48)
---
### Part 2: Basic AI Utility
Every Think Interval, while the Brain has a target, it scores each choice from 0 to 1 and the highest wins. With no target the Brain wanders and idles as before. It never overrides Search, Hurt or Dead: those belong to the graph.

| Choice | Scores high when |
| --- | --- |
| Attack | The target is inside Attack Range. More with ammo and courage, less when hurt. |
| Chase | The target is out of range. Scaled by courage, less when hurt. |
| Retreat | Health is below Retreat Below Health; less with allies near. Once it is at Retreat Distance it mostly shoots from there. |
| Hold | A small floor (0.15): it stands still when nothing else wants to win. Shows as Idle. |

Courage = Aggression + Ally Courage x allies near (full at 3). Allies are team mates with a Basic AI Brain inside Ally Radius; a Neutral AI has none. The action it is already doing gets Current Action Bonus, so near-equal scores don't jitter, and Min Action Time still applies.
Cornered: a Retreat that has not moved for 2 seconds (no path, back to a wall) turns and fights for 4 seconds before it tries again.
