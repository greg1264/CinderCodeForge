# Two things react to the same key
tags: input priority, consume, return true, listener order, swallow key, escape key, menu and game, getpriority, abort
about: Let the menu get the key first and keep it from the others.
status: names checked against the CRYENGINE 5.7 headers (IInput.h); written for this note, not run in a game
---
```cpp
class CMenuComponent final : public IEntityComponent, public IInputEventListener
{
	virtual int GetPriority() const override { return 100; }        // higher is asked earlier, default 0

	virtual bool OnInputEvent(const SInputEvent& event) override
	{
		if (!m_isOpen) return false;                                  // closed: everything passes
		if (event.keyId == eKI_Escape && event.state == eIS_Pressed)
			m_closePending = true;                                    // close in the update, not here
		return true;                                                  // nobody else gets it
	}
};
```

- `return true` stops the event for everybody after you. A listener that returns true by accident kills all controls.
- Let releases through (`event.state == eIS_Released` → return false), or keys stay stuck in the game behind the menu.
- Read the priority question from the other side as well: action maps are fed by a listener too.
- Escape in Sandbox leaves game mode, whatever you return.
