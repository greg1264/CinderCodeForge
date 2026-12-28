# A node that works on an entity
tags: target entity, efln_target_entity, pactinfo pentity, assign entity, choose entity, flow node entity, null entity
about: Let the designer assign an entity to the node, and handle "none".
status: from the user's own working code (Components/SimpleAudioFlowNodes.cpp)
---
```cpp
// in GetConfiguration
config.nFlags |= EFLN_TARGET_ENTITY;
config.SetCategory(EFLN_APPROVED);

// in ProcessEvent
if (event == eFE_Activate && IsPortActive(pActInfo, eIn_Open))
{
	CDoorComponent* pDoor = pActInfo->pEntity != nullptr ? pActInfo->pEntity->GetComponent<CDoorComponent>() : nullptr;
	if (pDoor == nullptr)
	{
		CryWarning(VALIDATOR_MODULE_GAME, VALIDATOR_WARNING, "[MyGame:Door] entity '%s' has no Door component",
			pActInfo->pEntity != nullptr ? pActInfo->pEntity->GetName() : "<none>");
		return;
	}
	pDoor->Open();
}
```

- `pActInfo->pEntity` can be null in every single call: nobody assigned one, or it was removed. Check each time and don't keep the pointer.
- SetCategory after setting nFlags is fine: it only touches the category bits.
- When the entity changes the node gets eFE_SetEntityId. That is the place to move a listener from the old entity to the new one.
- Say in the warning which node and which entity. "null" in a log with 300 nodes helps nobody.
