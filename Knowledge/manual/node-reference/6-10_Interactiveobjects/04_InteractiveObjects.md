# 6.10 Interactive objects: Interactive Objects
tags: interactive, objects, node-reference, svfire, manual, cryengine
about: C++: Nodes::InteractiveObjects, in Components/GlobalNodes.h.
status: reference (svfire manual v48)
---
### Interactive Objects
**C++:** Nodes::InteractiveObjects, in Components/GlobalNodes.h. A global node: pick it from the Interactive Objects group in any graph.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Remove Interactive Object** ['m', 'In: Entity'] ['m', 'Out: Removed'] | Picks up an interactive plant or brush. Entity is its stand-in from the raycast. Hides it, removes its physics and deletes the stand-in; it stays gone until game mode ends. Removed is false when Entity is not a stand-in. |
|  |  |
