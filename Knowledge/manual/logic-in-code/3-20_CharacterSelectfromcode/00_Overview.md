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
