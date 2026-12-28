# 6.9 Logic, gates and signals: Logic Any
tags: logic, gates, and, signals, node-reference, svfire, manual, cryengine
about: C++: CLogicAnyComponent, in Components/LogicAny.h.
status: reference (svfire manual v48)
---
### Logic Any
**C++:** CLogicAnyComponent, in Components/LogicAny.h. Get it with GetComponent<CLogicAnyComponent>() on the entity that has it.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Any Input** ['m', 'In: Index, Text, Number'] | Fires Any Out now with this Index, Text and Number; wire as many paths in as you like. |
|  |  |
| **Get Last Any** ['m', 'Out: Index, Text, Number'] | The most recent Any Input: its Index (0 when nothing has come in yet), Text and Number. |
|  |  |


| Signal and pins | When it is sent |
| --- | --- |
| **Any Out** ['m', 'Pins: Index, Text, Number'] | Fires whenever Any Input runs, with the Index, Text and Number it was given. |
