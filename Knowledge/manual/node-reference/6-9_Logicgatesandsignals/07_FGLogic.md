# 6.9 Logic, gates and signals: FGLogic
tags: logic, gates, and, signals, node-reference, svfire, manual, cryengine
about: C++: CFGLogicComponent, in GameTokenSchematyc/GameTokenSchematyc.h.
status: reference (svfire manual v48)
---
### FGLogic
**C++:** CFGLogicComponent, in GameTokenSchematyc/GameTokenSchematyc.h. Get it with GetComponent<CFGLogicComponent>() on the entity that has it.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **FGLogic Input** ['m', 'In: Bool, Float, String'] | On execution, emits FGLogic Out once with the exact Boolean, Float, and String values. |
|  |  |


| Signal and pins | When it is sent |
| --- | --- |
| **FGLogic Out** ['m', 'Pins: Bool, Float, String'] | Emitted once for each FGLogic Input execution and carries the exact typed values. |
