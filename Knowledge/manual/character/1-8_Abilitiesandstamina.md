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

### Stamina
Stamina is a plain variable the graph raises and lowers, pushed into HUD slot 2 on the way out (chapter 2.4). Running drains it and standing still refills it, and the two directions are kept apart by a pair of **Signal Gate** components rather than by branching the same wire twice.
A **Signal Gate** takes an explicit true or false on its **Signal Gate Input** and relays it to a separate **Signal Gate** **Out** receiver. Giving each gate its own name on the entity, **stamgate** here, is what keeps the two halves of a graph like this readable.
Health works the other way round: it is changed from elsewhere, and arrives through a signal by name rather than a variable read. Section 4 covers that.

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

### Where a Raycast Spell finds its ray
The abilities entity has no Screen Raycast of its own. When a Raycast Spell is cast, the component looks for one in this order, and uses the first it finds:

| Looks on | In svfire |
| --- | --- |
| The abilities entity itself | Nothing there. |
| The entity it is attached to, then that entity's parent, and so on up | The player, while the orb is in his hand. |
| The entity with Local Player (chapter 1.1) | The player again. This is what makes a spell work even when the orb is not attached. |

The ray then ignores whatever that Screen Raycast ignores, so put the abilities entity's name in one of its Ignore names. mplayer has **@player**, **raycastpistol** and **orb** there; without orb, a spell can stop on the orb in the player's own hand.

### Reading mana from the player's graphs
Component nodes only work on the entity the component is on, so mplayer's graphs can no longer use Player Abilities' own Get Mana. The **Abilities** nodes do the same jobs from any graph. They act on the Player Abilities in the level, so no entity or signal needs to be wired in.

| Node (Abilities) | What it does |
| --- | --- |
| Get Mana / Get Max Mana | Current mana, and mana when full, for a HUD bar. |
| Set Mana | Sets mana, kept between 0 and Max Mana. New Mana is where it ended up. |
| Add Mana | Adds to mana, kept between 0 and Max Mana. A negative amount drains it, so a potion is Add Mana 25 and a trap is Add Mana -25. |
| Use Ability | Uses the named ability, still checking mana and cooldown. Used is false when it did not run. |
| Is Ability Active | True while the named Buff is running. For armor, feed it inverted into the Signal Gate in front of the health drop. |
| Get Ability Cooldown | Seconds Left until the named ability can be used again; 0 when ready. |
| Each one has the same pins as the component node of the same name. A graph that was built against the component can be switched to the global node and keep every wire. |  |
| A graph that still holds a component node for a Player Abilities that is no longer on the entity keeps working until something makes Schematyc rebuild it. Then that graph stops running altogether, with no error in the graph itself. In svfire that took debugui, charstats and inventory down with it, and the HUD with them. Replace those nodes with the Abilities nodes. |  |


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


