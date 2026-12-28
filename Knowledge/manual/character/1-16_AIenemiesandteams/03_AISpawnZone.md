# 1.16 AI enemies and teams: AI Spawn Zone
tags: enemies, and, teams, character, svfire, manual, cryengine
about: Every copy of an AI in the level is the same Schematyc class, and saving the class overwrites every copy's settings.
status: reference (svfire manual v48)
---
### AI Spawn Zone
Every copy of an AI in the level is the same Schematyc class, and saving the class overwrites every copy's settings. So the side is not set on the AI. It comes from where the AI is.
Give the zone an entity of its own: **Create Object > Components > AI Utilities > AI Spawn Zone**, or an empty entity with the component added. Its settings are saved with the level, so every zone keeps its own.

| Property | What it does |
| --- | --- |
| Enabled | Claims the AIs near it and spawns its group. Default on. |
| Team | The side this zone's AIs are on. Default Team 2. |
| Claim Radius | AIs within this distance take the zone's Team when the game starts. When several zones reach, the nearest wins. 0 reaches any distance. Default 50. |
| AI Class | Optional: the entity class to spawn here. Empty spawns nothing. |
| Count | How many to spawn, up to 64. 0 spawns none. |
| Spawn Radius | How far from the zone they are spread, in metres. Default 4. |
| Spawn Distance | 0 spawns the group when the game starts. Otherwise when the player first comes this close. |
| Despawn Distance | With Spawn Distance: the group is removed when the player is farther than this, and spawned afresh on return, so dead ones come back. 0 keeps them. |
| Debug Logging | Prints what it spawns and the AIs it claims. Default on. |


| An AI | Takes its team from |
| --- | --- |
| Spawned by a zone | That zone, wherever it has wandered. |
| Placed in the level | The nearest enabled zone whose Claim Radius reaches it. |
| That no zone reaches | Its own Gameplay Team. |
| The brain takes the team on its first update in game mode, before it looks for targets, so the AI's graph and name do not matter. Spawned AIs are named after the zone with _ai_ and a number on the end. Nothing spawns in the first half second of game mode, and leaving game mode removes everything a zone spawned, with their guns. |  |

Figure 1.34. The console with Debug Logging on: a zone claims two placed AIs for team 2, and each AI spawns its own gun.
