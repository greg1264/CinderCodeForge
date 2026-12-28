# 1.8 Abilities and stamina: Reading mana from the player's graphs
tags: abilities, and, stamina, character, svfire, manual, cryengine
about: Component nodes only work on the entity the component is on, so mplayer's graphs can no longer use Player Abilities' own Get Mana.
status: reference (svfire manual v48)
---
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
