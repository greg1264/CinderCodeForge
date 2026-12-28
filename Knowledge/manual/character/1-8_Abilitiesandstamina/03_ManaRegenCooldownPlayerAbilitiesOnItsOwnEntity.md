# 1.8 Abilities and stamina: Mana regen cooldown, Player Abilities on its own entity
tags: abilities, and, stamina, character, svfire, manual, cryengine
about: By default mana starts refilling the moment it is spent.
status: reference (svfire manual v48)
---
### Mana regen cooldown
By default mana starts refilling the moment it is spent. **Mana Regen Cooldown** makes it wait first.

| Property | Meaning |
| --- | --- |
| Mana Regen | Mana refilled per second. Default 5. |
| Mana Regen Cooldown | Off: mana refills straight away. On: it waits Mana Regen Delay seconds after each ability use before refilling. |
| Mana Regen Delay | The wait in seconds. Only used while Mana Regen Cooldown is on. Default 2. |

Every use that costs mana restarts the wait, so casting again and again keeps mana from refilling until the player stops. Abilities with a Mana Cost of 0 leave it alone. Entering game mode clears the wait.

### Player Abilities on its own entity
In svfire, Player Abilities is not on the player. It has its own entity, **playerabilities**, placed in the level as **orb**, and it is held in the hand like a weapon. Picking orb in the weapons graph attaches it exactly as it attaches the sword or the pistol (chapter 1.7). The slots, mana and cooldowns work the same as before.
Being on another entity changes three things: where the spell finds its raycast, how the player's graphs read mana, and which graph hears the ability signals.
