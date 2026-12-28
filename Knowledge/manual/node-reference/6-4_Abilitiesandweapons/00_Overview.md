# 6.4 Abilities and weapons
tags: abilities, and, weapons, node-reference, svfire, manual, cryengine
about: Player Abilities, weapons held by a character, projectiles and timed particles.
status: reference (svfire manual v48)
---
# 6.4 Abilities and weapons
Player Abilities, weapons held by a character, projectiles and timed particles.

> **Quick start**
> 1. Player Abilities is on its own entity (orb in svfire). From mplayer, use the Abilities group in 6.1, or Nodes::Abilities in code.
> 2. Weapons are entities too: Weapon Attachment binds one to a character joint, Basic Weapon or Advanced Weapon fires it.
> 3. In C++: "Components/PlayerAbilities.h" for Player Abilities, "GameTokenSchematyc/GameTokenSchematyc.h" for the weapons.
> 4. Get the component from the weapon entity, not from the player.


> **Tip**
> Set nodes for damage, fire interval, clip size and the like go back to the Properties values when game mode ends (chapter 3.16).


> **Common Mistake**
> Pulling the trigger on a weapon that is not attached. A weapon with Weapon Attachment fires only while it is held.


### It works if…

**It works if…**
- The shot, reload or ability happens from code exactly as from the node.
- Basic Weapon Fired, Ability Used and the rest still reach the graph.

*Every setting and node is on the next pages: "6.4 Abilities and weapons: in detail".*
