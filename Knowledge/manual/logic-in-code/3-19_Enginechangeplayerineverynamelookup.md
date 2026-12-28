# 3.19 Engine change: @player in every name lookup
tags: engine, change, player, every, name, lookup, logic-in-code, svfire, manual, cryengine
about: One change in the engine so its own name lookups answer @player too. Needs the source-built engine.
status: reference (svfire manual v48)
---

# 3.19 Engine change: @player in every name lookup
One change in the engine so its own name lookups answer @player too. Needs the source-built engine.

> **Quick start**
> 1. Replace **Code\CryEngine\CryEntitySystem\EntitySystem.cpp** with the svfire version.
> 2. Close Sandbox and build the engine solution (chapter 3.13).
> 3. Build the Code project: Local Player tells the engine who the player is.
> 4. Test in game mode: type **es_PlayerEntityId** in the console. It should not be 0.
> 5. Test in a graph: **FindByName** with Name **@player** gives the player's Entity.


> **Tip**
> The Code project still works on a stock engine. There es_PlayerEntityId does not exist, and Local Player skips it.


> **Common Mistake**
> Expecting an **Entity** pin to take @player. It holds an ID, not text. Feed it from FindByName @player, or from Players::Get Local Player.


### It works if…

**It works if…**
- es_PlayerEntityId shows a number in game mode.
- FindByName @player gives the player, whatever he is called.

*Every setting and node is on the next pages: "3.19 Engine change: @player in every name lookup: in detail".*

## 3.19 Engine change: @player in every name lookup: in

## detail
svfire's own fields have taken @player since chapter 1.1. The engine's lookups did not: they all end in one function, CEntitySystem::FindEntityByName, which only knew real names. The change teaches that function @player. The engine does not know the Local Player component, so the game tells it through a console variable.

| File | What changed |
| --- | --- |
| EntitySystem.cpp (engine) | New console variable **es_PlayerEntityId**. FindEntityByName answers @player, in any letter case, with that entity; 0 finds nothing. |
| LocalPlayer.cpp (Code) | Local Player sets es_PlayerEntityId when it starts and clears it when it goes away. When the variable does not exist, nothing happens. |
| IEntitySystem.h | Unchanged. Only the entity system module rebuilds. |


```cpp
// EntitySystem.cpp, FindEntityByName, before the name map is searched
if (PlayerNameAlias::IsPlayerAlias(sEntityName))
{
    const EntityId playerId = static_cast<EntityId>(
        static_cast<uint32>(PlayerNameAlias::s_playerEntityId));
    return playerId != INVALID_ENTITYID ? GetEntity(playerId) : nullptr;
}
```

```cpp
// LocalPlayer.cpp
if (ICVar* pVar = gEnv->pConsole->GetCVar("es_PlayerEntityId"))
    pVar->Set(static_cast<int>(id));
```

### What takes @player afterwards

| Where | How |
| --- | --- |
| Schematyc | **FindByName** under Entity. Its Entity then feeds any Entity pin. |
| Flow Graph | The FindEntityByName node. |
| Lua | **System.GetEntityByName("@player")**. |
| Track View | Camera and entity names in Scene and Entity nodes. |
| Console commands | Those that take an entity name. |
| All of them end in FindEntityByName. A search of the engine source for it finds 85 lines in 50 files; the GameSDK ones are Crytek's sample game, which svfire does not use. |  |


### What does not
• Entity pins and the editor's entity picker: they hold an ID, never a name. • Saved entity references in levels and graphs, for the same reason. • An entity really named @player. The alias wins, as it does in svfire's own fields.

