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
