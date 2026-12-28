# Let other C++ code hear your events
tags: listener, interface, callback, observer, event, addlistener, removelistener, notify, c++
about: A small listener interface next to the graph signal, safe when a listener removes itself.
status: from the user's own working code (Components/ProximityTrigger.cpp, Components/StateListener.cpp)
---
```cpp
struct IStateListener
{
	virtual ~IStateListener() {}
	virtual void OnStateChanged(EntityId entity, const char* szMachine, const char* szState, const char* szOldState) = 0;
};

void AddListener(IStateListener* pListener)
{
	auto& listeners = Listeners();
	if (pListener != nullptr && std::find(listeners.begin(), listeners.end(), pListener) == listeners.end())
		listeners.push_back(pListener);
}

// Calling them: on a copy, a listener may add or remove listeners while it is being called
const std::vector<IStateListener*> listeners = Listeners();
for (IStateListener* pListener : listeners) { /* skip one that is no longer in Listeners() */ }
```

- Add in Initialize() (adding twice is ignored, Initialize runs again on every edit), remove in the destructor **and** in OnShutDown().
- The graph hears it first, then the C++ listeners, with the same values.
- The list itself: cryengine/lifecycle/SafeAtShutdown.
