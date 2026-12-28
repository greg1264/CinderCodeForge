# 6.9 Logic, gates and signals: Input Delay
tags: logic, gates, and, signals, node-reference, svfire, manual, cryengine
about: C++: CInputDelayComponent, in GameTokenSchematyc/GameTokenSchematyc.h.
status: reference (svfire manual v48)
---
### Input Delay
**C++:** CInputDelayComponent, in GameTokenSchematyc/GameTokenSchematyc.h. Get it with GetComponent<CInputDelayComponent>() on the entity that has it.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Start Delay** ['m', 'In: Seconds, Restart If Running'] ['m', 'Out: Started'] | Starts an input-driven delay; optionally restarts a delay already running. |
|  |  |
| **Cancel Delay** ['m', 'Out: Was Running'] | Cancels the pending delay and returns whether one was running. |
|  |  |
| **Is Delay Running** ['m', 'Out: Running'] | Returns true while this Input Delay is counting down. |
|  |  |
| **Get Remaining Delay** ['m', 'Out: Seconds Left'] | Returns the remaining delay in seconds. |
|  |  |


| Signal and pins | When it is sent |
| --- | --- |
| **Delay Finished** ['m', 'Pins: Seconds'] | Sent when an Input Delay component reaches zero. |
