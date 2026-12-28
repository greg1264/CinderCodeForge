# 3.24 AI enemies and teams from code: One AI's brain
tags: enemies, and, teams, from, code, logic-in-code, svfire, manual, cryengine
about: Get the brain from the AI's entity.
status: reference (svfire manual v48)
---
### One AI's brain
Get the brain from the AI's entity. SetTarget() is refused, false, when the entity is not hostile to the AI. With Automatically Command Actions on, a new target sends Chase by itself, as the node does.

```cpp
CBasicAIBrainComponent* pBrain = pAI->GetComponent<CBasicAIBrainComponent>();
if (pBrain != nullptr)
{
    const EntityId playerId = Nodes::Players::GetLocalPlayer();
    if (pBrain->SetTarget(Schematyc::ExplicitEntityId(playerId)))
    {
        const int32 joined = pBrain->AlertAllies();   // allies with no target join in
    }
```

```cpp
    // Can it see the player right now? true: only inside its View Angle
    IEntity* pPlayer = gEnv->pEntitySystem->GetEntity(playerId);
    const bool seen = pBrain->CanSee(pPlayer, true);
```

```cpp
    if (pBrain->HasTarget())
        CryLogAlways("%.1f m to its target", pBrain->GetTargetDistance());
}
```
