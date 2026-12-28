# eNCT_Singleton or eNCT_Instanced
tags: singleton, instanced, clone, enct_singleton, enct_instanced, shared state, node members, all nodes same value
about: One object for all nodes of a kind, or one each, and what happens if you pick wrong.
status: names checked against the CRYENGINE 5.7 headers (IFlowBaseNode.h); written for this note, not run in a game
---
| | eNCT_Singleton | eNCT_Instanced |
|---|---|---|
| objects | one for all nodes of this type | one per node |
| members | **not allowed** | fine |
| Clone() | nothing to write | needed |

```cpp
class CFlowNode_Counter final : public CFlowBaseNode<eNCT_Instanced>
{
public:
	CFlowNode_Counter(SActivationInfo*) {}
	virtual IFlowNodePtr Clone(SActivationInfo* pActInfo) override { return new CFlowNode_Counter(pActInfo); }
	virtual void GetMemoryUsage(ICrySizer* s) const override { s->Add(*this); }

private:
	int m_count = 0;
};
```

- Two timers in one level that stop each other: a Singleton with a member. It works as long as the node is used once, so tests don't show it.
- Nodes that only read ports, do something and answer are Singletons. That saves memory with hundreds of nodes.
- Copying members in Clone isn't needed; every node starts fresh.
