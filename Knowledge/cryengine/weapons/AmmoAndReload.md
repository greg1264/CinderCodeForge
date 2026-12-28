# Magazine, spare clips and reload time
tags: ammo, reload, magazine, clip, bullets, empty, reload time, weapon, gun, spare
about: Ammo counting that can't go below zero or reload twice.
status: from the user's own working code (GameTokenSchematyc/GameTokenSchematyc.cpp)
---
A reload swaps the whole magazine. So there is one question only: is there a spare one? No partly filled magazines, nothing to clamp wrongly.

```cpp
bool CGunComponent::Reload()
{
	if (m_isReloading || m_ammoInClip >= m_clipSize || m_spareClips <= 0) return false;
	m_isReloading = true;
	m_reloadRemaining = std::max(0.0f, m_reloadTime);
	if (m_reloadRemaining <= 0.0f) FinishReload();
	return true;
}

void CGunComponent::FinishReload()
{
	--m_spareClips;
	m_ammoInClip = m_clipSize;
	m_isReloading = false;
}

void CGunComponent::Update(float frameTime)
{
	m_cooldown = std::max(0.0f, m_cooldown - frameTime);
	if (!m_isReloading) return;
	m_reloadRemaining -= frameTime;
	if (m_reloadRemaining <= 0.0f) FinishReload();
}
```

- Take the round when the shot leaves, not when it hits.
- Send "empty" once per trigger press, not every frame while the trigger is held.
- Values coming from a save or a graph are clamped: `std::max(0, std::min(ammo, m_clipSize))`.
