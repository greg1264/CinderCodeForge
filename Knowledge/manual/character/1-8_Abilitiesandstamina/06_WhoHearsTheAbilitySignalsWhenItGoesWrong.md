# 1.8 Abilities and stamina: Who hears the ability signals, When it goes wrong
tags: abilities, and, stamina, character, svfire, manual, cryengine
about: Ability Used, Ability Ended and Not Enough Mana are sent to the entity the component is on: the abilities entity's own graph, not the player's.
status: reference (svfire manual v48)
---
### Who hears the ability signals
**Ability Used**, **Ability Ended** and **Not Enough Mana** are sent to the entity the component is on: the abilities entity's own graph, not the player's. Going the other way, the player's graphs talk to it with signals by name (chapter 4.4). In svfire it listens on two:

| Signal | Sent by |
| --- | --- |
| Weapon Signal | mplayer's weapons graph. |
| Player Action Signal | mplayer's actionkeys graph. Mouse 1 sends it before the sword's delay gate, so weapons and abilities both answer the click. |


### When it goes wrong

| Problem | Fix |
| --- | --- |
| An Abilities node does nothing, and the console says no entity has a Player Abilities component | Place the abilities entity in the level. The nodes cannot make one. |
| A Raycast Spell does nothing, and the console asks for a Screen Raycast | Put Screen Raycast on the player, and Local Player too, so it is found even when the orb is not attached. |
| The spell hits the orb | Add the orb's name to Screen Raycast's Ignore names. |
| The ability keys do nothing while driving | That is intended: keys only work while Player Action Map (inputbindings) is on. Use Ability from a graph still works. |
