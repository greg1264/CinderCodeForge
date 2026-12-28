# 3.2 The plugin entry point
tags: the, plugin, entry, point, logic-in-code, svfire, manual, cryengine
about: What CGamePlugin does when Game.dll loads.
status: reference (svfire manual v48)
---

# 3.2 The plugin entry point
What CGamePlugin does when Game.dll loads.

> **Quick start**
> 1. It listens for engine events, like **GAME_POST_INIT** and **LEVEL_UNLOAD**.
> 2. The launcher is sent to the **mainmenu** level. Sandbox opens your own level instead.
> 3. It registers every component and node with Schematyc.
> 4. Each file registers itself with **CRY_STATIC_AUTO_REGISTER_FUNCTION**.


> **Tip**
> A new component needs no change here: write the file, end it with the macro, add it to CMakeLists.


> **Common Mistake**
> A finished component that never shows in Add Component is almost always a missing **CRY_STATIC_AUTO_REGISTER_FUNCTION**.


### It works if…

**It works if…**
- Your component appears in Sandbox after a rebuild.

*Every setting and node is on the next pages: "3.2 The plugin entry point: in detail".*

## 3.2 The plugin entry point: in detail
**CGamePlugin** is created once when Game.dll loads. It does three jobs: it listens for engine system events, it registers everything with Schematyc, and it creates a player entity when a client connects.

```cpp
void CGamePlugin::OnSystemEvent(ESystemEvent event, UINT_PTR w, UINT_PTR l)
{
    switch (event)
    {
    case ESYSTEM_EVENT_GAME_POST_INIT:
        gEnv->pGameFramework->AddNetworkedClientListener(*this);
        if (!gEnv->IsEditor())
            gEnv->pConsole->ExecuteString("map mainmenu s", false, true);
        break;
```

```cpp
    case ESYSTEM_EVENT_REGISTER_SCHEMATYC_ENV:
        // runs every CRY_STATIC_AUTO_REGISTER_FUNCTION in the module
        break;
    }
}
```

| Event | What svfire does with it |
| --- | --- |
| ESYSTEM_EVENT_GAME_POST_INIT | The engine is up. The launcher is sent to the **mainmenu** level, and the menu there loads the real level. Sandbox is skipped, because the editor opens whatever level you were working on. |
| ESYSTEM_EVENT_REGISTER_SCHEMA TYC_ENV | Registers the package. This is the one moment components and nodes can be added to Schematyc. |
| ESYSTEM_EVENT_LEVEL_UNLOAD | Clears the player map, so nothing points at entities from the level just unloaded. |


### Registration is collected, not listed
The plugin does not name the components it registers. Each file ends with a macro that adds its own registration function to a static list, and the plugin runs the whole list when the engine asks:

```cpp
namespace
{
    static void RegisterPlayerComponent(Schematyc::IEnvRegistrar& registrar)
    {
        auto scope = registrar.Scope(IEntity::GetEntityScopeGUID());
        scope.Register(SCHEMATYC_MAKE_ENV_COMPONENT(CPlayerComponent));
    }
```

```cpp
    CRY_STATIC_AUTO_REGISTER_FUNCTION(&RegisterPlayerComponent);
}
```
So a new component is added by writing its file and naming it in CMakeLists. Nothing central has to be edited, and forgetting the macro is the usual reason a finished component never appears in the Add Component list.
The destructor matters as much as the setup. It removes the listeners, deregisters the Schematyc package, and calls **UISprite::UnloadAtlas()**: every loaded atlas holds a texture reference for the life of the module, and without that call the reference survives a Sandbox DLL reload and leaks.

