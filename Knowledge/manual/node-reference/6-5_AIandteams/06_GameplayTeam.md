# 6.5 AI and teams: Gameplay Team
tags: and, teams, node-reference, svfire, manual, cryengine
about: C++: CGameplayTeamComponent, in GameTokenSchematyc/GameTokenSchematyc.h.
status: reference (svfire manual v48)
---
### Gameplay Team
**C++:** CGameplayTeamComponent, in GameTokenSchematyc/GameTokenSchematyc.h. Get it with GetComponent<CGameplayTeamComponent>() on the entity that has it.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Set Gameplay Team** ['m', 'In: Team'] | Puts this entity on Team (Neutral, Team 1 or Team 2). Sends Gameplay Team Changed when it changes. |
|  |  |
| **Get Gameplay Team** ['m', 'Out: Team'] | This entity's team. |
|  |  |
| **Get Entity Gameplay Team** ['m', 'In: Entity'] ['m', 'Out: Team'] | Entity's team; Neutral when it has no Gameplay Team. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Get Gameplay Relationship** ['m', 'In: Entity'] ['m', 'Out: Relationship'] | Friendly when both are on the same team, Hostile when Team 1 meets Team 2, Neutral when either is Neutral. |
|  |  |
| **Is Gameplay Friendly** ['m', 'In: Entity'] ['m', 'Out: Friendly'] | True when Entity is on the same team as this entity. |
|  |  |
| **Is Gameplay Hostile** ['m', 'In: Entity'] ['m', 'Out: Hostile'] | True when Entity is on the other team. |
|  |  |
| **Is Gameplay Neutral** ['m', 'In: Entity'] ['m', 'Out: Neutral'] | True when either side is Neutral. |
|  |  |


| Signal and pins | When it is sent |
| --- | --- |
| **Gameplay Team Changed** ['m', 'Pins: Previous Team, New Team'] | Sent when Set Gameplay Team changes this entity's team. |
