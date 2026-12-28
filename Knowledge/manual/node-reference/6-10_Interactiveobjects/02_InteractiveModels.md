# 6.10 Interactive objects: Interactive Models
tags: interactive, objects, node-reference, svfire, manual, cryengine
about: C++: CInteractiveModelsComponent, in Components/EntityType.h.
status: reference (svfire manual v48)
---
### Interactive Models
**C++:** CInteractiveModelsComponent, in Components/EntityType.h. Get it with GetComponent<CInteractiveModelsComponent>() on the entity that has it.

| Property | What it does |
| --- | --- |
| Models 1 to 8 | Model file names, comma separated, without folder or .cgf, such as chest_small,chest_big. Not case sensitive. C++: m_models1 to m_models8. |
| Types 1 to 8 | The Types the stand-in for that slot's models gets, such as container. Empty skips the slot. C++: m_types1 to m_types8. |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **FindTypes** ['m', 'C++ only'] | Types of the first slot of this component that lists the model; false if none. |
|  |  |
| **TypesForModel** ['m', 'C++ only'] | The same, across every Interactive Models in the level. |
|  |  |
