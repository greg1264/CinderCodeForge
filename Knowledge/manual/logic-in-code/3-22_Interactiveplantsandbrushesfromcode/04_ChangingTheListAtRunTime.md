# 3.22 Interactive plants and brushes from code: Changing the list at run time
tags: interactive, plants, and, brushes, from, code, logic-in-code, svfire, manual, cryengine
about: The slots are public members.
status: reference (svfire manual v48)
---
### Changing the list at run time
The slots are public members. A change counts for stand-ins made afterwards; ones already made keep their Types until game mode ends.

```cpp
auto* pModels = pEntity->GetComponent<CInteractiveModelsComponent>();
if (pModels != nullptr)
{
    pModels->m_models2 = "barrel_a,barrel_b";
    pModels->m_types2 = "container";
}
```

```cpp
Schematyc::CSharedString types;
if (InteractiveModels::TypesForModel("barrel_a", types))
    CryLogAlways("barrel_a is %s", types.c_str());   // container
```
