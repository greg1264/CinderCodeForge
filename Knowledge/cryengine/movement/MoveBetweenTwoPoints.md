# Move between two positions, and turn back halfway
tags: move, moving, slide, open, close, door, drawer, gate, reverse, halfway, interrupt, ease, smooth, lerp
about: The amount-and-target pattern: one number from 0 to 1 walks to its target, so it can be sent back at any moment.
status: from the user's own working code (Components/Door.cpp)
---
Keep **where it is** (m_amount, 0 to 1) apart from **where it goes** (m_target). Every frame the amount walks to the target. Sending it back halfway needs no extra code.

```cpp
void CDoorComponent::Move(float frameTime)
{
	if (m_amount == m_target) return;
	const float step = m_openTime > 0.0f ? frameTime / m_openTime : 1.0f;
	m_amount = m_target > m_amount ? std::min(m_target, m_amount + step) : std::max(m_target, m_amount - step);
	ApplyOpenAmount(m_amount);
	if (m_amount == m_target) Queue(m_target > 0.5f ? ESignal::Opened : ESignal::Closed);
}

void CDoorComponent::ApplyOpenAmount(float amount)
{
	const float t = amount * amount * (3.0f - 2.0f * amount);   // eased: starts and stops gently
	const Vec3 position = m_closedPos + m_closedRot * (m_slideOffset * t);
	m_pEntity->SetPosRotScale(position, m_closedRot, m_closedScale);
}
```

What goes wrong:
- "Am I there?" answered with the last place it **stood** (m_current == m_target) instead of where it **is**: called back while moving, it stops dead halfway.
- Adding to GetPos() every frame: errors add up. Work the position out from the start each time.
- No clamp with min / max: it overshoots and shakes round the target.
- Time 0 must not divide by zero.
