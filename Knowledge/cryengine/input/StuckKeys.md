# Keys that stay down after a menu
tags: stuck key, menu, held, release, action map, keeps driving, keeps walking, focus, clear input
about: A menu swallows the key release. Clear what is held when the controls are off.
status: from the user's own working code (Components/BoatDriver.cpp, Components/VehicleDriver.cpp)
---
```cpp
// A menu swallows the key releases while it is up, so anything held when it opened would stay held after it closes.
if (!m_driving || !IsActionMapEnabled(m_boatActionMap))
{
	ClearInput();
}
```

- Clear the held keys as well when driving stops, when game mode ends and when the entity is taken over.
- `SimpleUIMenu::IsBlockingInput()` says whether a menu is open.
- An open menu switches action maps off and puts back what it found when it closes, which can be from before driving started. Whoever drives sets both maps again on every frame that no menu is open.
- Mouse movement that comes in while a menu is open must be thrown away, or the view jumps when it closes.
