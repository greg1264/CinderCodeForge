# The graph's Start can come before the entering Reset
tags: start signal, reset, order, spawn, removed instantly, first frame, entering game mode
about: Why something a Start signal just made disappears at once, and the rule that prevents it.
status: from the user's own working code (Components/EntitySpawner.cpp, Components/AISpawnZone.cpp, Components/TimedParticle.cpp)
---
Sandbox sends the entering Reset a moment after the first game update. A graph's Start signal may already have called your node by then. Clearing on that Reset removes what Start just spawned.

```cpp
if (event.event == Cry::Entity::EEvent::Reset)
{
	// Leaving game mode only.
	if (event.nParam[0] == 0)
	{
		RemoveSpawnedEntities();
		m_pending.clear();
	}
	return;
}
```

If you do have to clear on both, keep what was made in this very frame:

```cpp
copy.frameId = gEnv->nMainFrameID;                      // when it is made
if (keepThisFrame && copy.frameId == gEnv->nMainFrameID) continue;   // in the clean-up
```

Rule: spawned things, opened videos, started timers and enabled switches are cleaned up on **leaving**. Entering changes nothing that a node may already have set.
