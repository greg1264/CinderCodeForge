# 3.26 Every setting from code: Entity Type and Interactive Models
tags: every, setting, from, code, logic-in-code, svfire, manual, cryengine
about: Interactive Models takes the slot number, 1 to 8; a wrong number logs a warning and changes nothing.
status: reference (svfire manual v48)
---
### Entity Type and Interactive Models
Interactive Models takes the slot number, 1 to 8; a wrong number logs a warning and changes nothing. A change counts from the next raycast hit. **CEntityTypeComponent, CInteractiveModelsComponent** in **Components/EntityType.h**.

```cpp
pModels->SetSlotModels(1, "chest_small,chest_big");
pModels->SetSlotTypes(1, "container");
Schematyc::CSharedString types = pModels->GetSlotTypes(1);
```

| Setting | Set | Get |
| --- | --- | --- |
| Types | `SetTypes(text)` | `GetTypes()` |
| Models 1 to 8 | `SetSlotModels(slot, text)` | `GetSlotModels(slot)` |
| Types 1 to 8 | `SetSlotTypes(slot, text)` | `GetSlotTypes(slot)` |
