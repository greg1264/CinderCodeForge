# A new game token doesn't fire its event
tags: game token, first write, listener, triggeraschanged, setorcreatetoken, onchange, token event, not fired
about: Creating a token is silent: fire the event once by hand.
status: from the user's own working code (GameTokenSchematyc/GameTokenSchematyc.cpp)
---
```cpp
IGameTokenSystem* pTokens = gEnv->pGameFramework->GetIGameTokenSystem();
const bool existed = pTokens->FindToken(szName) != nullptr;
IGameToken* pToken = pTokens->SetOrCreateToken(szName, TFlowInputData(value));
if (!existed && pToken != nullptr) pToken->TriggerAsChanged(false);
```

- SetOrCreateToken tells listeners when an **existing** token changes. The first write of a new one tells nobody, so the first coin isn't counted on the HUD.
- The first write also fixes the type. Write 0 (int) first and 0.5 becomes 0 later. Create it with the right type.
- To listen for a token that may not exist yet, register for all tokens and compare the name in the event. Registering for one name creates it with a guessed type.
- Reading: `pToken->GetValueAs(value)` returns false when the types don't fit.
