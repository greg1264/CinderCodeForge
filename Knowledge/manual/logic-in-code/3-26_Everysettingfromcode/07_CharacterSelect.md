# 3.26 Every setting from code: Character Select
tags: every, setting, from, code, logic-in-code, svfire, manual, cryengine
about: A character slot is Set and Got whole: get it, change its fields, Set it back.
status: reference (svfire manual v48)
---
### Character Select
A character slot is Set and Got whole: get it, change its fields, Set it back. Changing the slot being worn shows on the next Apply Character. **CCharacterSelectComponent** in **Components/CharacterSelect.h**.

```cpp
SCharacterSlot knight = pSelect->GetCharacterSlot(2);
knight.health = 150.0f;
knight.folderTo = "knight";
pSelect->SetCharacterSlot(2, knight);
pSelect->ApplyCharacterIndex(2);
```

| Setting | Set | Get |
| --- | --- | --- |
| Character 1 to 8 | `SetCharacterSlot(index,` `SCharacterSlot)` | `GetCharacterSlot(index)` |
| Start Character | `SetStartCharacter(text)` | `GetStartCharacter()` |
| Save Token | `SetSaveToken(text)` | `GetSaveToken()` |
| Load Saved At Start | `SetLoadSavedAtStart(bool)` | `GetLoadSavedAtStart()` |
