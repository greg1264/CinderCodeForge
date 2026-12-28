# 6.9 Logic, gates and signals: SV Gate
tags: logic, gates, and, signals, node-reference, svfire, manual, cryengine
about: C++: CSVGateComponent, in GameTokenSchematyc/GameTokenSchematyc.h.
status: reference (svfire manual v48)
---
### SV Gate
**C++:** CSVGateComponent, in GameTokenSchematyc/GameTokenSchematyc.h. Get it with GetComponent<CSVGateComponent>() on the entity that has it.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **SV Gate Enter** ['m', 'In: Entity Id'] | Connect SensorVolume Entering; stores the entity and passes it only while the gate is open. |
|  |  |
| **SV Gate Leave** ['m', 'In: Entity Id'] | Connect SensorVolume Leaving so the gate stops remembering that entity. |
|  |  |
| **Open SV Gate** ['m', 'No pins'] | Opens this SV Gate and optionally passes entities already inside. |
|  |  |
| **Close SV Gate** ['m', 'No pins'] | Closes this SV Gate; Entering events are remembered but not passed. |
|  |  |
| **Toggle SV Gate** ['m', 'No pins'] | Toggles this SV Gate open or closed. |
|  |  |
| **Set SV Gate Open** ['m', 'In: Open'] | Sets this SV Gate to an explicit open or closed state. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Is SV Gate Open** ['m', 'Out: Open'] | Returns the current state of this SV Gate. |
|  |  |
| **Clear SV Gate** ['m', 'No pins'] | Forgets every entity currently remembered by this SV Gate. |
|  |  |
| **Get SV Gate Count** ['m', 'Out: Count'] | Returns how many SensorVolume entities this gate currently remembers. |
|  |  |


| Signal and pins | When it is sent |
| --- | --- |
| **SV Gate Passed** ['m', 'Pins: Entity Id'] | Sent when an entity entering a SensorVolume passes an open SV Gate. |
