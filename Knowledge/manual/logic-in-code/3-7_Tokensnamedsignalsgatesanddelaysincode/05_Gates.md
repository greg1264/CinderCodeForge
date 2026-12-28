# 3.7 Tokens, named signals, gates and delays in code: Gates
tags: tokens, named, signals, gates, and, delays, code, logic-in-code, svfire, manual, cryengine
about: The whole component is this: That is worth reading twice, because it says what a gate is for.
status: reference (svfire manual v48)
---
### Gates
The whole component is this:

```cpp
void CSignalGateComponent::InputSignal(bool open)
{
    if (Schematyc::IObject* pObject = m_pEntity->GetSchematycObject())
    {
        // Always relay the current value, including false. The signal is sent
        // only because this function's execution input was explicitly fired.
        pObject->ProcessSignal(SSignalGateOutSignal(open), GetGUID());
    }
}
```
That is worth reading twice, because it says what a gate is for. It holds no state, it decides nothing, and it relays false as readily as true. Its entire job is to let one graph stop and another graph start, which is a problem code does not have: in C++ the two halves are just two functions, and the gate becomes a bool
member or a call. A component that reaches for a Signal Gate internally is almost always better off without one.
Gates and delays carry the Socket and Attach flags, so an entity can hold several and each can be renamed. That is what makes stamgate and mouse interupt readable in a graph, but the name is an editor-side label on the instance: GetComponent<CSignalGateComponent>() hands back the first one it finds, with no way to ask for a particular one. Another reason code should keep its own state rather than borrow the graph's gates.
