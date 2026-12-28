# Look around with the mouse
tags: mouse look, mouse x, mouse y, sensitivity, turn with mouse, yaw, invert, raw mouse, camera control
about: Add up the mouse distance and apply it once per frame, without the frame time.
status: from the user's own working code (GameTokenSchematyc/GameTokenSchematyc.cpp)
---
```cpp
bool CLookComponent::OnInputEvent(const SInputEvent& event)
{
	if (event.deviceType != eIDT_Mouse || (event.state & eIS_Changed) == 0) return false;
	if (event.keyId == eKI_MouseX) m_mouseX += event.value;
	if (event.keyId == eKI_MouseY) m_mouseY += event.value;
	return false;
}

void CLookComponent::UpdateLook()
{
	m_yawDegrees -= m_mouseX * m_sensitivity;                 // no frame time here!
	m_pitchDegrees = clamp_tpl(m_pitchDegrees - m_mouseY * m_sensitivity * (m_invertY ? -1.0f : 1.0f), -80.0f, 80.0f);
	m_mouseX = m_mouseY = 0.0f;
	m_pEntity->SetRotation(Quat::CreateRotationZ(DEG2RAD(m_yawDegrees)));
}
```

- The mouse sends a distance. Multiplying it by the frame time makes the look slower at high frame rates.
- Several events come in one frame. Use `+=`, not `=`, or movement is lost.
- Wrong direction: change the sign in one place, at the top.
- Take the start yaw from the entity when play begins, or the player turns north on the first move.
- Remove the listener again: cryengine/input/ListenToKeys.
