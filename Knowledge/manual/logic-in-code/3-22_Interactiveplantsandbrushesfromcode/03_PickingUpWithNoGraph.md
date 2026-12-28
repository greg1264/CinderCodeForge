# 3.22 Interactive plants and brushes from code: Picking up with no graph
tags: interactive, plants, and, brushes, from, code, logic-in-code, svfire, manual, cryengine
about: A component can hear the raycast signal itself.
status: reference (svfire manual v48)
---
### Picking up with no graph
A component can hear the raycast signal itself. This one does what the interactivemodel graph does. Register it like any component (chapter 3.3).

```cpp
#include "Components/NamedSignals.h"
#include "Components/GlobalNodes.h"
```

```cpp
class CHerbPickupComponent final : public IEntityComponent, public INamedSignalListener
{
public:
    // GUID and label, as in chapter 3.3
    static void ReflectType(Schematyc::CTypeDesc<CHerbPickupComponent>& desc);
```

```cpp
    virtual ~CHerbPickupComponent() override { NamedSignals::RemoveListener(this); }
    virtual void Initialize() override { NamedSignals::AddListener(this); }
```

```cpp
    virtual void OnSignalByName(const char* szName, const SNamedSignalReceived& payload,
                                EntityId /*target*/) override
    {
        if (!NamedSignals::NameInList("raycast", szName) ||
            stricmp(payload.m_text2.c_str(), "use") != 0)
            return;
```

```cpp
        const EntityId hit = static_cast<EntityId>(payload.m_entity);
        // Check before Remove, which deletes the stand-in.
        if (Nodes::Types::IsEntityType(hit, "sorrel"))
        {
            Nodes::GameTokens::AddInt("healthpotions", 1);
            Nodes::InteractiveObjects::RemoveInteractiveObject(hit);
        }
    }
};
```
