# 6.1 Global nodes: Animations
tags: global, nodes, node-reference, svfire, manual, cryengine
about: C++: Nodes::Animations, in Components/GlobalNodes.h.
status: reference (svfire manual v48)
---
### Animations
**C++:** Nodes::Animations, in Components/GlobalNodes.h. Defined at the end of Components/AnimationSet.cpp.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Set Animation Folder** ['m', 'In: Entity, Set Name, Folder'] ['m', 'Out: Found'] | Sets the Animation Folder of the Animation Set(s) whose Set Names include Set Name, e.g. pistol. |
|  |  |
| **Set Character Folder** ['m', 'In: Entity, Character Folder'] ['m', 'Out: Found'] | One node per character: every Animation Set uses this folder plus the last part of its own folder. |
|  |  |
| **Get Animation Folder** ['m', 'In: Entity, Set Name'] ['m', 'Out: Found, Folder'] | The Animation Folder the Animation Set named Set Name is using now. Entity empty = the Local Player. |
|  |  |
