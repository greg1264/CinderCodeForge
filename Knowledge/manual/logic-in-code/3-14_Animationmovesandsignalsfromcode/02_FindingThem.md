# 3.14 Animation, moves and signals from code: Finding them
tags: animation, moves, and, signals, from, code, logic-in-code, svfire, manual, cryengine
about: The components sit on the same entity, added in the editor like any other.
status: reference (svfire manual v48)
---
### Finding them
The components sit on the same entity, added in the editor like any other. Look them up once and keep the pointers:

```cpp
#include "Components/AnimationQueue.h"
#include "Components/MoveDirectionQueue.h"
```

```cpp
CAnimationQueueComponent*     m_pAnim  = nullptr;
CMoveDirectionQueueComponent* m_pMoves = nullptr;
```

```cpp
// on EEvent::GameplayStarted, not in Initialize
m_pAnim  = m_pEntity->GetComponent<CAnimationQueueComponent>();
m_pMoves = m_pEntity->GetComponent<CMoveDirectionQueueComponent>();
```
Look them up when the game starts rather than in Initialize: a component added in the editor may be created after yours, and GetComponent then returns nullptr. Check both pointers before use either way.
