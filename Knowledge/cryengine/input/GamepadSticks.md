# Gamepad sticks and the dead zone
tags: gamepad, stick, controller, thumbstick, dead zone, drift, analog, xi_thumb, camera drift
about: Read a stick as a held position, cut the dead zone, and scale the rest.
status: from the user's own working code (GameTokenSchematyc/GameTokenSchematyc.cpp)
---
```cpp
bool CLookComponent::OnInputEvent(const SInputEvent& event)
{
	if (event.deviceType == eIDT_Gamepad)
	{
		if (event.keyId == eKI_XI_ThumbRX) m_stickX = clamp_tpl(event.value, -1.0f, 1.0f);
		if (event.keyId == eKI_XI_ThumbRY) m_stickY = clamp_tpl(event.value, -1.0f, 1.0f);
	}
	return false;                                      // others want it too
}

float CLookComponent::DeadZone(float value) const
{
	const float size = fabsf(value);
	if (size <= m_deadZone) return 0.0f;
	const float scaled = (size - m_deadZone) / (1.0f - m_deadZone);      // starts at 0 again
	return value < 0.0f ? -scaled : scaled;
}

// in the update: a held stick is a speed
m_yaw -= DeadZone(m_stickX) * m_degreesPerSecond * frameTime;
```

- Stick events come only on a change. Keep the last value and use it every frame. The mouse is the opposite: its events are distances, add them up and clear them.
- Without the rescale the view jumps from 0 to 15 % speed at the edge of the dead zone.
- Slow drift while nobody touches it: the dead zone is too small, 0.15 to 0.2 is usual.
- Clear the values when input is taken away, or the view keeps turning.
