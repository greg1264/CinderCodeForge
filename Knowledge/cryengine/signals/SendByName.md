# Send a named signal to other graphs
tags: named signal, send signal by name, message, other entity, broadcast, inamedsignallistener, raycast, channel
about: Reach other entities' graphs and components by a name, without knowing them.
status: from the user's own working code (Components/NamedSignals.h, Components/Door.cpp)
---
Send from C++, every graph and component that listens for the name hears it:

```cpp
#include "NamedSignals.h"

SNamedSignalReceived payload;
payload.m_entity = static_cast<Schematyc::ExplicitEntityId>(hitEntityId);
payload.m_text2 = "E";
NamedSignals::SendSignalByName("raycast", payload);
```

Listen in a component:

```cpp
class CDoorComponent final : public IEntityComponent, public INamedSignalListener
{
	virtual void OnSignalByName(const char* szName, const SNamedSignalReceived& payload, EntityId target) override;
};

void CDoorComponent::Initialize() { NamedSignals::AddListener(this); }       // adding twice is ignored
void CDoorComponent::OnShutDown() { NamedSignals::RemoveListener(this); }    // and in the destructor
```

In OnSignalByName: check NamedSignals::NameInList(m_raycastName.c_str(), szName) first, then whether it is meant for this entity (target, or payload.m_entity, or a part of it).

This is how doors, kiosks and turrets hear the player's use key. A new thing to use should listen for "raycast" too, not read the keyboard itself.
