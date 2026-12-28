# 1.8 Abilities and stamina: Abilities and stamina: in detail
tags: abilities, and, stamina, character, svfire, manual, cryengine
about: Player Abilities holds four slots.
status: reference (svfire manual v48)
---
## 1.8 Abilities and stamina: in detail
**Player Abilities** holds four slots. Each has a name, a key, a mana cost and a cooldown, and the component does the counting: press the key, or call **Use Ability** with the name, and it either runs or fails with **Not Enough** **Mana**.

| Field | Meaning |
| --- | --- |
| Name | What **Use Ability**, **Is Ability Active** and **Get Ability Cooldown** look it up by. It is sent with every signal too. |
| Type | **None** leaves the slot empty. **Buff** switches on for Duration. **Raycast Spell** casts through the Screen Raycast component. |
| Key | The key that uses it, for example 1, 2, q or mouse2. Leave it empty for graph-only abilities. |
| Mana Cost / Cooldown | Mana spent per use, and the seconds before it can be used again. |
| Duration | Buff only: how long it stays on. |
| Damage / Range | Raycast Spell only: damage sent to a hostile target, and the reach in metres. |
| Cast Effect / Cast Offset | Particle effect played at the player, and where in the player's own space it plays. |
| Hit Effect | Particle effect played where the spell lands. |

A Raycast Spell uses the Screen Raycast on its own entity, the entity it is attached to, or the Local Player (page 40). Damage only lands on the opposing Gameplay Team, and **Ability Used** reports whether the ray hit, what it hit, and whether the damage was accepted.
