# 6.8 Doors, range and types: Entity Type
tags: doors, range, and, types, node-reference, svfire, manual, cryengine
about: C++: CEntityTypeComponent, in Components/EntityType.h.
status: reference (svfire manual v48)
---
### Entity Type
**C++:** CEntityTypeComponent, in Components/EntityType.h. Get it with GetComponent<CEntityTypeComponent>() on the entity that has it.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Has Type** ['m', 'In: Type'] ['m', 'Out: Has Type'] | True if this entity's Types has the name, or any of several separated by commas. |
|  |  |
| **Get Entity Types** ['m', 'Out: Types'] | This entity's Types, as typed. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Set Entity Types** ['m', 'In: Types'] | Changes this entity's Types, e.g. a wreck stops being a vehicle. Back to the Properties value when game mode ends. |
|  |  |
