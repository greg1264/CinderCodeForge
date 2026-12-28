# Save numbers in game tokens
tags: game token, igametoken, setorcreatetoken, getvalueas, tflowinputdata, save, load, score, progress
about: Read and write a token from C++, so graphs and saved games see it.
status: from the user's own working code (Components/SkillPoints.cpp)
---
```cpp
#include <CryGame/IGameTokens.h>

IGameTokenSystem* pSystem = gEnv->pGameFramework != nullptr ? gEnv->pGameFramework->GetIGameTokenSystem() : nullptr;

// write
const bool existed = pSystem->FindToken(name.c_str()) != nullptr;
IGameToken* pToken = pSystem->SetOrCreateToken(name.c_str(), TFlowInputData(value));     // int32, float, bool, string
if (!existed && pToken != nullptr) pToken->TriggerAsChanged(false);                      // a new token sends no change by itself

// read
int32 value = 0;
if (IGameToken* pToken = pSystem->FindToken(name.c_str())) pToken->GetValueAs(value);
```

- A token that isn't there means "never saved before": keep the start value, don't write 0.
- Give your tokens a prefix ("skills.") from a property, so two components don't share one.
- Load in Begin(), after the saved game is in, not in Initialize().
- In Sandbox, leaving game mode puts the start values back and writes nothing.
