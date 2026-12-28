# Find an entity by name, or the player
tags: findentitybyname, player, local player, @player, target name, name, getlocalplayerid, client
about: Let a property name the target, with @player for the player.
status: from the user's own working code (Components/LocalPlayer.cpp, Components/InRange.cpp)
---
```cpp
#include "LocalPlayer.h"

IEntity* pTarget = CLocalPlayerComponent::FindEntityByNameOrPlayer(m_targetName.c_str());   // "@player" or an entity's name
const EntityId playerId = CLocalPlayerComponent::GetLocalPlayerId();                         // INVALID_ENTITYID when there is none
```

- Property: `Schematyc::CSharedString m_targetName = "@player";`. Everything else in the project understands @player as well.
- gEnv->pEntitySystem->FindEntityByName(name) alone doesn't know @player.
- In this project the framework's client entity is not the character that is played: that one stands in the level and has the Local Player component.
- No match: warn **once** (cryengine/debug/WarnOnce) and go on. A misspelled name is otherwise a silent "never in range".
- By name is a search: a few times a second is fine, not for every entity on every frame.
