# 3.14 Animation, moves and signals from code: Reading the Animation Sets, What code cannot do yet
tags: animation, moves, and, signals, from, code, logic-in-code, svfire, manual, cryengine
about: An entity usually has several sets, and GetComponent only hands back the first, the same problem the gates have in chapter 3.7.
status: reference (svfire manual v48)
---
### Reading the Animation Sets
An entity usually has several sets, and GetComponent only hands back the first, the same problem the gates have in chapter 3.7. The set component keeps its own list instead:

```cpp
#include "Components/AnimationSet.h"
```

```cpp
std::vector<CAnimationSetComponent*> sets;
CAnimationSetComponent::GetSetsOnEntity(GetEntityId(), sets);
for (CAnimationSetComponent* pSet : sets)
{
    if (!pSet->AnswersTo("pistol"))
        continue;
    std::vector<std::string> files;          // one path per Animation Folder
    pSet->AutoFiles("idle", files);
    const SAnimationSetSlot* pSlot = pSet->FindSlot("idle");  // nullptr: no slot
}
```

### What code cannot do yet

| Graph side | In code |
| --- | --- |
| Action Started, Action Finished, Direction Changed | These signals go to the entity's graph with ProcessSignal, so a C++ component never hears them. Poll instead: IsActionPlaying() and GetCurrentDirection() each Update cost almost nothing. |
| Setting an Animation Set's Set Names or Group | Those two have no setters, so a set made in code would stay on its defaults for them. Add the sets in the editor; Folder has SetAnimationFolder now (chapter 3.20). |
| Send Signal By Name | Private to NamedSignals.cpp until it has a header (below). |
