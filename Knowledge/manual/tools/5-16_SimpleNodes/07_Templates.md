# 5.16 Simple Nodes: Templates
tags: simple, nodes, tools, svfire, manual, cryengine
about: Templates: Template, **Any**, **Any (data only)**, **Is Editor**, **Sequentializer**, **Gate**, **Once**
status: reference (svfire manual v48)
---
### Templates

| Template | What it makes |
| --- | --- |
| **Any** | <Type> Any: whichever In fires passes its Value on to Result, then Out fires (the most recent wins). Which = the number of that In. Inputs (properties panel) = how many. Value type String, Float, Int, Bool or Entity. |
| **Any (data only)** | No In / Out: Result = the Value that changed most recently. The same value sent again isn't noticed. |
| **Is Editor** | Is Editor (running in Sandbox) and In Game Mode (Ctrl+G), like Flow Graph's Game:Start InEditor / InGame. Nothing to wire in. |
| **Sequentializer** | My Sequentializer: each In fires the next Out and wraps after the last. Reset, Close / Open, Reverse; Outputs in the properties panel. |
| **Gate** | My Gate: In passes to Out only while open. Open / Close switch it; Start Closed begins closed. |
| **Once** | My Once: In passes the first time only. Reset lets one more through. |
| **Counter** | My Counter: every In adds 1 to Count and fires Out. Reset sets Count to 0. |
| **Route By Number** | In fires the Out whose number is Number; nothing when it is out of range. Outputs in the properties panel. |
