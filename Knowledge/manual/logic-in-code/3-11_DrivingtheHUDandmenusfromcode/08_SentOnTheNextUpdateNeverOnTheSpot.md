# 3.11 Driving the HUD and menus from code: Sent on the next update, never on the spot
tags: driving, the, hud, and, menus, from, code, logic-in-code, svfire, manual, cryengine
about: The menu does not call ProcessSignal from where the click happens.
status: reference (svfire manual v48)
---
### Sent on the next update, never on the spot
The menu does not call ProcessSignal from where the click happens. A click arrives in an input callback, part way through the engine's input handling, and running a graph from there means a graph can close the menu, or delete the entity, underneath the code still walking its elements. So each signal is pushed onto a list and delivered from the component's Update:

```cpp
void CSimpleUIMenuComponent::FlushSignals()
{
    // Swapped out first: a graph reacting to one of these may queue more.
    std::vector<SPendingSignal> signals;
    signals.swap(m_pendingSignals);
```

```cpp
    Schematyc::IObject* pObject = m_pEntity->GetSchematycObject();
    if (pObject == nullptr)
        return;
```

```cpp
    for (const SPendingSignal& pending : signals)
    {
        // ... ProcessSignal(the matching struct, GetGUID());
    }
}
```
• The swap before the loop is the whole trick. A graph answering Menu Button Clicked by opening another
page queues a Page Changed signal while the loop runs, and appending to a vector being iterated is how that turns into a crash. • It is the same reasoning as the signals by name in chapter 3.6, and as the queue in the plane and vehicle components: never re-enter a graph from inside the thing it is running. • It also means the signal arrives one frame after the click. Nothing in a graph notices, but code timing against it should not expect the same frame.
A component of your own can send these too, once it holds a menu pointer: they are ordinary structs. Prefer the menu's own methods first, though, because they also keep the override lists in step.
