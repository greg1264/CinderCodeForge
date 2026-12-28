# 6.9 Logic, gates and signals: Logic, gates and signals: in detail, Signal Gate
tags: logic, gates, and, signals, node-reference, svfire, manual, cryengine
about: One heading per component, with its C++ class and header.
status: reference (svfire manual v48)
---
## 6.9 Logic, gates and signals: in detail
One heading per component, with its C++ class and header. Get the component from the entity that has it, check it is not nullptr, then call the function under the node.

### Signal Gate
**C++:** CSignalGateComponent, in GameTokenSchematyc/GameTokenSchematyc.h. Get it with GetComponent<CSignalGateComponent>() on the entity that has it.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Signal Gate Input** ['m', 'In: Open'] | Sends Signal Gate Out with Open, true or false, each time it runs. |
|  |  |


| Signal and pins | When it is sent |
| --- | --- |
| **Signal Gate Out** ['m', 'Pins: Open'] | Relays the Open Boolean from each explicit Signal Gate Input call. |
