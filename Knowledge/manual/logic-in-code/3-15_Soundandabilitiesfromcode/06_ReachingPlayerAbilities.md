# 3.15 Sound and abilities from code: Reaching Player Abilities
tags: sound, and, abilities, from, code, logic-in-code, svfire, manual, cryengine
about: Player Abilities is on its own entity (chapter 1.8), so GetComponent on the player returns nullptr.
status: reference (svfire manual v48)
---
### Reaching Player Abilities
Player Abilities is on its own entity (chapter 1.8), so GetComponent on the player returns nullptr. Look it up by the entity's name instead, or let the component find itself the way the Abilities nodes do:

```cpp
#include "Components/PlayerAbilities.h"
```

```cpp
// by name: the abilities entity is called orb in svfire
CPlayerAbilitiesComponent* pAbilities = nullptr;
if (IEntity* pOrb = gEnv->pEntitySystem->FindEntityByName("orb"))
    pAbilities = pOrb->GetComponent<CPlayerAbilitiesComponent>();
```
Every Player Abilities adds itself to a list when it is created and removes itself when it is destroyed. FindActive, in the PlayerAbilitiesDetail namespace, returns the first live one, which is what every Abilities node calls. It is not static either, so it can be declared and used:

```cpp
namespace PlayerAbilitiesDetail { CPlayerAbilitiesComponent* FindActive(); }
```

```cpp
if (CPlayerAbilitiesComponent* p = PlayerAbilitiesDetail::FindActive())
{
    if (p->GetMana() < p->GetMaxMana() * 0.25f)
        p->AddMana(25.0f);                     // a potion; returns New Mana
    p->UseAbility("Armor");                    // false: no mana or cooling
    const bool shielded = p->IsAbilityActive("Armor");
    const float wait   = p->GetAbilityCooldown("Fireball");
}
```
FindActive warns once in the console when no entity has the component, and returns nullptr, so check the pointer every time.
