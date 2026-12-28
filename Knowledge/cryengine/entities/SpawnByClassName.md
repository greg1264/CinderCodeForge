# Spawn an entity of a class (also a Schematyc class)
tags: spawn, spawnentity, class, findclass, sentityspawnparams, schematyc class, enemy, projectile, prefab, no save
about: Spawn from code by class name, with a unique name, never saved into the level.
status: from the user's own working code (Components/EntitySpawner.cpp)
---
```cpp
IEntityClass* pClass = gEnv->pEntitySystem->GetClassRegistry()->FindClass(m_entityClass.value.c_str());   // e.g. schematyc::troll
if (pClass == nullptr)
{
	CryWarning(VALIDATOR_MODULE_GAME, VALIDATOR_WARNING, "[Name] '%s': Entity Class '%s' was not found", m_pEntity->GetName(), m_entityClass.value.c_str());
	return nullptr;
}
string name;
name.Format("%s_%u", m_pEntity->GetName(), ++g_spawnSerial);

SEntitySpawnParams spawnParams;
spawnParams.pClass = pClass;
spawnParams.sName = name.c_str();
spawnParams.vPosition = position;
spawnParams.qRotation = rotation;
spawnParams.nFlags = ENTITY_FLAG_NO_SAVE;               // game only: never saved into the level
IEntity* pNew = gEnv->pEntitySystem->SpawnEntity(spawnParams);
if (pNew != nullptr) m_spawned.push_back(pNew->GetId());
```

- An empty helper entity: GetClassRegistry()->GetDefaultClass().
- Only in game: outside game mode a spawned entity stays in the editor's level.
- Keep the id, not the pointer (cryengine/entities/KeepTheId).
- `name` must live until SpawnEntity is called: sName only points at it.
- Limit how many can be alive, and check that the position is a real number (std::isfinite).
- A Schematyc object is built after SpawnEntity returns: its components may not be there yet. Look for them again on the next frames, at most a few times.
