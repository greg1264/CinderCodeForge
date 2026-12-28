# Start and end of play: Begin() and End()
tags: reset, gameplaystarted, game mode, start, stop, launcher, sandbox, begin, end, placed position
about: Where a component starts when play begins and puts things back when it ends, in Sandbox and in the game .exe.
status: from the user's own working code (Components/Door.cpp, Components/SampleRotatorComponent.cpp), the entering Reset corrected
---
Sandbox sends **Reset** (nParam[0] 1 = entering game mode, 0 = leaving). The game .exe sends no Reset, only **GameplayStarted**. So Begin() is called from both, and does its work once.

```cpp
Cry::Entity::EventFlags CDoorComponent::GetEventMask() const
{
	return Cry::Entity::EEvent::Update | Cry::Entity::EEvent::Reset | Cry::Entity::EEvent::GameplayStarted;
}

void CDoorComponent::ProcessEvent(const SEntityEvent& event)
{
	if (event.event == Cry::Entity::EEvent::Reset)
	{
		if (event.nParam[0] == 1) Begin();   // does nothing when it already ran: a Start signal can come first
		else                      End();
		return;
	}
	if (event.event == Cry::Entity::EEvent::GameplayStarted) { Begin(); return; }
	if (event.event != Cry::Entity::EEvent::Update || !gEnv->IsGameOrSimulation()) return;
	Begin();
	Move(event.fParam[0]);   // frame time in seconds
}

void CDoorComponent::Begin()
{
	if (m_started) return;
	m_started = true;
	m_closedPos = m_pEntity->GetPos();
	m_closedRot = m_pEntity->GetRotation();
	m_closedScale = m_pEntity->GetScale();
}

void CDoorComponent::End()
{
	if (m_started) m_pEntity->SetPosRotScale(m_closedPos, m_closedRot, m_closedScale);
	m_started = false;
	m_tuning.Restore();   // settings a Set node changed
}
```

What goes wrong:
- Only handling Reset: the component never starts in the game .exe.
- `m_started = false; Begin();` on the entering Reset: the graph's Start may already have called a node (Go To Floor, Open). Its call is wiped, and the place it moved to in that one frame counts as "placed", so it drifts a little with every play. Only End() sets m_started to false.
- A node that starts something returns when m_started is false: a Start signal before the first update is lost. Call Begin() in the node instead.
- Reading the start position in Initialize(): Initialize also runs on every property edit.
- No End(): the moved entity stays moved and is saved into the level.
- Every per-play value (timers, targets, pending lists, "warned" flags) must be cleared in Begin() or End().
