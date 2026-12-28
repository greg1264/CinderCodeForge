# Sending signals to the Schematyc graph (with and without data)
tags: signal, signals, schematyc signal, processsignal, send signal, event to graph, scematyc_make_env_signal, schematyc_make_env_signal, getschematycobject, notify graph, callback to graph, signal with data
about: Let the graph react to things the component detects (Door Opened, Door Raycast with data).
status: built and working in svfire (Components/Door.h + Door.cpp (svfire, built and working), trimmed)
---
- A signal is a struct with a static ReflectType (own NEW GUID, a label). Members added with AddMember become output pins on the signal node.
- Register each signal in the component's scope: componentScope.Register(SCHEMATYC_MAKE_ENV_SIGNAL(SMySignal));
- Send it: m_pEntity->GetSchematycObject()->ProcessSignal(SMySignal(), GetGUID()); GetSchematycObject() is null when the entity has no Schematyc class: check it.
- Door queues signals and sends them in its update (FlushSignals): a graph reacting to a signal may call back into the component, so sending from the middle of your own logic can re-enter it.

```cpp
// .h
struct SDoorOpenedSignal
{
    static void ReflectType(Schematyc::CTypeDesc<SDoorOpenedSignal>& desc)
    {
        desc.SetGUID("{NEW-GUID}"_cry_guid);
        desc.SetLabel("Door Opened");
        desc.SetDescription("The door is fully open");
    }
};

struct SDoorRaycastSignal
{
    static void ReflectType(Schematyc::CTypeDesc<SDoorRaycastSignal>& desc)
    {
        desc.SetGUID("{NEW-GUID}"_cry_guid);
        desc.SetLabel("Door Raycast");
        desc.SetDescription("The player's raycast named this door, whatever the key or distance. With Auto Toggle off, decide here whether to Toggle Door");
        desc.AddMember(&SDoorRaycastSignal::m_key, 'key_', "Key", "Key", "Text 2 from the raycast: the key that was pressed", Schematyc::CSharedString());
        desc.AddMember(&SDoorRaycastSignal::m_keyMatches, 'kmat', "KeyMatches", "Key Matches", "The key is one of Keys, or Keys is empty", false);
        desc.AddMember(&SDoorRaycastSignal::m_inRange, 'inrg', "InRange", "In Range", "Range Target is within Use Range, or Use Range is 0", false);
        desc.AddMember(&SDoorRaycastSignal::m_distance, 'dist', "Distance", "Distance", "Metres from Range Target to the nearest point of the door; -1 when there is no Range Target", -1.0f);
    }

    Schematyc::CSharedString m_key;
    bool  m_keyMatches = false;
    bool  m_inRange = false;
    float m_distance = -1.0f;
};
```

```cpp
// .cpp: registration (inside Register, after SCHEMATYC_MAKE_ENV_COMPONENT)
    componentScope.Register(SCHEMATYC_MAKE_ENV_SIGNAL(SDoorRaycastSignal));
    componentScope.Register(SCHEMATYC_MAKE_ENV_SIGNAL(SDoorOpeningSignal));
    componentScope.Register(SCHEMATYC_MAKE_ENV_SIGNAL(SDoorOpenedSignal));

// .cpp: sending
void CDoorComponent::FlushSignals()
{
    if (m_pending.empty())
    {
        return;
    }
    Schematyc::IObject* pObject = m_pEntity->GetSchematycObject();
    // Swapped out first: a graph reacting may queue more for the next update.
    std::vector<SPending> signals;
    signals.swap(m_pending);
    if (pObject == nullptr)
    {
        return;
    }
    for (const SPending& pending : signals)
    {
        switch (pending.type)
        {
        case ESignal::Raycast:     pObject->ProcessSignal(pending.raycast, GetGUID()); break;
        case ESignal::Opening:     pObject->ProcessSignal(SDoorOpeningSignal(), GetGUID()); break;
        case ESignal::Opened:      pObject->ProcessSignal(SDoorOpenedSignal(), GetGUID()); break;
        case ESignal::Closing:     pObject->ProcessSignal(SDoorClosingSignal(), GetGUID()); break;
        case ESignal::Closed:      pObject->ProcessSignal(SDoorClosedSignal(), GetGUID()); break;
        case ESignal::LockedTried: pObject->ProcessSignal(SLockedDoorTriedSignal(), GetGUID()); break;
        }
    }
}
```
