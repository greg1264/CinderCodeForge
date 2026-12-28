# 3.16 Set nodes that undo themselves
tags: set, nodes, that, undo, themselves, logic-in-code, svfire, manual, cryengine
about: A Set node that changes a property during play and puts it back when game mode ends.
status: reference (svfire manual v48)
---

# 3.16 Set nodes that undo themselves
A Set node that changes a property during play and puts it back when game mode ends.

> **Quick start**
> 1. **#include "TuningRestore.h"** and give the component a **CTuningRestore m_tuning**.
> 2. In the Set function, call **m_tuning.Remember(m_value)** before changing the value.
> 3. Add **Reset** to GetEventMask.
> 4. In ProcessEvent: Reset with **nParam[0] == 0** calls **m_tuning.Restore()**.
> 5. A text property keeps its own copy instead, as Entity Type does with Types.


> **Tip**
> Remember keeps only the first value it sees, so what comes back is the Properties value, however many Sets ran.


> **Common Mistake**
> Using it for a value that must stay changed between sessions, like a saved option. Save that in a persistent game token instead (chapter 4.2).


### It works if…

**It works if…**
- A Set node changes the value in game mode.
- After Esc, the Properties panel shows the original value.

*Every setting and node is on the next pages: "3.16 Set nodes that undo themselves: in detail".*

## 3.16 Set nodes that undo themselves: in detail
Without this, a value changed in game mode is still there afterwards: it shows in the Properties panel and can be saved into the level. Every Tier 1 Set node in svfire (chapter 4.12) works this way.

```cpp
// Components/InRange.h
void SetRange(float range)
{
    m_tuning.Remember(m_range);            // first call keeps the Properties value
    m_range = std::max(0.0f, range);
}
...
CTuningRestore m_tuning;
```

```cpp
// Components/InRange.cpp
Cry::Entity::EventFlags CInRangeComponent::GetEventMask() const
{
    return Cry::Entity::EEvent::Update | Cry::Entity::EEvent::Reset;
}
```

```cpp
void CInRangeComponent::ProcessEvent(const SEntityEvent& event)
{
    if (event.event == Cry::Entity::EEvent::Reset && event.nParam[0] == 0)
    {
        m_tuning.Restore();   // leaving game mode
    }
    ...
}
```

### What it can hold
Only plain values: float, int, bool and enums, up to 16 bytes. Text (Schematyc::CSharedString) is not plain, so a text property keeps its own copy instead, as Entity Type does with Types:

```cpp
void CEntityTypeComponent::SetTypes(const Schematyc::CSharedString& types)
{
    if (!m_typesChanged) { m_authoredTypes = m_types; m_typesChanged = true; }
    m_types = types;
}
// ProcessEvent, Reset with nParam[0] == 0:
//     m_types = m_authoredTypes; m_typesChanged = false;
```
A Set node for a value that has to stay changed between play sessions (a saved option, say) should not use this. Save that value with a persistent game token instead (chapter 4.2).

