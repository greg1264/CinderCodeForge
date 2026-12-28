# 6.9 Logic, gates and signals: Reverse Branch
tags: logic, gates, and, signals, node-reference, svfire, manual, cryengine
about: C++: CReverseBranchComponent, in Components/LogicAny.h.
status: reference (svfire manual v48)
---
### Reverse Branch
**C++:** CReverseBranchComponent, in Components/LogicAny.h. Get it with GetComponent<CReverseBranchComponent>() on the entity that has it.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **True In** ['m', 'No pins'] | Fires Reverse Branch Out now with Value true. |
|  |  |
| **False In** ['m', 'No pins'] | Fires Reverse Branch Out now with Value false. |
|  |  |
| **Get Last Value** ['m', 'Out: Value'] | True if True In fired most recently, false if False In did or neither has yet. |
|  |  |


| Signal and pins | When it is sent |
| --- | --- |
| **Reverse Branch Out** ['m', 'Pins: Value'] | Fires when True In or False In runs; Value is true for True In, false for False In. |
