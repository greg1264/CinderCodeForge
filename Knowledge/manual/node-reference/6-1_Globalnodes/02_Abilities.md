# 6.1 Global nodes: Abilities
tags: global, nodes, node-reference, svfire, manual, cryengine
about: C++: Nodes::Abilities, in Components/GlobalNodes.h.
status: reference (svfire manual v48)
---
### Abilities
**C++:** Nodes::Abilities, in Components/GlobalNodes.h. Defined at the end of Components/PlayerAbilities.cpp.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Use Ability** ['m', 'In: Name'] ['m', 'Out: Used'] | Uses the named ability on the Player Abilities entity, from any graph. |
|  |  |
| **Is Ability Active** ['m', 'In: Name'] ['m', 'Out: Active'] | True while the named Buff is running on the Player Abilities entity, from any graph. |
|  |  |
| **Get Ability Cooldown** ['m', 'In: Name'] ['m', 'Out: Seconds Left'] | Seconds until the named ability can be used again, from any graph; 0 when ready. |
|  |  |
| **Get Mana** ['m', 'Out: Mana'] | Current mana of the Player Abilities entity, from any graph. |
|  |  |
| **Get Max Mana** ['m', 'Out: Max Mana'] | Mana when full, from any graph, for a HUD bar. |
|  |  |
| **Set Mana** ['m', 'In: Mana'] ['m', 'Out: New Mana'] | Sets the Player Abilities entity's mana, kept between 0 and Max Mana; outputs the mana it ended up at. |
|  |  |
| **Add Mana** ['m', 'In: Amount'] ['m', 'Out: New Mana'] | Adds to the Player Abilities entity's mana (negative drains it); outputs the mana it ended up at. |
|  |  |
| **Set Max Mana** ['m', 'In: Max Mana'] | Mana when full, e.g. raised on a level-up; current mana is cut down if it is now above it, on the Player Abilities entity, from any graph. |
|  |  |
| **Set Mana Regen** ['m', 'In: Mana Regen'] | Mana refilled per second, on the Player Abilities entity, from any graph. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Get Mana Regen** ['m', 'Out: Mana Regen'] | Current Mana Regen of the Player Abilities entity, from any graph. |
|  |  |
| **Set Mana Regen Delay** ['m', 'In: Mana Regen Delay'] | Seconds mana waits after an ability use before refilling, while Mana Regen Cooldown is on, on the Player Abilities entity, from any graph. |
|  |  |
| **Get Mana Regen Delay** ['m', 'Out: Mana Regen Delay'] | Current Mana Regen Delay of the Player Abilities entity, from any graph. |
|  |  |
| **Set Mana Regen Cooldown** ['m', 'In: Mana Regen Cooldown'] | On: mana waits Mana Regen Delay after each use. Off: it refills straight away, on the Player Abilities entity, from any graph. |
|  |  |
| **Get Mana Regen Cooldown** ['m', 'Out: Mana Regen Cooldown'] | Current Mana Regen Cooldown of the Player Abilities entity, from any graph. |
|  |  |
| **Set Ability Mana Cost** ['m', 'In: Name, Mana Cost'] ['m', 'Out: Found'] | Mana the named ability costs, on the Player Abilities entity, from any graph. Found is false when no ability has that name. |
|  |  |
| **Get Ability Mana Cost** ['m', 'In: Name'] ['m', 'Out: Mana Cost'] | Current Mana Cost of the named ability on the Player Abilities entity; 0 when there is none. |
|  |  |
| **Set Ability Cooldown Time** ['m', 'In: Name, Cooldown Time'] ['m', 'Out: Found'] | Seconds the named ability cools down after each use; a cooldown already running keeps its time. Get Ability Cooldown still gives the seconds left, on the Player Abilities entity, from any graph. Found is false when no ability has that name. |
|  |  |
| **Get Ability Cooldown Time** ['m', 'In: Name'] ['m', 'Out: Cooldown Time'] | Current Cooldown Time of the named ability on the Player Abilities entity; 0 when there is none. |
|  |  |
| **Set Ability Damage** ['m', 'In: Name, Damage'] ['m', 'Out: Found'] | Raycast Spell: damage the named ability sends, on the Player Abilities entity, from any graph. Found is false when no ability has that name. |
|  |  |
| **Get Ability Damage** ['m', 'In: Name'] ['m', 'Out: Damage'] | Current Damage of the named ability on the Player Abilities entity; 0 when there is none. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Set Ability Duration** ['m', 'In: Name, Duration'] ['m', 'Out: Found'] | Buff: seconds the named ability stays on, from its next use, on the Player Abilities entity, from any graph. Found is false when no ability has that name. |
|  |  |
| **Get Ability Duration** ['m', 'In: Name'] ['m', 'Out: Duration'] | Current Duration of the named ability on the Player Abilities entity; 0 when there is none. |
|  |  |
| **Set Ability Range** ['m', 'In: Name, Range'] ['m', 'Out: Found'] | Raycast Spell: reach of the named ability, in metres, on the Player Abilities entity, from any graph. Found is false when no ability has that name. |
|  |  |
| **Get Ability Range** ['m', 'In: Name'] ['m', 'Out: Range'] | Current Range of the named ability on the Player Abilities entity; 0 when there is none. |
|  |  |
