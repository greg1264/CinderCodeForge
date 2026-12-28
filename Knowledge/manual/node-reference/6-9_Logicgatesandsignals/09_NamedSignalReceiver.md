# 6.9 Logic, gates and signals: Named Signal Receiver
tags: logic, gates, and, signals, node-reference, svfire, manual, cryengine
about: C++: CNamedSignalReceiverComponent, in Components/NamedSignals.h.
status: reference (svfire manual v48)
---
### Named Signal Receiver
**C++:** CNamedSignalReceiverComponent, in Components/NamedSignals.h. Get it with GetComponent<CNamedSignalReceiverComponent>() on the entity that has it.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Set Channel** ['m', 'In: Channel'] | Changes which channels this receiver listens on, e.g. empty to stop listening. Back to the Properties value when game mode ends. |
|  |  |
| **Get Channel** ['m', 'Out: Channel'] | The channels this receiver listens on. |
|  |  |


| Signal and pins | When it is sent |
| --- | --- |
| **Named Signal Received** ['m', 'Pins: Channel, Type, Integer, Number,'] ['m', 'Text, Text 2, Text 3, Text 4, Entity, Bool,'] ['m', 'Vector'] | Something was sent on one of this receiver's Channels. |
