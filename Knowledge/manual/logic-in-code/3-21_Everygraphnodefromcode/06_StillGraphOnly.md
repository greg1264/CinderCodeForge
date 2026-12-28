# 3.21 Every graph node from code: Still graph-only
tags: every, graph, node, from, code, logic-in-code, svfire, manual, cryengine
about: • Signals. A component's signals, such as Door Opened or Ability Used, go to its entity's graph with ProcessSignal, so C++ cannot hear them yet.
status: reference (svfire manual v48)
---
### Still graph-only
• Signals. A component's signals, such as Door Opened or Ability Used, go to its entity's graph with
ProcessSignal, so C++ cannot hear them yet. Poll the matching Is or Get function instead, as chapters 3.14 and 3.15 do. Signals by name are the exception: chapter 3.18. • Indexed Signals. IndexedSignals.cpp is no longer built, since named signals replaced it, so those nodes are in neither the graphs nor the header.
