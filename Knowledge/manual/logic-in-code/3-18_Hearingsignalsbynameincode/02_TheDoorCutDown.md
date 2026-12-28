# 3.18 Hearing signals by name in code: The Door, cut down
tags: hearing, signals, name, code, logic-in-code, svfire, manual, cryengine
about: The Door, cut down (3.18 Hearing signals by name in code)
status: reference (svfire manual v48)
---
### The Door, cut down

```cpp
// Components/Door.h
class CDoorComponent final : public IEntityComponent, public INamedSignalListener
...
// Components/Door.cpp
void CDoorComponent::Initialize() { NamedSignals::AddListener(this); }
void CDoorComponent::OnShutDown() { NamedSignals::RemoveListener(this); }
CDoorComponent::~CDoorComponent() { NamedSignals::RemoveListener(this); }
```

```cpp
void CDoorComponent::OnSignalByName(const char* szName,
    const SNamedSignalReceived& payload, EntityId target)
{
    if (!m_listenToRaycast || !NamedSignals::NameInList(m_raycastName.c_str(), szName))
        return;
    // Aimed at this door: To Entity at it, or sent to everyone with it on Entity.
    const EntityId aimedAt = target != INVALID_ENTITYID
        ? target : static_cast<EntityId>(payload.m_entity);
    if (!IsPartOfThisDoor(aimedAt))
        return;
    ...                                   // Key, In Range: queued as Door Raycast
    if (m_autoToggle && keyMatches && inRange)
        ToggleDoor();
}
```
