# Level loaded, game started, shutting down
tags: system event, isystemeventlistener, onsystemevent, level load, post init, shutdown, registerlistener, plugin event
about: Which system event says what, and how to listen.
status: names checked against the CRYENGINE 5.7 headers (ISystem.h); written for this note, not run in a game
---
```cpp
class CMySystem final : public ISystemEventListener
{
public:
	CMySystem()  { gEnv->pSystem->GetISystemEventDispatcher()->RegisterListener(this, "CMySystem"); }
	~CMySystem()
	{
		if (gEnv != nullptr && gEnv->pSystem != nullptr)
			gEnv->pSystem->GetISystemEventDispatcher()->RemoveListener(this);
	}
	virtual void OnSystemEvent(ESystemEvent event, UINT_PTR wparam, UINT_PTR lparam) override
	{
		if (event == ESYSTEM_EVENT_LEVEL_GAMEPLAY_START) { }
	}
};
```

| Event | When |
|---|---|
| ESYSTEM_EVENT_GAME_POST_INIT | the framework is up: load the first map here |
| ESYSTEM_EVENT_REGISTER_FLOWNODES | register flow graph nodes |
| ESYSTEM_EVENT_LEVEL_LOAD_PREPARE / _START | a level starts loading |
| ESYSTEM_EVENT_LEVEL_LOAD_END | it is loaded |
| ESYSTEM_EVENT_LEVEL_GAMEPLAY_START | play begins |
| ESYSTEM_EVENT_LEVEL_UNLOAD | drop everything that belongs to the level |
| ESYSTEM_EVENT_FAST_SHUTDOWN | the program ends |

- Don't register from a static object's constructor: gEnv is still null then.
- For a single entity you rarely need these. ENTITY_EVENT_LEVEL_LOADED and GameplayStarted come to components.
