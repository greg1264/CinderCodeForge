# Name, GUID or EntityId?
tags: entityid, guid, name, identify, reference, save, unique, find entity, reload, persistent id
about: Which of the three to store, and when each one stops being valid.
status: from the user's own working code (GameTokenSchematyc/GameTokenSchematyc.cpp)
---
| | Lives as long as | Use it for |
|---|---|---|
| EntityId | the entity in this session | members, signals, lists |
| GetGuid() | the placed entity, over restarts | save files |
| GetName() | nobody renames it | things a person types |

```cpp
IEntity* pEntity = gEnv->pEntitySystem->GetEntity(m_targetId);                 // null when it is gone
const EntityId id = gEnv->pEntitySystem->FindEntityByGuid(savedGuid);
IEntity* pByName = gEnv->pEntitySystem->FindEntityByName("Door1");             // the FIRST of that name
```

- Two entities with one name: FindEntityByName picks either. Make names unique when code depends on them.
- Ids are used again after a level reload. When you keep one over a reload, compare the name too before you trust it.
- In save files look for the GUID first in the whole file, and only then for the name. A new entity with an old name must not get the old state.
