# Show the mouse cursor and take clicks
tags: mouse, cursor, hardware mouse, incrementcounter, show cursor, click, menu, ihardwaremouse, listener
about: Show the cursor for a menu, get the clicks, and give everything back.
status: from the user's own working code (GameTokenSchematyc/GameTokenSchematyc.cpp)
---
```cpp
#include <CryInput/IHardwareMouse.h>

void CMenuComponent::Attach()                    // : public IHardwareMouseEventListener
{
	if (m_attached || gEnv->pHardwareMouse == nullptr) return;
	gEnv->pHardwareMouse->AddListener(this);
	gEnv->pHardwareMouse->IncrementCounter();     // cursor on
	m_attached = true;
}

void CMenuComponent::Detach()
{
	if (!m_attached || gEnv->pHardwareMouse == nullptr) return;
	gEnv->pHardwareMouse->DecrementCounter();
	gEnv->pHardwareMouse->RemoveListener(this);
	m_attached = false;
}

float x = 0.0f, y = 0.0f;
gEnv->pHardwareMouse->GetHardwareMouseClientPosition(&x, &y);    // pixels inside the game window
```

- It is a counter, not a switch. One Increment too many and the cursor never goes away; the `m_attached` flag keeps them in pairs.
- Detach in OnShutDown, on Reset and when the menu hides. All three.
- The camera still turns with the mouse behind the menu: switch the player's action map off, see cryengine/input/ActionMapsOnOff.
- Don't remove the listener inside a click: cryengine/ui/ClicksFinishLater.
