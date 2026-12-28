# 6.3 Animation: Animation Set
tags: animation, node-reference, svfire, manual, cryengine
about: C++: CAnimationSetComponent, in Components/AnimationSet.h.
status: reference (svfire manual v48)
---
### Animation Set
**C++:** CAnimationSetComponent, in Components/AnimationSet.h. Get it with GetComponent<CAnimationSetComponent>() on the entity that has it.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Set Animation Folder** ['m', 'In: Folder'] | Where this set finds its clips by name, e.g. objects/Characters/demon/pistol (a comma list works too). Leaving game mode puts the Properties value back. |
|  |  |
| **Get Animation Folder** ['m', 'Out: Folder'] | The Animation Folder this set is using now. |
|  |  |
