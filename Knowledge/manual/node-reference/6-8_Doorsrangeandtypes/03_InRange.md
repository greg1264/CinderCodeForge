# 6.8 Doors, range and types: In Range
tags: doors, range, and, types, node-reference, svfire, manual, cryengine
about: C++: CInRangeComponent, in Components/InRange.h.
status: reference (svfire manual v48)
---
### In Range
**C++:** CInRangeComponent, in Components/InRange.h. Get it with GetComponent<CInRangeComponent>() on the entity that has it.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Is In Range** ['m', 'Out: In Range'] | True if the target is within Range right now (and in sight, when Line Of Sight is ticked). |
|  |  |
| **Get Distance To Target** ['m', 'Out: Distance'] | Metres to the target right now; -1 when there is no such entity. |
|  |  |
| **Get Range Target** ['m', 'Out: Target'] | The entity Target Name finds right now. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Set Range** ['m', 'In: Range'] | Metres within which the target counts as in range. Back to the Properties value when game mode ends. |
|  |  |
| **Get Range** ['m', 'Out: Range'] | Current Range. |
|  |  |
| **Set Range Target** ['m', 'In: Target Name'] | Watch another entity, by name; @player means the Local Player. Back to the Properties value when game mode ends. |
|  |  |
| **Set Max Look Angle** ['m', 'In: Max Look Angle'] | Degrees the target must be looking within; 0 is off. Back to the Properties value when game mode ends. |
|  |  |
| **Get Max Look Angle** ['m', 'Out: Max Look Angle'] | Current Max Look Angle. |
|  |  |
| **Set In Range Enabled** ['m', 'In: Enabled'] | Off stops checks and signals. On starts fresh, so a target already in range fires Entered Range. |
|  |  |


| Signal and pins | When it is sent |
| --- | --- |
| **Entered Range** ['m', 'Pins: Target, Distance'] | The target came within Range (and into sight, when Line Of Sight is ticked). |
| **Left Range** ['m', 'Pins: Target, Distance'] | The target went out of Range, out of sight, or was removed. |
