# 3.15 Sound and abilities from code
tags: sound, and, abilities, from, code, logic-in-code, svfire, manual, cryengine
about: Play sounds and use abilities from C++.
status: reference (svfire manual v48)
---
# 3.15 Sound and abilities from code
Play sounds and use abilities from C++.

> **Quick start**
> 1. Sound: GetComponent **CSimpleAudioComponent**, then **PlayNamedSound("shot")**.
> 2. Global sound calls: add the small **SimpleAudioAPI.h** header from this chapter.
> 3. Abilities live on their own entity: find it with **FindEntityByName("orb")**.
> 4. Or declare **PlayerAbilitiesDetail::FindActive()** and call that.
> 5. Then **UseAbility**, **GetMana**, **AddMana**...


> **Tip**
> The function is PlayNamedSound, not PlaySound: windows.h turns PlaySound into PlaySoundA.


> **Common Mistake**
> GetComponent for Player Abilities on the player returns null. It is on another entity now.


### It works if…

**It works if…**
- The sound plays from your code.
- Mana changes when your code calls AddMana.

*Every setting and node is on the next pages: "3.15 Sound and abilities from code: in detail".*
