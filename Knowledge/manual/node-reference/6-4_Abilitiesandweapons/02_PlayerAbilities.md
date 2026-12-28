# 6.4 Abilities and weapons: Player Abilities
tags: abilities, and, weapons, node-reference, svfire, manual, cryengine
about: C++: CPlayerAbilitiesComponent, in Components/PlayerAbilities.h.
status: reference (svfire manual v48)
---
### Player Abilities
**C++:** CPlayerAbilitiesComponent, in Components/PlayerAbilities.h. Get it with GetComponent<CPlayerAbilitiesComponent>() on the entity that has it.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Use Ability** ['m', 'In: Name'] ['m', 'Out: Used'] | Uses the named ability if it has mana and is off cooldown; works even while keys are blocked. |
|  |  |
| **Is Ability Active** ['m', 'In: Name'] ['m', 'Out: Active'] | True while the named Buff is running; for armor, feed it inverted into the Signal Gate before your health drop. |
|  |  |
| **Get Ability Cooldown** ['m', 'In: Name'] ['m', 'Out: Seconds Left'] | Seconds until the named ability can be used again; 0 when ready. |
|  |  |
| **Get Mana** ['m', 'Out: Mana'] | Current mana. |
|  |  |
| **Get Max Mana** ['m', 'Out: Max Mana'] | Mana when full, for a HUD bar. |
|  |  |
| **Set Mana** ['m', 'In: Mana'] ['m', 'Out: New Mana'] | Sets mana to a value, kept between 0 and Max Mana; outputs the mana it ended up at. |
|  |  |
| **Add Mana** ['m', 'In: Amount'] ['m', 'Out: New Mana'] | Adds to mana, kept between 0 and Max Mana; a negative amount drains it. Outputs the mana it ended up at. |
|  |  |
| **Set Max Mana** ['m', 'In: Max Mana'] | Mana when full, e.g. raised on a level-up; current mana is cut down if it is now above it. Back to the Properties value when game mode ends. |
|  |  |
| **Set Mana Regen** ['m', 'In: Mana Regen'] | Mana refilled per second. Back to the Properties value when game mode ends. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Get Mana Regen** ['m', 'Out: Mana Regen'] | Current Mana Regen. |
|  |  |
| **Set Mana Regen Delay** ['m', 'In: Mana Regen Delay'] | Seconds mana waits after an ability use before refilling, while Mana Regen Cooldown is on. Back to the Properties value when game mode ends. |
|  |  |
| **Get Mana Regen Delay** ['m', 'Out: Mana Regen Delay'] | Current Mana Regen Delay. |
|  |  |
| **Set Mana Regen Cooldown** ['m', 'In: Mana Regen Cooldown'] | On: mana waits Mana Regen Delay after each use. Off: it refills straight away. Back to the Properties value when game mode ends. |
|  |  |
| **Get Mana Regen Cooldown** ['m', 'Out: Mana Regen Cooldown'] | Current Mana Regen Cooldown. |
|  |  |
| **Set Ability Mana Cost** ['m', 'In: Name, Mana Cost'] ['m', 'Out: Found'] | Mana the named ability costs. Found is false when no ability has that name. Back to the Properties value when game mode ends. |
|  |  |
| **Get Ability Mana Cost** ['m', 'In: Name'] ['m', 'Out: Mana Cost'] | Current Mana Cost of the named ability; 0 when no ability has that name. |
|  |  |
| **Set Ability Cooldown Time** ['m', 'In: Name, Cooldown Time'] ['m', 'Out: Found'] | Seconds the named ability cools down after each use; a cooldown already running keeps its time. Get Ability Cooldown still gives the seconds left. Found is false when no ability has that name. Back to the Properties value when game mode ends. |
|  |  |
| **Get Ability Cooldown Time** ['m', 'In: Name'] ['m', 'Out: Cooldown Time'] | Current Cooldown Time of the named ability; 0 when no ability has that name. |
|  |  |
| **Set Ability Damage** ['m', 'In: Name, Damage'] ['m', 'Out: Found'] | Raycast Spell: damage the named ability sends. Found is false when no ability has that name. Back to the Properties value when game mode ends. |
|  |  |
| **Get Ability Damage** ['m', 'In: Name'] ['m', 'Out: Damage'] | Current Damage of the named ability; 0 when no ability has that name. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Set Ability Duration** ['m', 'In: Name, Duration'] ['m', 'Out: Found'] | Buff: seconds the named ability stays on, from its next use. Found is false when no ability has that name. Back to the Properties value when game mode ends. |
|  |  |
| **Get Ability Duration** ['m', 'In: Name'] ['m', 'Out: Duration'] | Current Duration of the named ability; 0 when no ability has that name. |
|  |  |
| **Set Ability Range** ['m', 'In: Name, Range'] ['m', 'Out: Found'] | Raycast Spell: reach of the named ability, in metres. Found is false when no ability has that name. Back to the Properties value when game mode ends. |
|  |  |
| **Get Ability Range** ['m', 'In: Name'] ['m', 'Out: Range'] | Current Range of the named ability; 0 when no ability has that name. |
|  |  |


| Signal and pins | When it is sent |
| --- | --- |
| **Ability Used** ['m', 'Pins: Name, Slot, Hit, Hit Entity, Hit'] ['m', 'Position, Damage Sent'] | Sent after an ability is used. |
| **Ability Ended** ['m', 'Pins: Name, Slot'] | Sent when a Buff's Duration runs out. |
| **Not Enough Mana** ['m', 'Pins: Name, Slot, Mana, Cost'] | Sent when an ability is tried without enough mana. |
