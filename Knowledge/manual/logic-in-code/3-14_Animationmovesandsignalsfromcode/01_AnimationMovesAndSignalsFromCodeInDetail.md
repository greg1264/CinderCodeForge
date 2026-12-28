# 3.14 Animation, moves and signals from code: Animation, moves and signals from code: in detail
tags: animation, moves, and, signals, from, code, logic-in-code, svfire, manual, cryengine
about: The components added for the character in Section 1 are ordinary C++ classes, and the functions behind their nodes are public.
status: reference (svfire manual v48)
---
## 3.14 Animation, moves and signals from code: in detail
The components added for the character in Section 1 are ordinary C++ classes, and the functions behind their nodes are public. A component written in code, like the one in chapter 3.9, can drive them directly instead of through a graph.

| Component | Header | Used for |
| --- | --- | --- |
| Animation Queue | Components/AnimationQueue.h | Playing clips: movement on layer 0, one-shots on the Action Layer, Animation Sets by name. |
| Animation Set | Components/AnimationSet.h | One weapon's clips. Set up in the Properties panel; code can set Folder. |
| Move Direction Queue | Components/MoveDirectionQueue.h | Which movement key is in charge. |
| Signals by name | none yet (below) | Reaching graphs on other entities. |
