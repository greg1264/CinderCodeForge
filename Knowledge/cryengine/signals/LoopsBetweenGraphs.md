# Stop a graph that answers itself for ever
tags: loop, infinite, recursion, stack overflow, freeze, depth, feedback, signal chain
about: A node that fires a signal at once can be wired back into itself. Count the depth.
status: from the user's own working code (Components/LogicAny.cpp, Components/NamedSignals.cpp)
---
```cpp
int g_depth = 0;
constexpr int kMaxDepth = 32;
struct SDepth { SDepth() { ++g_depth; } ~SDepth() { --g_depth; } };

void CLogicAnyComponent::AnyInput(int32 index, const Schematyc::CSharedString& text, float number)
{
	if (g_depth >= kMaxDepth)
	{
		CryWarning(VALIDATOR_MODULE_GAME, VALIDATOR_WARNING, "[Logic Any] '%s': Any Out is feeding back into Any Input in a loop; stopped after %d", m_pEntity->GetName(), kMaxDepth);
		return;
	}
	if (Schematyc::IObject* pObject = m_pEntity->GetSchematycObject())
	{
		SDepth depth;
		pObject->ProcessSignal(SLogicAnyOutSignal(index, text, number), GetGUID());
	}
}
```

Only nodes that send **at once** need this. A queued signal (cryengine/signals/SendFromUpdate) loops once per frame: no freeze, but it still floods, so send only when something changed.
