# 3.6 Sending signals from code
tags: sending, signals, from, code, logic-in-code, svfire, manual, cryengine
about: Tell an entity's graph that something happened.
status: reference (svfire manual v48)
---

# 3.6 Sending signals from code
Tell an entity's graph that something happened.

> **Quick start**
> 1. Make a struct with a ReflectType. Its members become the signal's pins.
> 2. Register it next to the component's nodes.
> 3. Get the entity's GetSchematycObject(). Check it is not null.
> 4. Call ProcessSignal with the struct.


> **Tip**
> Each signal by name carries one value of every type. Fill what you need, the rest arrive as defaults.


> **Common Mistake**
> An entity with no graph has no Schematyc object. Skipping the null check crashes.


### It works if…

**It works if…**
- The signal node fires in the entity's graph.

*Every setting and node is on the next pages: "3.6 Sending signals from code: in detail".*

## 3.6 Sending signals from code: in detail
A signal is a struct with a ReflectType, registered alongside the component's nodes. The members become its output pins:

```cpp
struct SInRangeEnteredSignal
{
    static void ReflectType(Schematyc::CTypeDesc<SInRangeEnteredSignal>& desc)
    {
        desc.SetGUID("{09382535-...}"_cry_guid);
        desc.SetLabel("Entered Range");
        desc.AddMember(&SInRangeEnteredSignal::targetEntity, 'enti', "Target",
                       "Target", "The target entity", ...);
        desc.AddMember(&SInRangeEnteredSignal::distance, 'dist', "Distance",
                       "Distance", "Metres to the target", 0.0f);
    }
    Schematyc::ExplicitEntityId targetEntity;
    float distance = 0.0f;
};
```
Sending it means handing it to the entity's Schematyc object. If the entity has no graph there is no object, so the null check is not optional:

```cpp
if (Schematyc::IObject* pObject = m_pEntity->GetSchematycObject())
{
    pObject->ProcessSignal(SInRangeEnteredSignal(targetId, distance), GetGUID());
}
```

### One signal per name
Signals by name (chapter 4.4) had to work the other way round, and the reason is the rule from the last chapter. A global node is called with no object, so a "listen for this name" node could never know which entity called it. The name therefore had to be part of the signal itself, which means one signal per name, 51 of them, each with its own fixed GUID. Picking the node picks the name, so there is nothing to set up and no compare node in the graph.
Send Signal By Name looks the typed Name up in that list, then hands the matching signal to every entity's Schematyc object. The sender GUID is empty, because no component sent it, and the receive nodes accept any sender.
Two details in NamedSignals.cpp are worth copying into anything similar:
• **A GUID list, not generated GUIDs.** The signal GUIDs are written out in a macro list,
SIGNAL_BY_NAME_LIST. A GUID a graph has saved can never change, so generating them at build time would break every graph the first time the order shifted. New names go on the end. • **A cap on one chain of sends.** Delivery is immediate, so a graph that answers a signal by sending the same one again would recurse forever. The code counts the sends in one chain, stops at 1000 and warns, rather than taking the engine down.
Each signal by name carries one value of every type: Type, Integer, Number, Text to Text 4, Entity, Bool and Vector. Fill in the ones the sender needs; the rest arrive as defaults. It costs nothing per signal and saves
inventing a new signal every time another value is needed.

### A signal from a component that can be renamed
Named Signal Receiver can be added several times and renamed. Each copy has its own Named Signal Received node, and the copy is told apart by the sender GUID: the send passes the receiver's own GetGUID(), not an empty one.

```cpp
pObject->ProcessSignal(signal, pReceiver->GetGUID());   // only that copy's node fires
```

