# The dead AI stands up again
tags: dead, death, state, action, idle, brain, revive, state machine, stuck, death state
about: A state that only one thing may leave, checked in the place where actions change.
status: from the user's own working code (GameTokenSchematyc/GameTokenSchematyc.cpp)
---
The brain is switched off at death, clears its target, and "no target" asks for Idle. The body gets up.

```cpp
bool CActionComponent::RequestAuto(EAction action)      // asked for by brain, weapon, navigator
{
	if (m_action == EAction::Dead && action != EAction::Dead) return false;
	if (m_action == action) return true;
	if (m_timeInAction < m_minActionTime)
	{
		m_pending = action;                                 // too soon: the latest wish wins
		m_hasPending = true;
		return true;
	}
	Change(action);
	return true;
}

void CActionComponent::Set(EAction action) { m_hasPending = false; Change(action); }   // graph: always allowed
```

- Two doors: one for automatic requests with rules, one for the graph without. Respawning goes through the second.
- Entering Dead clears the pending request too, or it fires half a second later.
- The navigator, the weapon and the brain all ask the action component. None of them keeps an own idea of being dead.
