# 5.16 Simple Nodes: Node types
tags: simple, nodes, tools, svfire, manual, cryengine
about: Node types: Type, **Action**, **Branch**, **Calculate**, **Timer**, **Flow**
status: reference (svfire manual v48)
---
### Node types

| Type | Pins and when it runs |
| --- | --- |
| **Action** | In runs the Logic, then Out fires. |
| **Branch** | In runs the Logic, then True or False fires. The Schematyc node gets an Is True output instead (a Schematyc function has one Out): wire it into Schematyc's Branch. |
| **Calculate** | Value only, no In / Out. Schematyc: runs whenever a node reading its outputs runs, like Get. Flow Graph: at start and whenever an input changes. |
| **Timer** | Flow Graph only: Start, Stop, Interval. Tick fires every Interval seconds (0 = every frame). |
| **Flow** | Schematyc only, needs 5.17. Any number of In and Out pins, repeated pins, settings in the properties panel, values remembered per entity, and Code you write. |
