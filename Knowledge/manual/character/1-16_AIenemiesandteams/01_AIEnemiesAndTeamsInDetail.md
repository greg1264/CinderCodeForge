# 1.16 AI enemies and teams: AI enemies and teams: in detail
tags: enemies, and, teams, character, svfire, manual, cryengine
about: An svfire AI is one entity with a handful of components, each with one job.
status: reference (svfire manual v48)
---
## 1.16 AI enemies and teams: in detail
An svfire AI is one entity with a handful of components, each with one job. There is no behaviour tree and no Factions.xml. Most of the setup is ticks and numbers in Properties; the graph only does what is special to that AI, such as losing health.

| Component | What it is for |
| --- | --- |
| Basic AI Brain | Sees and picks the nearest enemy, keeps after it, tells its friends, and walks the area while it has nobody. |
| Basic AI Action Controller | Holds the current action (Idle, Patrol, Chase, Attack and so on) and sends **Basic AI** **Action Changed** when it changes. |
| Basic AI Navigator | Moves the AI where the action says, through the stock AI Navigation Agent and the Character Controller. |
| Basic AI Weapon | Spawns the AI's own gun, aims it, and pulls the trigger while attacking. |
| Gameplay Team | The side: Neutral, Team 1 (player and allies) or Team 2 (enemies). |
| Team Raycast Hit Listener | Takes hits only from the other side, and sends **Team Raycast Hit**. |
| AI Spawn Zone | On an entity of its own, not on the AI. Gives the AIs near it a side, and can spawn a group. |
