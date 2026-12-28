# 3.15 Sound and abilities from code: Sound and abilities from code: in detail
tags: sound, and, abilities, from, code, logic-in-code, svfire, manual, cryengine
about: Simple Audio and Player Abilities from chapters 1.8 and 1.9 are C++ classes like the rest, and the functions behind their nodes are public.
status: reference (svfire manual v48)
---
## 3.15 Sound and abilities from code: in detail
Simple Audio and Player Abilities from chapters 1.8 and 1.9 are C++ classes like the rest, and the functions behind their nodes are public.

| Component | Header | Used for |
| --- | --- | --- |
| Simple Audio | Components/SimpleAudio.h | Playing named sounds from a sounds file. |
| Player Abilities | Components/PlayerAbilities.h | Mana, cooldowns, buffs and raycast spells. |
| miniaudio | ThirdParty/miniaudio/miniaudio.h | The sound library under Simple Audio. Nothing outside SimpleAudio.cpp calls it. |
