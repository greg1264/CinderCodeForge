# 3.14 Animation, moves and signals from code: Movement
tags: animation, moves, and, signals, from, code, logic-in-code, svfire, manual, cryengine
about: The key handling from chapter 3.9 feeds the Move Direction Queue with the same names the graph uses, and the Update plays whatever direction is in charge: Calli
status: reference (svfire manual v48)
---
### Movement
The key handling from chapter 3.9 feeds the Move Direction Queue with the same names the graph uses, and the Update plays whatever direction is in charge:

```cpp
// in the key callback: press sets, release clears
if (activationMode == eAAM_OnPress)
    m_pMoves->PressDirection("walkforward");
else if (activationMode == eAAM_OnRelease)
    m_pMoves->ReleaseDirection("walkforward");
```

```cpp
// in Update
m_pAnim->PlayFromSet(m_pMoves->GetCurrentDirection());
```
Calling Play From Set every frame is safe: it leaves a clip alone while it is still playing, exactly like Play Base Animation (chapter 1.6). GetCurrentDirection returns the newest held direction, or idle when nothing is held.
