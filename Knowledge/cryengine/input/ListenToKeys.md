# Read keys and the gamepad in a component
tags: input, key, keyboard, gamepad, controller, oninputevent, iinputeventlistener, eki, pressed, released, button
about: Note keys as they arrive and act on them in Update.
status: from the user's own working code (Components/Climb.cpp)
---
```cpp
class CClimberComponent final : public IEntityComponent, public IInputEventListener { ... };   // #include <CryInput/IInput.h>

if (!m_inputAttached && gEnv->pInput != nullptr) { gEnv->pInput->AddEventListener(this); m_inputAttached = true; }   // Initialize
if (m_inputAttached && gEnv != nullptr && gEnv->pInput != nullptr) gEnv->pInput->RemoveEventListener(this);          // destructor

bool CClimberComponent::OnInputEvent(const SInputEvent& event)
{
	if (event.deviceType != eIDT_Keyboard && event.deviceType != eIDT_Gamepad) return false;
	bool down;
	if (event.state == eIS_Pressed)       down = true;
	else if (event.state == eIS_Released) down = false;
	else return false;
	switch (event.keyId)
	{
	case eKI_W: case eKI_XI_ThumbLUp: m_keyW = down; break;
	case eKI_Space: case eKI_XI_A:    if (down) m_dropRequested = true; break;
	default: break;
	}
	return false;   // never eat the key: others still need it
}
```

- Only note it here, act in Update: this comes at another moment of the frame.
- A key that is held gives one Pressed, then other states: keep a bool until Released.
- Left stick directions arrive as buttons too (eKI_XI_ThumbLUp and so on).
- Fixed keys can't be rebound. For the player's own controls use the action map (Input component in the graph).
