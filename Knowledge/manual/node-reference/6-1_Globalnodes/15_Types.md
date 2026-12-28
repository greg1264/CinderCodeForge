# 6.1 Global nodes: Types
tags: global, nodes, node-reference, svfire, manual, cryengine
about: C++: Nodes::Types, in Components/GlobalNodes.h.
status: reference (svfire manual v48)
---
### Types
**C++:** Nodes::Types, in Components/GlobalNodes.h. Defined at the end of Components/EntityType.cpp.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Is Entity Type** ['m', 'In: Entity, Type'] ['m', 'Out: Is Type'] | True if the entity, or one it is part of, has an Entity Type with this name (or any of several, comma separated). Feed it a raycast's Entity Id. |
|  |  |
| **Get Types Of Entity** ['m', 'In: Entity'] ['m', 'Out: Types'] | The entity's Types (or the nearest parent's); empty when it has no Entity Type. |
|  |  |
