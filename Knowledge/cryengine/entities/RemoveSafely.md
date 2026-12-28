# Remove an entity without breaking the level
tags: remove, delete, destroy, removeentity, hide, sandbox, placed, pickup, garbage, disappears, touched, coin
about: Spawned entities can be removed. A placed one must only be hidden while in Sandbox.
status: from the user's own working code (Components/DestroyableMesh.cpp)
---
In Sandbox, RemoveEntity on an entity that was **placed in the level** breaks it: it doesn't come back when game mode ends. Hide it there instead, and remove it for real in the game .exe.

```cpp
const bool placedInSandbox = gEnv->IsEditor() && (pEntity->GetFlags() & ENTITY_FLAG_NO_SAVE) == 0;
if (placedInSandbox)
{
	pEntity->EnablePhysics(false);
	pEntity->Hide(true);          // remember it: show it and switch its physics on when game mode ends
}
else
{
	gEnv->pEntitySystem->RemoveEntity(pEntity->GetId());
}
```

- In this project one call does all of that: the global node **Entities::Remove Entity** (Components/DestroyableMesh.cpp).
- RemoveEntity deletes at the end of the frame. Until then the entity still exists: check IsGarbage().
- Never remove your own entity in the middle of a hit, a signal or a loop over entities: set a flag and do it in Update.
- A character that goes in this frame: remove his weapon first, don't unbind it by hand (AttachmentManager.cpp 2667 assert).
