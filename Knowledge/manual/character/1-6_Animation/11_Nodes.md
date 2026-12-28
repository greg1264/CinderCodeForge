# 1.6 Animation: Nodes
tags: animation, character, svfire, manual, cryengine
about: Nodes: Node (Animation Queue), Use Animation Set, Play From Set, Set Running
status: reference (svfire manual v48)
---
### Nodes

| Node (Animation Queue) | What it does |
| --- | --- |
| Use Animation Set | Set Name: picks the set whose Set Names lists it, and replays the current movement from the new set straight away. Found is false when no set has that name; the current set stays. |
| Play From Set | Name: plays that name from the current set. Safe to call every frame, like Play Base Animation. Found is false when nothing was found. |
| Set Running | Running: switches to the run clips and run speeds, and replays the current movement. |
| Which clip plays, first match wins: • The slot's picked animation, or its Run Animation while running. • While running: <Group>_runforward.caf and the others, found by name, at normal speed. • While running: the slot's walk animation at its Run Speed. • <Group>_<name>.caf, found by name. |  |
