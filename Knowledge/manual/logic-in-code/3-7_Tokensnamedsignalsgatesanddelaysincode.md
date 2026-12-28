# 3.7 Tokens, named signals, gates and delays in code
tags: tokens, named, signals, gates, and, delays, code, logic-in-code, svfire, manual, cryengine
about: The code side of what graphs use most.
status: reference (svfire manual v48)
---

# 3.7 Tokens, named signals, gates and delays in code
The code side of what graphs use most.

> **Quick start**
> 1. Tokens: **gEnv->pGameFramework->GetIGameTokenSystem()**, then **FindToken** or **SetOrCreateToken**.
> 2. Watch a token: a listener, with a name check first in the callback.
> 3. Signals by name: one send function. Graphs receive them, C++ does not.
> 4. Gates and delays: in code, use a bool and a countdown instead.


> **Tip**
> A countdown in code is three lines: subtract frame time, check for zero, act. Player Abilities does its cooldowns this way.


> **Common Mistake**
> A token listener must UnregisterListener in the destructor. Otherwise the next token change crashes.


### It works if…

**It works if…**
- The token value changes in the graph too.

*Every setting and node is on the next pages: "3.7 Tokens, named signals, gates and delays in code: in detail".*

## 3.7 Tokens, named signals, gates and delays in code: in

## detail
The four things graphs lean on hardest all have a code side, and in two of the four cases the code side is simpler than the node.

### Game tokens
Tokens belong to the game framework, not to an entity, so no component is needed to reach them:

```cpp
IGameTokenSystem* GetGameTokenSystem()
{
    return (gEnv != nullptr && gEnv->pGameFramework != nullptr)
        ? gEnv->pGameFramework->GetIGameTokenSystem()
        : nullptr;
}
// read
int32 health = 0;
if (IGameToken* pToken = pSystem->FindToken("health"))
    pToken->GetValueAs(health);
// write
pSystem->SetOrCreateToken("health", TFlowInputData(health - 10));
```
TFlowInputData is the wrapper that lets one call write a token of any type, which is why the Set nodes are templated over it. GetValueAs converts, so the same token can be read as an int, a float, a bool or a string; that is how the Game Token Changed signal manages to carry all four.
One wrinkle worth keeping. SetOrCreateToken sends the change event for a token that already exists, but a token it has just created is silent. This project calls pToken->TriggerAsChanged(false) on the first write, so listeners behave the same whether the token was in the level's library or made on the spot.

### Watching a token change
Polling a token in Update works and is wasteful. The system has listeners:

```cpp
class CMyThing final : public IEntityComponent, public IGameTokenEventListener
{
    virtual void OnGameTokenEvent(EGameTokenEvent event, IGameToken* pToken) override
    {
        if (pToken == nullptr || stricmp(m_watched.c_str(), pToken->GetName()) != 0)
            return;
        const bool stillExists = event != EGAMETOKEN_EVENT_DELETE;
        // ...
    }
};
pSystem->RegisterListener(this);      // when the watched name is set
pSystem->UnregisterListener(this);    // in the destructor, without fail
```
The listener hears every token, so the first thing in the callback is a name comparison, done case-insensitively because token names in graphs are not typed consistently. Unregistering in the destructor is not optional: the system keeps raw pointers, and a component destroyed while still registered takes the next token change
down with it.

### Signals by name
The sender is one function, and its signature is the node you see in a graph:

```cpp
bool SendSignalByName(const Schematyc::CSharedString& name,
                      const Schematyc::CSharedString& type,
                      int32 integer, float number,
                      const Schematyc::CSharedString& text,
                      const Schematyc::CSharedString& text2,
                      const Schematyc::CSharedString& text3,
                      const Schematyc::CSharedString& text4,
                      const Schematyc::ExplicitEntityId& entity,
                      bool flag, const Vec3& vector);
```
Three pieces of its implementation are the interesting part, and all are patterns worth reusing:
• **The names are resolved first.** Name may list several, comma separated; case, spaces and underscores
are ignored. A name that is not in the list warns once and reaches only Any Signal By Name. • **Entity ids are collected before anything is delivered.** A graph reacting to the signal may spawn or remove entities, and that must not happen underneath the entity iterator. The loop gathers ids first, then re-looks-up each one and skips anything that has become garbage in the meantime. • **One chain of sends is counted.** Delivery is immediate, so a graph answering a signal by sending it again would recurse without end. Past 1000 the rest are dropped and a single warning names the last name, which is far easier to diagnose than a freeze.
The function sits in the NamedSignalsDetail namespace in NamedSignals.cpp with no declaration in a header. Chapter 3.14 shows the small header that lets a component call it.
Receiving is the asymmetric half. Signals by name are delivered into Schematyc objects with ProcessSignal, so a graph can receive one and a C++ component cannot. When both ends are code, call the other component directly, or publish a free function the way the menu publishes IsHUDSuppressed (chapter 3.11). Signals by name are for reaching graphs.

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

### Delays
Input Delay is a countdown with a signal at the end, and its public side is usable directly:

```cpp
bool  StartDelay(float seconds, bool restartIfRunning);
bool  CancelDelay();
bool  IsDelayRunning() const;
float GetRemainingDelay() const;
```
StartDelay returns false when a delay is already running and restartIfRunning is false, which is how a graph keeps a key press from restarting a cooldown it has already begun. Inside, it is the same three lines any component would write:

```cpp
m_remainingSeconds -= event.fParam[0];
if (m_remainingSeconds <= 0.0f)
{
    m_isRunning = false;
    EmitFinished();
}
```
So in code, write those three lines rather than adding a component. Player Abilities does exactly that for its cooldowns. The component earns its place when the countdown has to start in one graph and continue in another, which is the graph-shaped version of the same problem the gate solves.

