# 6.9 Logic, gates and signals
tags: logic, gates, and, signals, node-reference, svfire, manual, cryengine
about: Flow Graph-style logic: gates, Once, sequences, Any, Reverse Branch, delays and receivers.
status: reference (svfire manual v48)
---

# 6.9 Logic, gates and signals
Flow Graph-style logic: gates, Once, sequences, Any, Reverse Branch, delays and receivers.

> **Quick start**
> 1. Add the component to the entity whose graph needs it. Several of one kind are fine; rename each so its nodes read clearly.
> 2. Input nodes such as Trigger Once, Next Sequence or Any Input send the component's signal, which carries on in the graph.
> 3. In C++: GameTokenSchematyc/GameTokenSchematyc.h, except Logic Any and Reverse Branch (Components/LogicAny.h) and Named Signal Receiver (Components/NamedSignals.h).
> 4. In code, a plain bool or counter usually does the same job (chapter 3.7).


> **Tip**
> Sequentializer's Step goes straight into a Switch, one case per output.


> **Common Mistake**
> Expecting GetComponent to pick a renamed gate. With several on one entity it gives the first (chapter 3.7).


### It works if…

**It works if…**
- The signal fires in the graph each time the node runs.
- Code that calls the function sees the same value as the node's output.

*Every setting and node is on the next pages: "6.9 Logic, gates and signals: in detail".*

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


### FGLogic
**C++:** CFGLogicComponent, in GameTokenSchematyc/GameTokenSchematyc.h. Get it with GetComponent<CFGLogicComponent>() on the entity that has it.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **FGLogic Input** ['m', 'In: Bool, Float, String'] | On execution, emits FGLogic Out once with the exact Boolean, Float, and String values. |
|  |  |


| Signal and pins | When it is sent |
| --- | --- |
| **FGLogic Out** ['m', 'Pins: Bool, Float, String'] | Emitted once for each FGLogic Input execution and carries the exact typed values. |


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


