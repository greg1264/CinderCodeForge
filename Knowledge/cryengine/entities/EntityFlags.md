# Entity flags worth knowing
tags: flags, setflags, addflags, no save, client only, cast shadow, trigger areas, procedural, addflags
about: Which flag to set on spawned entities, and why AddFlags beats SetFlags.
status: names checked against the CRYENGINE 5.7 headers (IEntity.h, IEntityBasicTypes.h); written for this note, not run in a game
---
```cpp
pEntity->AddFlags(ENTITY_FLAG_CASTSHADOW);
pEntity->ClearFlags(ENTITY_FLAG_CASTSHADOW);
if (pEntity->CheckFlags(ENTITY_FLAG_NO_SAVE)) { }

SEntitySpawnParams params;
params.nFlags = ENTITY_FLAG_CLIENT_ONLY | ENTITY_FLAG_NO_SAVE;      // effects, shells, markers
```

| Flag | Use |
|---|---|
| ENTITY_FLAG_NO_SAVE | not in saved games |
| ENTITY_FLAG_CLIENT_ONLY | exists on this machine only |
| ENTITY_FLAG_TRIGGER_AREAS | sets off area events when it walks in |
| ENTITY_FLAG_CASTSHADOW | throws a shadow |
| ENTITY_FLAG_NO_PROXIMITY | not found by proximity queries |

- SetFlags replaces **all** flags, also the ones the engine set. Use AddFlags and ClearFlags.
- An area that never reacts to a spawned entity: ENTITY_FLAG_TRIGGER_AREAS is missing on it.
