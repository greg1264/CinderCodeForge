# 3.7 Tokens, named signals, gates and delays in code: Watching a token change
tags: tokens, named, signals, gates, and, delays, code, logic-in-code, svfire, manual, cryengine
about: Polling a token in Update works and is wasteful.
status: reference (svfire manual v48)
---
### Watching a token change
Polling a token in Update works and is wasteful. The system has listeners:

```cpp
class CMyThing final : public IEntityComponent, public IGameTokenEventListener
{
    virtual void OnGameTokenEvent(EGameTokenEvent event, IGameToken* pToken) override
    {
        if (pToken == nullptr || stricmp(m_watched.c_str(), pToken->GetName()) != 0)
            return;
        const bool stillExists = event != EGAMETOKEN_EVENT_DELETE;
        // ...
    }
};
pSystem->RegisterListener(this);      // when the watched name is set
pSystem->UnregisterListener(this);    // in the destructor, without fail
```
The listener hears every token, so the first thing in the callback is a name comparison, done case-insensitively because token names in graphs are not typed consistently. Unregistering in the destructor is not optional: the system keeps raw pointers, and a component destroyed while still registered takes the next token change
down with it.
