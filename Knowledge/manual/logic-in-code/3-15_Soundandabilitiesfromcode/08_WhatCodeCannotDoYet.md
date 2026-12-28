# 3.15 Sound and abilities from code: What code cannot do yet
tags: sound, and, abilities, from, code, logic-in-code, svfire, manual, cryengine
about: What code cannot do yet: Graph side, Changing an ability slot
status: reference (svfire manual v48)
---
### What code cannot do yet

| Graph side | In code |
| --- | --- |
| Sound Finished, Ability Used, Ability Ended, Not Enough Mana | These signals go to the entity's graph with ProcessSignal, so a C++ component never hears them. Poll instead: IsSoundPlaying, and the return value of UseAbility. |
| Changing an ability slot | The slots have no setters. Set them up in the Properties panel; code uses them by name. |
| Abilities nodes on a level with two Player Abilities | FindActive returns the first one found. svfire has one, the player's. |
