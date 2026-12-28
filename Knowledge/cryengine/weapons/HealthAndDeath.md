# Health, damage and dying once
tags: health, damage, death, die, hp, hit points, heal, kill, destroyed, respawn, hurt
about: Take damage so that death happens exactly once and heals or resets come back clean.
status: from the user's own working code (Components/DestroyableMesh.cpp)
---
```cpp
void CHealthComponent::Damage(float amount, EntityId attackerId)
{
	if (m_health <= 0.0f || amount <= 0.0f) return;           // already dead: no second death
	m_health = std::max(0.0f, m_health - amount);
	Send(SDamagedSignal(amount, m_health, attackerId));
	if (m_health <= 0.0f) Send(SDiedSignal(attackerId));
}

void CHealthComponent::Heal(float amount)
{
	if (m_health <= 0.0f) return;                              // healing is not reviving
	m_health = std::min(m_maxHealth, m_health + std::max(0.0f, amount));
}

void CHealthComponent::ResetHealth() { m_health = std::max(0.0f, m_maxHealth); }
```

- Send() stands for ProcessSignal on the entity's Schematyc object, see cryengine/signals/SignalWithValues.
- The current health is a runtime member, not a property. A property would be saved into the level by Sandbox.
- Call ResetHealth() on Reset and on GameplayStarted, or the second play session starts dead.
- Two hits in one frame: the first line stops the second death signal, second explosion and second kill count.
- Don't remove the entity in Damage(). It is often called from a ray or collision that still uses it. Use a remove delay in the update.
