# 6.9 Logic, gates and signals: Sequentializer
tags: logic, gates, and, signals, node-reference, svfire, manual, cryengine
about: C++: CSequentializerComponent, in GameTokenSchematyc/GameTokenSchematyc.h.
status: reference (svfire manual v48)
---
### Sequentializer
**C++:** CSequentializerComponent, in GameTokenSchematyc/GameTokenSchematyc.h. Get it with GetComponent<CSequentializerComponent>() on the entity that has it.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Next Sequence** ['m', 'In: Output Count, Reverse'] ['m', 'Out: Step'] | Returns and emits the next one-based step; connect Step to a Switch node. |
|  |  |
| **Open Sequence** ['m', 'No pins'] | Allows Next Sequence to advance. |
|  |  |
| **Close Sequence** ['m', 'No pins'] | Blocks Next Sequence; blocked calls return zero. |
|  |  |
| **Reset Sequence** ['m', 'No pins'] | Makes the next forward step 1, or the next reverse step Output Count. |
|  |  |
| **Is Sequence Open** ['m', 'Out: Open'] | Returns whether this Sequentializer currently accepts inputs. |
|  |  |


| Signal and pins | When it is sent |
| --- | --- |
| **Sequence Step** ['m', 'Pins: Step'] | Sent when Sequentializer advances; Step is one-based and zero means blocked. |
