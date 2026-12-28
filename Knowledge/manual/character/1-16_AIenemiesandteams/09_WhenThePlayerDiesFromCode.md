# 1.16 AI enemies and teams: When the player dies, From code
tags: enemies, and, teams, character, svfire, manual, cryengine
about: Input::Set Player Input Enabled switches an action map off and back on, the way an open menu does.
status: reference (svfire manual v48)
---
### When the player dies
**Input::Set Player Input Enabled** switches an action map off and back on, the way an open menu does. Give it **inputbindings** and false at death, true at respawn. Movement, other bound keys and Player Abilities keys stop, and mouse look pauses. A respawn menu opened on the death cam still works: the map stays off until the menu has closed and input is set back on, in either order. Leaving game mode puts it back.

### From code

| In the graph | In C++ |
| --- | --- |
| Spawn AI Group | pZone->SpawnAIGroup(), on CAISpawnZoneComponent in Components/AISpawnZone.h |
| Alert Basic AI Allies | pBrain->AlertAllies(), on CBasicAIBrainComponent |
| Get Basic AI Weapon | pAIWeapon->GetAiWeaponEntity(), on CBasicAIWeaponComponent |
| Gameplay Teams::Set Entity Team | Nodes::GameplayTeams::SetEntityTeam(id, EGameplayTeam::Team1) |
| Input::Set Player Input Enabled | Nodes::Input::SetPlayerInputEnabled("inputbindings", false) |
| Every node and signal here, with its full C++ call, is in chapter 6.5, and the global ones in 6.1. |  |
