# 6.1 Global nodes: Doors
tags: global, nodes, node-reference, svfire, manual, cryengine
about: C++: Nodes::Doors, in Components/GlobalNodes.h.
status: reference (svfire manual v48)
---
### Doors
**C++:** Nodes::Doors, in Components/GlobalNodes.h. Defined at the end of Components/Door.cpp.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Open Door** ['m', 'In: Door'] ['m', 'Out: Done'] | Opens the door Door is, or is a part of. Done is false when it is Locked or not a door. |
|  |  |
| **Close Door** ['m', 'In: Door'] ['m', 'Out: Done'] | Closes the door Door is, or is a part of. Done is false when it is Locked or not a door. |
|  |  |
| **Toggle Door** ['m', 'In: Door'] ['m', 'Out: Done'] | Opens or closes the door Door is, or is a part of. Done is false when it is Locked or not a door. |
|  |  |
| **Set Door Locked** ['m', 'In: Door, Locked'] ['m', 'Out: Found'] | Locks or unlocks the door Door is, or is a part of. Found is false when it is not a door. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Is Door Open** ['m', 'In: Door'] ['m', 'Out: Open'] | True when the door Door is, or is a part of, is open or opening. |
|  |  |
| **Is Door Locked** ['m', 'In: Door'] ['m', 'Out: Locked'] | True when the door Door is, or is a part of, is Locked. |
|  |  |
