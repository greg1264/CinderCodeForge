# Switch the controls off while a menu is open
tags: action map, disable input, block input, menu input, enable action map, controls off, iactionmapmanager, inventory
about: Turn one action map off and bring back exactly the state it had.
status: from the user's own working code (GameTokenSchematyc/GameTokenSchematyc.cpp)
---
```cpp
#include <CryAction/IActionMapManager.h>

IActionMapManager* pManager = gEnv->pGameFramework->GetIActionMapManager();
IActionMap* pMap = pManager != nullptr ? pManager->GetActionMap("player") : nullptr;
if (pMap != nullptr && !m_blocked)
{
	m_wasEnabled = pMap->Enabled();
	pManager->EnableActionMap("player", false);
	m_blocked = true;
}

// give it back
if (m_blocked)
{
	if (m_wasEnabled) pManager->EnableActionMap("player", true);
	m_blocked = false;
}
```

- Remember what it was. If a cutscene had switched it off already, closing the menu must not switch it on.
- Give it back when the menu closes, on Reset and in OnShutDown.
- Keys held while the map goes off never send their release: the player runs on. See cryengine/input/StuckKeys.
- Components that listen to gEnv->pInput directly don't care about action maps. They have to ask Enabled() themselves.
- `GetActionMap` is null when the name is wrong or the XML wasn't loaded.
