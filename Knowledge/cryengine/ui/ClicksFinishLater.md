# Crash when a menu button closes the menu
tags: crash, listener, callback, remove listener, iteration, button click, mouse up, signal in callback, invalidate
about: Remember the click in the callback and do the work in the next update.
status: from the user's own working code (GameTokenSchematyc/GameTokenSchematyc.cpp)
---
The engine walks through its list of listeners and calls each one. A listener that removes itself in there (because "Close" closes the menu) breaks the list under the engine's feet.

```cpp
void CMenuComponent::OnHardwareMouseEvent(int x, int y, EHARDWAREMOUSEEVENT event, int wheelDelta)
{
	if (event == HARDWAREMOUSEEVENT_LBUTTONDOWN)    m_pressed = ButtonAt(x, y);
	else if (event == HARDWAREMOUSEEVENT_LBUTTONUP)
	{
		if (m_pressed != 0 && m_pressed == ButtonAt(x, y)) m_clickPending = m_pressed;   // only remember
		m_pressed = 0;
	}
}

// in ENTITY_EVENT_UPDATE
if (m_clickPending != 0)
{
	const int button = m_clickPending;
	m_clickPending = 0;                 // first clear, then act: acting may close and reopen
	OnClicked(button);
}
```

- The same goes for input listeners, system events, your own listener lists: never add or remove while they are being called.
- For your own lists, loop over a copy and check that the listener is still in the real list before you call it.
- Press and release must be on the same button. That is how a user takes a click back.
