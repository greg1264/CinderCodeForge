# 3.18 Hearing signals by name in code
tags: hearing, signals, name, code, logic-in-code, svfire, manual, cryengine
about: Let a C++ component answer Send Signal By Name with no graph, the way the Door hears the raycast.
status: reference (svfire manual v48)
---

# 3.18 Hearing signals by name in code
Let a C++ component answer Send Signal By Name with no graph, the way the Door hears the raycast.

> **Quick start**
> 1. **#include "NamedSignals.h"** and derive the component from **INamedSignalListener**.
> 2. In Initialize: **NamedSignals::AddListener(this)**.
> 3. In OnShutDown and the destructor: **NamedSignals::RemoveListener(this)**.
> 4. Write **OnSignalByName**: check the name with **NamedSignals::NameInList**, then whether it is meant for you.
> 5. To send one from code: **NamedSignals::SendSignalByName**.


> **Tip**
> Adding twice is ignored, so calling AddListener from Initialize is safe even though Initialize runs again whenever a property is edited.


> **Common Mistake**
> Sending a signal into your own graph from inside OnSignalByName. Queue it and send it in Update, as the Door does.


### It works if…

**It works if…**
- OnSignalByName runs when a graph sends the name.
- Removing the entity in game mode does not crash.

*Every setting and node is on the next pages: "3.18 Hearing signals by name in code: in detail".*

## 3.18 Hearing signals by name in code: in detail
Signals by name (chapter 4.4) are delivered with ProcessSignal, so they reach graphs only. A C++ component that wants to hear them registers a listener instead. Every Send Signal By Name, ... To Type and ... To Entity calls each listener once per name, after the graphs have had it.

| In NamedSignals.h | What it does |
| --- | --- |
| INamedSignalListener | Derive from it and write OnSignalByName(name, payload, target). |
| NamedSignals::AddListener / RemoveListener | Start and stop hearing. Adding twice is ignored. |
| NamedSignals::NameInList(list, name) | True when name is one of the comma-separated names in list. Case, spaces and underscores ignored, as the send nodes do. |
| NamedSignals::SendSignalByName(names, payload) | Send Signal By Name from code: graphs and listeners both hear it. |
| **payload** carries every value pin: m_type, m_integer, m_number, m_text to m_text4, m_entity, m_bool and m_vector. **target** is the To Entity target, or INVALID_ENTITYID when it went to everyone or to a Type. |  |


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

### Rules it keeps
• A broadcast reaches every listener, so check it is meant for you first: the target, or the Entity pin, as the
Door does. A hundred doors then cost a hundred quick checks per press. • Nothing goes into the component's own graph from inside the callback. Door Raycast, Door Opening and the rest are queued and sent in the next Update (chapter 3.12).
• Listeners added or removed during a send are safe: the list is copied first, and one removed along the way
is skipped. • Named Signal Receiver channels (Send Named Signal) are a different path and do not reach listeners.

### Sending: Raycast From Screen
Screen Raycast's **Raycast From Screen** node has a **Text 2** field. Filled in, the node sends the raycast itself through SendSignalByName, with the pins a graph used to fill by hand. Empty, it only casts. The name is the component's **Send Name** property, raycast by default.

| Pin on the raycast signal | Filled with |
| --- | --- |
| Type | The hit's Entity Types, or its nearest parent's (what Get Types Of Entity gives). |
| Text | The hit's name. |
| Text 2 | Whatever was wired into Text 2: the action, such as use or attack1. |
| Number | Distance to the hit. |
| Entity, Bool, Vector | The hit, Hit, and the hit position. A miss is sent too, with no Entity. |
| Text 2 was added as the node's last pin, under the same GUID, so graphs kept their wiring. After the build, the node loaded without trouble once Sandbox's metadata repair had run. |  |


