# Single, burst and automatic fire
tags: fire rate, cooldown, automatic, burst, semi, single shot, trigger, rounds per minute, hold
about: One trigger, three ways to fire, with the same rate at any frame rate.
status: from the user's own working code (GameTokenSchematyc/GameTokenSchematyc.cpp)
---
```cpp
void CGunComponent::TriggerPressed()
{
	if (m_triggerHeld) return;                 // key repeat and double signals
	m_triggerHeld = true;
	if (m_fireMode == EFireMode::Burst) m_burstRemaining = std::max(1, m_burstCount);
	TryFire();                                 // first shot at once, in every mode
}

void CGunComponent::TriggerReleased() { m_triggerHeld = false; }

void CGunComponent::UpdateFiring()             // every frame, after the cooldown went down
{
	const bool automatic = m_fireMode == EFireMode::Automatic && m_triggerHeld;
	if (m_cooldown <= 0.0f && (automatic || m_burstRemaining > 0)) TryFire();
}
```

TryFire checks held, reloading, cooldown and ammo, then sets `m_cooldown = 60.0f / m_roundsPerMinute` and takes one off `m_burstRemaining`.

What goes wrong:
- An AI that holds the trigger of a single-shot gun fires one round and stops. Let it press and release in turns.
- A reload must set `m_burstRemaining = 0`, or the rest of the burst comes out after it.
- `60 / rpm` with an rpm of 0: clamp it with std::max(1.0f, rpm).
