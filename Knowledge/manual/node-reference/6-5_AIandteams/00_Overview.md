# 6.5 AI and teams
tags: and, teams, node-reference, svfire, manual, cryengine
about: The Basic AI brain, navigator, action controller and weapon, Gameplay Team and AI Spawn Zone.
status: reference (svfire manual v48)
---
# 6.5 AI and teams
The Basic AI brain, navigator, action controller and weapon, Gameplay Team and AI Spawn Zone.

> **Quick start**
> 1. An AI entity has Basic AI Brain, Basic AI Navigator, Basic AI Action Controller and Basic AI Weapon, plus Gameplay Team.
> 2. Gameplay Team decides who fights whom: Team 1 and Team 2 are hostile to each other, Neutral is neither.
> 3. AI Spawn Zone goes on an entity of its own. The AIs near it, or spawned by it, take its Team.
> 4. In C++: #include "GameTokenSchematyc/GameTokenSchematyc.h", and "Components/AISpawnZone.h" for the zone.
> 5. Get each component from the entity that has it and call the function shown.


> **Tip**
> Accuracy (1 perfect, 0.5 half) and Attack Range are made for difficulty settings.


> **Common Mistake**
> Set Basic AI Target with an entity that is not hostile is refused: Accepted is false. Put the two on different teams first.


### It works if…

**It works if…**
- Is Basic AI Moving and IsMoving() in code agree.
- Basic AI Target Found reaches the graph when the brain finds a hostile.
- AI Spawned reaches the zone's graph once for each AI it spawns.

*Every setting and node is on the next pages: "6.5 AI and teams: in detail".*
