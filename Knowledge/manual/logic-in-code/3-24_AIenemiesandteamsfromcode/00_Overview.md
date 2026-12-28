# 3.24 AI enemies and teams from code
tags: enemies, and, teams, from, code, logic-in-code, svfire, manual, cryengine
about: The same AIs in C++: sides, spawn zones, one AI's brain, its signals and settings, and the death switch.
status: reference (svfire manual v48)
---
# 3.24 AI enemies and teams from code
The same AIs in C++: sides, spawn zones, one AI's brain, its signals and settings, and the death switch.

> **Quick start**
> 1. Include **GameTokenSchematyc/GameTokenSchematyc.h** and **Components/GlobalNodes.h**, plus **Components/AISpawnZone.h** for zones.
> 2. Put any entity on a side with **Nodes::GameplayTeams::SetEntityTeam(id,** **EGameplayTeam::Team2)**. It adds a Gameplay Team when there is none.
> 3. Get a zone with **GetComponent<CAISpawnZoneComponent>()**, then call **SpawnAIGroup()**, **DespawnAIGroup()** or **SetZoneTeam()**.
> 4. Steer one AI through its **CBasicAIBrainComponent**: **SetTarget()**, **AlertAllies()**, **SetAiBrainViewAngle()** and the other Set/Get calls, and **SetEnabled(false)** when it dies.
> 5. Hear its signals: derive from **IAISignalListener**, override the ones you need, and call **AISignals::AddListener(this)**.
> 6. When the player dies: **Nodes::Input::SetPlayerInputEnabled("inputbindings", false)**, and true again at respawn.


> **Tip**
> **ReceiveRaycastHit()** on the target's Team Raycast Hit Listener lands a hit with no gun, such as a melee swing. It checks the teams the same way a shot does.


> **Common Mistake**
> Forgetting **AISignals::RemoveListener(this)** in the destructor. The list keeps the pointer, so the next AI signal calls an object that is gone and the game crashes.


### It works if…

**It works if…**
- Nodes::GameplayTeams::GetEntityTeam(id) gives back the team you set.
- SpawnAIGroup() returns how many it spawned, and the console shows the zone's [AI Spawn Zone] spawned line.
- Your OnBasicAITargetFound() runs when an AI sees the player, with or without a graph on that AI.

*Every setting and node is on the next pages: "3.24 AI enemies and teams from code: in detail".*
