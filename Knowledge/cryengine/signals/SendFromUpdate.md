# Send signals from Update, never inside a node
tags: processsignal, signal, queue, pending, flush, re-entrant, crash, node call, graph, order
about: Queue a signal when something happens and send it on the next update, so a graph can't call back into the middle of your code.
status: from the user's own working code (Components/Door.cpp, Components/EntitySpawner.cpp)
---
A node runs **inside** the graph. If it sends a signal at once, the graph reacts while your function is still half done. Queue it:

```cpp
void CDoorComponent::Queue(ESignal type) { SPending p; p.type = type; m_pending.push_back(p); }

void CDoorComponent::FlushSignals()          // from Update
{
	if (m_pending.empty()) return;
	std::vector<SPending> signals;
	signals.swap(m_pending);                 // first: a graph that reacts may queue more for the next update
	Schematyc::IObject* pObject = m_pEntity->GetSchematycObject();
	if (pObject == nullptr) return;          // no graph on this entity
	for (const SPending& pending : signals)
	{
		switch (pending.type)
		{
		case ESignal::Opened: pObject->ProcessSignal(SDoorOpenedSignal(), GetGUID()); break;
		case ESignal::Closed: pObject->ProcessSignal(SDoorClosedSignal(), GetGUID()); break;
		}
	}
}
```

- GetSchematycObject() is null for an entity without a graph. That is normal: no warning.
- Clear m_pending when play starts and ends.
- A signal sent straight from your own Update code (not from a node, a hit or a listener) needs no queue.
