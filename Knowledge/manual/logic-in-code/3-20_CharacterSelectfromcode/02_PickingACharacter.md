# 3.20 Character Select from code: Picking a character
tags: character, select, from, code, logic-in-code, svfire, manual, cryengine
about: StepCharacter(1) and StepCharacter(-1) move to the next or previous filled slot.
status: reference (svfire manual v48)
---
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
