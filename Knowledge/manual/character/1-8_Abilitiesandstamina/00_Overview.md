# 1.8 Abilities and stamina
tags: abilities, and, stamina, character, svfire, manual, cryengine
about: Abilities on keys, with mana and cooldowns, and a stamina bar.
status: reference (svfire manual v48)
---
# 1.8 Abilities and stamina
Abilities on keys, with mana and cooldowns, and a stamina bar.

> **Quick start**
> 1. Put **Player Abilities** on its own entity (**orb**), attached like a weapon.
> 2. Fill a slot: **Name**, **Type** (Buff or Raycast Spell), **Key**, **Mana Cost**, **Cooldown**.
> 3. Spells need **Screen Raycast** on the player.
> 4. The player's graphs read mana with the global **Abilities** nodes: **Get Mana**, **Add Mana**...
> 5. Stamina: a variable, two **Signal Gates**, and **Set HUD Bar Value**.


> **Tip**
> Armor: feed **Is Ability Active**, inverted, into the Signal Gate in front of the health drop.


> **Common Mistake**
> Old **Player Abilities** component nodes left on mplayer, after the component moved, make that whole graph stop without an error. Switch them to the **Abilities** nodes.


### It works if…

**It works if…**
- Pressing the key uses the ability and mana drops.
- **Not Enough Mana** arrives when mana runs out.
- Mana refills on its own.

*Every setting and node is on the next pages: "1.8 Abilities and stamina: in detail".*
