# 3.20 Character Select from code
tags: character, select, from, code, logic-in-code, svfire, manual, cryengine
about: Pick the player's character, and move the Animation Sets' folders, from C++.
status: reference (svfire manual v48)
---

# 3.20 Character Select from code
Pick the player's character, and move the Animation Sets' folders, from C++.

> **Quick start**
> 1. #include "Components/CharacterSelect.h".
> 2. On GameplayStarted, GetComponent<CCharacterSelectComponent>() on the player and keep the pointer.
> 3. ApplyCharacter("demon"). False means no slot has that Name and a Character File.
> 4. Folders: CAnimationSetComponent::SetCharacterFolder(id, "objects/Characters/demon"), or the slot's From / To in the Properties panel.
> 5. Read it back with GetCharacter: the slot index, 0 when none was chosen.


> **Tip**
> Character Changed goes to the graph only. In code, compare GetCharacter's index with the last one you saw.


> **Common Mistake**
> Calling ApplyCharacter or a folder setter every frame, from an Update. Each call writes the token or the folders again; call them when the choice changes.


### It works if…

**It works if…**
- ApplyCharacter returns true, and the body changes: at once, or a few frames later with a weapon in hand.
- After Esc, the Animated Mesh and every Animation Set show their Properties values.

*Every setting and node is on the next pages: "3.20 Character Select from code: in detail".*

## 3.20 Character Select from code: in detail
Character Select (chapter 1.14) is a C++ class like the rest, and the functions behind its nodes are public. A swap also reaches into three other components, through small public functions added for it.

| Header | What it has |
| --- | --- |
| Components/CharacterSelect.h | CCharacterSelectComponent: ApplyCharacter, ApplyCharacterIndex, StepCharacter, ApplySavedCharacter, GetCharacter, GetCharacterCount. SCharacterSlot and SCharacterChangedSignal. |
| Components/AnimationSet.h | Static SetCharacterFolder and SetFolderForSet, for all sets at once or one by name. Per set: SetAnimationFolder, GetAnimationFolder, and GetOwnAnimationFolder, the Properties value. |
| Components/AnimationQueue.h | CharacterChanged: drops what the old body was playing and replays the movement on the new one. |
| GameTokenSchematyc/GameTokenSchematyc.h | Weapon Attachment: ReleaseForCharacterSwap and AttachAfterCharacterSwap. |
| CharacterSelect.cpp is built on its own, under NoUberFile in CMakeLists.txt, like PlayerAbilities.cpp: it includes the whole GameTokenSchematyc.h for Weapon Attachment. |  |


### Picking a character

```cpp
#include "Components/CharacterSelect.h"
```

```cpp
CCharacterSelectComponent* m_pSelect = nullptr;
```

```cpp
// on EEvent::GameplayStarted, as in chapter 3.14
m_pSelect = m_pEntity->GetComponent<CCharacterSelectComponent>();
```

```cpp
if (m_pSelect && !m_pSelect->ApplyCharacter("demon"))
    CryLog("no slot named demon");
```

```cpp
Schematyc::CSharedString name;
float health, mana, stamina;
const int32 index = m_pSelect->GetCharacter(name, health, mana, stamina);  // 0: none
```
StepCharacter(1) and StepCharacter(-1) move to the next or previous filled slot. The node outputs are the return values: Found is ApplyCharacter's bool, Index is what StepCharacter and GetCharacter return, and GetCharacter's other outputs come back through the references.
From another entity, find the player first. Local Player (chapter 1.1) knows who it is:

```cpp
#include "Components/LocalPlayer.h"
```

```cpp
IEntity* pPlayer = gEnv->pEntitySystem->GetEntity(
    CLocalPlayerComponent::GetLocalPlayerId());
if (pPlayer)
    if (auto* pSelect = pPlayer->GetComponent<CCharacterSelectComponent>())
        pSelect->ApplyCharacter("demon");
```

### Moving the folders
There are three ways, the same as in the graph (chapter 1.14). **From / To** on the slot needs no code: type From elvin, To demon in the Properties panel and every swap to demon moves all the sets. The slots have no setters, so code cannot change From / To; it moves the folders itself instead.

```cpp
#include "Components/AnimationSet.h"
```

```cpp
// One call per character: every set keeps the last part of its own folder,
// so objects/Characters/elvin/pistol becomes objects/Characters/demon/pistol.
CAnimationSetComponent::SetCharacterFolder(GetEntityId(), "objects/Characters/demon");
```

```cpp
// Or one set, found by its Set Names (pistol, not the character):
CAnimationSetComponent::SetFolderForSet(GetEntityId(), "pistol",
    "objects/Characters/demon/pistol");
```

```cpp
// Or a set you already hold:
pSet->SetAnimationFolder(Schematyc::CSharedString("objects/Characters/demon/pistol"));
```

| Call | What it does |
| --- | --- |
| SetCharacterFolder(entity, folder) | Static. Every Animation Set on the entity, as the Animations::Set Character Folder node. INVALID_ENTITYID: the Local Player. False when it has no sets. |
| SetFolderForSet(entity, set, folder) | Static. The sets whose Set Names include set, as Animations::Set Animation Folder. False, with one console warning, when no set has that name. |
| SetAnimationFolder(folder) | One set. Keeps the Properties value the first time, then sets the folder. Esc puts the Properties value back, the way a text property does in chapter 3.16. |
| GetAnimationFolder() | The folder in use now. |
| GetOwnAnimationFolder() | The Properties value, whatever is in use. SetCharacterFolder and From / To both build on it, so calling them again never stacks. |
| When to call them: once, when the character changes. With the slot's From / To empty, Character Select does not touch the folders, so it does not matter that the swap may finish a few frames after ApplyCharacter when a weapon is in hand. A slot with From / To applies them at the end of the swap and wins over anything set before it. |  |


### A swap, frame by frame

| When | What happens |
| --- | --- |
| Apply | Save Token is written. Every weapon whose Weapon Attachment names this entity as its owner is hidden and gets ReleaseForCharacterSwap: unbound with no Weapon Detached, and its own Auto Attach held off for 3 seconds. No weapon in hand: the swap is now. |
| The next frames | Character Select waits until the engine has really unbound them from the old body: none of each weapon's SchematycWeapon_<id> attachments still holds an object, at most 1 second. A body removed with an unbind still queued trips AttachmentManager.cpp line 2667. |
| The swap | Animated Mesh: SetCharacterFile, SetDefaultAnimationName, LoadFromDisk, ResetObject, the calls editing File in the Properties panel makes. Then the slot's Material, or none. Then the From / To folders (none when both are empty), then AnimationQueue::CharacterChanged. The mesh keeps its entity slot, so everything that finds the character finds the new one. |
| 0.3 s later | AttachAfterCharacterSwap on the same joint, with no Weapon Attached. Retried every 0.25 seconds, up to 8 times. The weapons are shown again. |
| Next Update | Character Changed goes to the graph. |


### Rules it keeps
• Nothing goes into the graph from inside a node: Character Changed is sent from the next Update (chapter
3.12). • Esc (Reset with nParam[0] == 0): the Animated Mesh gets its own File and Default Animation back and reloads, unless an unbind is still queued, and each Animation Set restores its own folder.

