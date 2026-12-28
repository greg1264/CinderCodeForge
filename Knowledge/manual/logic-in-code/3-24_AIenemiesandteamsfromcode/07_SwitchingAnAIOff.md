# 3.24 AI enemies and teams from code: Switching an AI off
tags: enemies, and, teams, from, code, logic-in-code, svfire, manual, cryengine
about: There is no single kill call: the graph that counts health decides when.
status: reference (svfire manual v48)
---
### Switching an AI off
There is no single kill call: the graph that counts health decides when. These are the pieces it has, and each one is a node as well. Leaving game mode switches them all back.

```cpp
pBrain->SetEnabled(false);                       // stops searching, drops its target
if (auto* pNav = pAI->GetComponent<CBasicAINavigatorComponent>())
    pNav->SetEnabled(false);                     // stops moving
if (auto* pAction = pAI->GetComponent<CBasicAIActionControllerComponent>())
    pAction->SetAction(EBasicAIAction::Dead);    // its gun only fires on Attack
```

```cpp
// Neutral: other AIs drop it as a target, and its listener refuses more hits
Nodes::GameplayTeams::SetEntityTeam(pAI->GetId(), EGameplayTeam::Neutral);
```
