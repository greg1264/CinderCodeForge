# 6.9 Logic, gates and signals: Once
tags: logic, gates, and, signals, node-reference, svfire, manual, cryengine
about: C++: COnceComponent, in GameTokenSchematyc/GameTokenSchematyc.h.
status: reference (svfire manual v48)
---
### Once
**C++:** COnceComponent, in GameTokenSchematyc/GameTokenSchematyc.h. Get it with GetComponent<COnceComponent>() on the entity that has it.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Trigger Once** ['m', 'Out: Passed'] | Returns true and emits Once Passed only on the first trigger after reset. |
|  |  |
| **Reset Once** ['m', 'No pins'] | Allows Trigger Once to pass one more time. |
|  |  |
| **Has Triggered** ['m', 'Out: Triggered'] | Returns the current persisted state of this once gate. |
|  |  |


| Signal and pins | When it is sent |
| --- | --- |
| **Once Passed** ['m', 'No pins'] | Sent only when Trigger Once is accepted. |
