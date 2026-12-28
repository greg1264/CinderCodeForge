# The first action is never heard
tags: start action, idle, t-pose, first frame, signal lost, graph not listening, start delay, ai start
about: Hold back the first signal until the graph listens, about 0.3 seconds into the game.
status: from the user's own working code (GameTokenSchematyc/GameTokenSchematyc.cpp)
---
In the first frames of game mode the entity's Schematyc graph isn't listening yet. A signal sent then is lost: the character stays in a T-pose because "Idle" was never heard.

```cpp
if (event.event == ENTITY_EVENT_UPDATE && m_startPending && gEnv->IsGameOrSimulation())
{
	m_startTimer += event.fParam[0];
	if (m_startTimer >= 0.3f)
	{
		m_startPending = false;
		SendCurrentAction();
	}
}
```

- The IsGameOrSimulation check matters. Sandbox updates entities while editing and would use up the one start signal there.
- Whatever depends on it starts later still (the first search for enemies at 0.5 s), so Idle always comes first.
- Set `m_startPending = true` and `m_startTimer = 0` again on every Reset into game mode.
