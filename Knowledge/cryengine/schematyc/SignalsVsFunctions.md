# Signals vs Functions
tags: signal, signals, function, schematyc function, schematyc signal, outbound, inbound, send signal, env signal, env function
about: Functions are inbound (Schematyc calls your code). Signals are outbound (your code notifies the graph).
status: reference
---
**Rule of thumb:**

| Kind | Direction | When to use |
|------|-----------|-------------|
| **Function** | Graph → component | The graph wants to tell the component to do something (`DoSomething`). |
| **Signal** | Component → graph | The component wants to tell the graph that something happened (`OnHit`, `OnTimer`). |

**Function (inbound)**
```cpp
// inside the registration scope
componentScope.Register(SCHEMATYC_MAKE_ENV_FUNCTION(
    &CMyComponent::DoSomething, "{NEW-GUID}"_cry_guid, "DoSomething"));
```
Each function needs its **own** GUID. Never share a GUID between two functions.

**Signal (outbound)**
```cpp
// declare a signal struct with its own ReflectType + GUID
struct SMySignal
{
    static void ReflectType(Schematyc::CTypeDesc<SMySignal>& desc)
    {
        desc.SetGUID("{NEW-GUID}"_cry_guid);
        desc.SetLabel("On Something");
        // AddMember for any payload fields
    }
};

// register it
componentScope.Register(SCHEMATYC_MAKE_ENV_SIGNAL(SMySignal));

// send it from C++
if (Schematyc::IObject* pObject = m_pEntity->GetSchematycObject())
    pObject->ProcessSignal(SMySignal{ /* payload */ }, GetGUID());
```

**Common mistakes**
- Using a function when you need to notify the graph (use a signal).
- Using a signal when the graph should call into the component (use a function).
- Sharing a GUID between a signal struct and a function, or between two signals.
- Forgetting to register the signal with `SCHEMATYC_MAKE_ENV_SIGNAL`.

Confirm the exact `ProcessSignal` signature in your engine headers before relying on the example above.
