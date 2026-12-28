# 3.20 Character Select from code: Character Select from code: in detail
tags: character, select, from, code, logic-in-code, svfire, manual, cryengine
about: Character Select (chapter 1.14) is a C++ class like the rest, and the functions behind its nodes are public.
status: reference (svfire manual v48)
---
## 3.20 Character Select from code: in detail
Character Select (chapter 1.14) is a C++ class like the rest, and the functions behind its nodes are public. A swap also reaches into three other components, through small public functions added for it.

| Header | What it has |
| --- | --- |
| Components/CharacterSelect.h | CCharacterSelectComponent: ApplyCharacter, ApplyCharacterIndex, StepCharacter, ApplySavedCharacter, GetCharacter, GetCharacterCount. SCharacterSlot and SCharacterChangedSignal. |
| Components/AnimationSet.h | Static SetCharacterFolder and SetFolderForSet, for all sets at once or one by name. Per set: SetAnimationFolder, GetAnimationFolder, and GetOwnAnimationFolder, the Properties value. |
| Components/AnimationQueue.h | CharacterChanged: drops what the old body was playing and replays the movement on the new one. |
| GameTokenSchematyc/GameTokenSchematyc.h | Weapon Attachment: ReleaseForCharacterSwap and AttachAfterCharacterSwap. |
| CharacterSelect.cpp is built on its own, under NoUberFile in CMakeLists.txt, like PlayerAbilities.cpp: it includes the whole GameTokenSchematyc.h for Weapon Attachment. |  |
