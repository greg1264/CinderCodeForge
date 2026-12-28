# 3.7 Tokens, named signals, gates and delays in code: Game tokens
tags: tokens, named, signals, gates, and, delays, code, logic-in-code, svfire, manual, cryengine
about: Tokens belong to the game framework, not to an entity, so no component is needed to reach them: TFlowInputData is the wrapper that lets one call write a token o
status: reference (svfire manual v48)
---
### Game tokens
Tokens belong to the game framework, not to an entity, so no component is needed to reach them:

```cpp
IGameTokenSystem* GetGameTokenSystem()
{
    return (gEnv != nullptr && gEnv->pGameFramework != nullptr)
        ? gEnv->pGameFramework->GetIGameTokenSystem()
        : nullptr;
}
// read
int32 health = 0;
if (IGameToken* pToken = pSystem->FindToken("health"))
    pToken->GetValueAs(health);
// write
pSystem->SetOrCreateToken("health", TFlowInputData(health - 10));
```
TFlowInputData is the wrapper that lets one call write a token of any type, which is why the Set nodes are templated over it. GetValueAs converts, so the same token can be read as an int, a float, a bool or a string; that is how the Game Token Changed signal manages to carry all four.
One wrinkle worth keeping. SetOrCreateToken sends the change event for a token that already exists, but a token it has just created is silent. This project calls pToken->TriggerAsChanged(false) on the first write, so listeners behave the same whether the token was in the level's library or made on the spot.
