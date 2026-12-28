# 4.4 Signals by name: Who hears it, Timing
tags: signals, name, logic-in-schematyc, svfire, manual, cryengine
about: • Delivery is immediate, except to an entity whose graph is running right now: there it waits until that run ends.
status: reference (svfire manual v48)
---
### Who hears it

| Send node (Named Signals) | Who hears it | Type pin on the receiver |
| --- | --- | --- |
| Send Signal By Name | Every entity | The Type given |
| Send Signal By Name To Type | Entities whose Entity Type (chapter 4.13) matches Type | The Type given |
| Send Signal By Name To Entity | Target only, e.g. the Entity Id a raycast hit | Target's own Types |
| Every send node and every receiver carries the same values: Type, Integer, Number, Text, Text 2, Text 3, Text 4, Entity, Bool and Vector. Whatever the sender did not fill in arrives empty or 0. |  |  |


### Timing
• Delivery is immediate, except to an entity whose graph is running right now: there it waits until that run
ends. • A graph that answers a signal by sending the same one again would loop forever. One chain of sends is capped at 1000 and the rest are dropped with a console warning, so this shows up as a warning rather than a hang. • A receiver's pins only hold values in the run that signal started. Read from another signal's graph, they are empty; send the value along instead, in Text 2 for example (chapter 4.14).
