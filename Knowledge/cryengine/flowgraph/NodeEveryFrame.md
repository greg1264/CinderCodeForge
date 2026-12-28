# A node that runs every frame
tags: flow node update, setregularlyupdated, efe_update, every frame, tick, continuous, start stop
about: Switch the update on and off, and send outputs only when something changed.
status: from the user's own working code (Components/SimpleAudioFlowNodes.cpp)
---
```cpp
virtual void ProcessEvent(EFlowEvent event, SActivationInfo* pActInfo) override
{
	switch (event)
	{
	case eFE_Initialize:
		m_last = false;
		pActInfo->pGraph->SetRegularlyUpdated(pActInfo->myID, false);
		break;
	case eFE_Activate:
		if (IsPortActive(pActInfo, eIn_Start)) pActInfo->pGraph->SetRegularlyUpdated(pActInfo->myID, true);
		if (IsPortActive(pActInfo, eIn_Stop))  pActInfo->pGraph->SetRegularlyUpdated(pActInfo->myID, false);
		break;
	case eFE_Update:
		{
			const bool now = Check();
			if (now == m_last) break;
			m_last = now;
			ActivateOutput(pActInfo, now ? eOut_Started : eOut_Stopped, true);
		}
		break;
	default:
		break;
	}
}
```

- A node with members (`m_last`) must be `eNCT_Instanced`, or all copies in the level share them: cryengine/flowgraph/SingletonOrInstanced.
- eFE_Initialize also comes when the game is stopped. Switch the update off there and reset the members.
- An output sent every frame wakes everything behind it every frame. Send changes.
