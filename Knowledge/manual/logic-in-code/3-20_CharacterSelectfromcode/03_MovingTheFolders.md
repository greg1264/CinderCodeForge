# 3.20 Character Select from code: Moving the folders
tags: character, select, from, code, logic-in-code, svfire, manual, cryengine
about: There are three ways, the same as in the graph (chapter 1.14).
status: reference (svfire manual v48)
---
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
