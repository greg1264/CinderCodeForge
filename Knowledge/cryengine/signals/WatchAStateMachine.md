# Know when a Schematyc state machine changes state
tags: state machine, state, statemachine, dump, iobjectdump, track, listener, current state
about: Read the current state of an entity's own graph with IObject::Dump.
status: from the user's own working code (Components/StateListener.cpp)
---
There is no event for it: look every frame and compare with the last one.

```cpp
struct SStateDump final : public Schematyc::IObjectDump
{
	using Schematyc::IObjectDump::operator();     // warning C4266 is an error in this build
	virtual void operator()(const SStateMachine& stateMachine) override
	{
		// stateMachine.szName, stateMachine.state.szName: either can be null
	}
};

SStateDump dump;
pObject->Dump(dump, Schematyc::EObjectDumpFlags::States);
```

- Copy the names into string: the pointers belong to the engine.
- The number of state machines changes when the graph is recompiled: start the list over.
- This project has it ready: the **State Listener** component (State Changed signal, Get Current State node, IStateListener for C++). "Track a state machine" = use or extend that one, don't build a new state machine.
