# A flow graph node in C++
tags: flow graph node, flownode, cflowbasenode, getconfiguration, processevent, register_flow_node, custom node, fg
about: The smallest complete node: ports, configuration, activation, registration.
status: from the user's own working code (Components/SimpleAudioFlowNodes.cpp)
---
```cpp
#include "StdAfx.h"
#include <CryFlowGraph/IFlowBaseNode.h>

class CFlowNode_AddLimited final : public CFlowBaseNode<eNCT_Singleton>
{
	enum EInputs  { eIn_Add = 0, eIn_A, eIn_B, eIn_Max };
	enum EOutputs { eOut_Sum = 0 };

public:
	CFlowNode_AddLimited(SActivationInfo*) {}

	virtual void GetConfiguration(SFlowNodeConfig& config) override
	{
		static const SInputPortConfig inputs[] =
		{
			InputPortConfig_Void("Add", "Runs the node"),
			InputPortConfig<float>("A", 0.0f, "First number"),
			InputPortConfig<float>("B", 0.0f, "Second number"),
			InputPortConfig<float>("Max", 100.0f, "The sum is never above this"),
			{ 0 }
		};
		static const SOutputPortConfig outputs[] = { OutputPortConfig<float>("Sum", "A + B"), { 0 } };
		config.pInputPorts = inputs;
		config.pOutputPorts = outputs;
		config.sDescription = "Adds two numbers up to a limit";
		config.SetCategory(EFLN_APPROVED);
	}

	virtual void ProcessEvent(EFlowEvent event, SActivationInfo* pActInfo) override
	{
		if (event == eFE_Activate && IsPortActive(pActInfo, eIn_Add))
			ActivateOutput(pActInfo, eOut_Sum,
				std::min(GetPortFloat(pActInfo, eIn_Max), GetPortFloat(pActInfo, eIn_A) + GetPortFloat(pActInfo, eIn_B)));
	}

	virtual void GetMemoryUsage(ICrySizer* s) const override { s->Add(*this); }
};

REGISTER_FLOW_NODE("MyGame:AddLimited", CFlowNode_AddLimited)
```

- The order in the enums and in the port lists must be the same. A swapped line reads the wrong port without any error.
- Both lists end with `{ 0 }`. Without it the engine reads on into garbage.
- `eFE_Activate` comes for any changed port. Test the port that should run the node.
- It isn't in the editor's list: see cryengine/flowgraph/RegisterTheNodes.
