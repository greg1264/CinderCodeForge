# 6.5 AI and teams: Team Raycast Hit Listener
tags: and, teams, node-reference, svfire, manual, cryengine
about: C++: CTeamRaycastHitListenerComponent, in GameTokenSchematyc/GameTokenSchematyc.h.
status: reference (svfire manual v48)
---
### Team Raycast Hit Listener
**C++:** CTeamRaycastHitListenerComponent, in GameTokenSchematyc/GameTokenSchematyc.h. It has no nodes; its signals tell the graph what happened.

| Signal and pins | When it is sent |
| --- | --- |
| **Team Raycast Hit** ['m', 'Pins: Attacker Entity, Attacker Team,'] ['m', 'Target Team, Damage, Hit Position, Hit'] ['m', 'Normal, Hit Distance, Attacker Team'] ['m', 'Name, Target Team Name'] | Sent on a raycast target only when the attacker and target Gameplay Teams are hostile. The two Name pins carry the teams as text, Neutral, Team1 or Team2, for a Switch [String]. |
