# 3.14 Animation, moves and signals from code
tags: animation, moves, and, signals, from, code, logic-in-code, svfire, manual, cryengine
about: Drive animation and the move queue from your own component.
status: reference (svfire manual v48)
---

# 3.14 Animation, moves and signals from code
Drive animation and the move queue from your own component.

> **Quick start**
> 1. Include **AnimationQueue.h** and **MoveDirectionQueue.h**.
> 2. On **GameplayStarted**, GetComponent both and keep the pointers.
> 3. Keys: **PressDirection** and **ReleaseDirection**.
> 4. Update: **PlayFromSet(GetCurrentDirection())**.
> 5. Weapon change: **UseAnimationSet("sword")**.


> **Tip**
> PlayFromSet is safe to call every frame. It leaves a clip alone while it is still playing.


> **Common Mistake**
> Looking components up in Initialize can return null: they may not exist yet. Wait for GameplayStarted.


### It works if…

**It works if…**
- The walk follows the key held, and attacks play once.

*Every setting and node is on the next pages: "3.14 Animation, moves and signals from code: in detail".*

## 3.14 Animation, moves and signals from code: in detail
The components added for the character in Section 1 are ordinary C++ classes, and the functions behind their nodes are public. A component written in code, like the one in chapter 3.9, can drive them directly instead of through a graph.

| Component | Header | Used for |
| --- | --- | --- |
| Animation Queue | Components/AnimationQueue.h | Playing clips: movement on layer 0, one-shots on the Action Layer, Animation Sets by name. |
| Animation Set | Components/AnimationSet.h | One weapon's clips. Set up in the Properties panel; code can set Folder. |
| Move Direction Queue | Components/MoveDirectionQueue.h | Which movement key is in charge. |
| Signals by name | none yet (below) | Reaching graphs on other entities. |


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

### Weapons, running and attacks

```cpp
if (!m_pAnim->UseAnimationSet("sword"))       // weapon changed
    CryLog("no Animation Set answers to sword");
```

```cpp
m_pAnim->SetRunning(m_runHeld);               // run clips and run speeds
```

```cpp
if (!m_pAnim->IsActionPlaying())              // ignore clicks mid-swing
    m_pAnim->PlayFromSet("attack1");          // One Shot Name: plays once
```
The node outputs are the return values. Found on Use Animation Set and Play From Set is the bool they return, and Is Action Playing is its own call.

### A clip without a set
Play Base Animation and Queue Action Animation take the same file path the animation picker gives:

```cpp
Schematyc::AnyLowLevelAnimationName clip;
clip.value = "objects/Characters/geeos/pistol/pistol_idle.caf";
```

```cpp
//                    file  looped  blend  speed   (0 = the defaults)
m_pAnim->PlayBaseAnimation(clip, true,   0.0f,  1.0f);
m_pAnim->QueueActionAnimation(clip,      0.0f,  1.0f);
m_pAnim->ClearActionQueue();
```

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


### Signals by name from code
The send function lives in the NamedSignalsDetail namespace in NamedSignals.cpp, with no header, as chapter 3.7 describes. A small header next to it is all a component needs:

```cpp
// Components/NamedSignalsAPI.h
#pragma once
#include <CrySchematyc/CoreAPI.h>
#include <CryMath/Cry_Math.h>
#include <CrySchematyc/MathTypes.h>        // ExplicitEntityId, as in the .cpp
#include <CrySchematyc/Utils/SharedString.h>
namespace NamedSignalsDetail
{
bool SendSignalByName(const Schematyc::CSharedString& name,
                      const Schematyc::CSharedString& type,
                      int32 integer, float number,
                      const Schematyc::CSharedString& text,
                      const Schematyc::CSharedString& text2,
                      const Schematyc::CSharedString& text3,
                      const Schematyc::CSharedString& text4,
                      const Schematyc::ExplicitEntityId& entity,
                      bool flag, const Vec3& vector);
}
```

```cpp
#include "Components/NamedSignalsAPI.h"
// a new character: name, class and two stats to whoever has Objective Signal
NamedSignalsDetail::SendSignalByName("objective", "", 0, 0.0f,
    "Rogan", "elvin", "120", "80",
    Schematyc::ExplicitEntityId(INVALID_ENTITYID), false, Vec3(ZERO));
```
Sending from code is the same as sending from a node: delivery is immediate, into graphs only, and a graph that answers by sending the same name again is cut off once one chain passes 1000 sends. Do not send from inside an input callback; note it there and send in Update (chapter 3.8).

