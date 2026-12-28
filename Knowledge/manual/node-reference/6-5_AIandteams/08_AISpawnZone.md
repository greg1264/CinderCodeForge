# 6.5 AI and teams: AI Spawn Zone
tags: and, teams, node-reference, svfire, manual, cryengine
about: C++: CAISpawnZoneComponent, in Components/AISpawnZone.h.
status: reference (svfire manual v48)
---
### AI Spawn Zone
**C++:** CAISpawnZoneComponent, in Components/AISpawnZone.h. Get it with GetComponent<CAISpawnZoneComponent>() on the zone entity.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Spawn AI Group** ['m', 'Out: Spawned'] | Spawns Count x AI Class around the zone on its Team, unless the group is already out. Spawned is how many. |
|  |  |
| **Despawn AI Group** ['m', 'No pins'] | Removes every AI this zone spawned, with their guns. |
|  |  |
| **Get AI Group Count** ['m', 'Out: Count'] | How many AIs this zone spawned still exist. |
|  |  |
| **Set Zone Team** ['m', 'In: Team'] | The team for AIs claimed or spawned from now on. Back to the Properties value when game mode ends. |
|  |  |
| **Get Zone Team** ['m', 'Out: Team'] | Current Team. |
|  |  |


| Signal and pins | When it is sent |
| --- | --- |
| **AI Spawned** ['m', 'Pins: Entity'] | Sent once a spawned AI is in and on the zone's Team. |
| Code only: **CAISpawnZoneComponent::FindTeamFor(id, position, team)** is static and gives the team the zones hand that AI: the zone that spawned it, otherwise the nearest enabled zone whose Claim Radius reaches it. False when no zone applies. |  |
