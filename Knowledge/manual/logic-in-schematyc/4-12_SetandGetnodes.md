# 4.12 Set and Get nodes
tags: set, and, get, nodes, logic-in-schematyc, svfire, manual, cryengine
about: Change a component's settings from a graph during play: difficulty, power-ups, a slippery road.
status: reference (svfire manual v48)
---

# 4.12 Set and Get nodes
Change a component's settings from a graph during play: difficulty, power-ups, a slippery road.

> **Quick start**
> 1. Find the component's node: **Set Basic Weapon Fire Mode**, **Set AI Weapon Accuracy** and so on.
> 2. Wire it where the change should happen: a difficulty button, a power-up pickup.
> 3. Read the value back with its matching **Get**.
> 4. From mplayer's graphs, use the **Abilities** module versions for Player Abilities.
> 5. Esc puts every value back to the Properties panel.


> **Tip**
> Accuracy (1 perfect, 0.5 half) and Speed Scale (below 1 slower) are made for difficulty settings.


> **Common Mistake**
> Expecting a change to stay after Esc. It goes back on purpose; keep a lasting option in a persistent game token (chapter 4.2).


### It works if…

**It works if…**
- The change shows in play straight away.
- After Esc, the Properties panel shows the original values.

*Every setting and node is on the next pages: "4.12 Set and Get nodes: in detail".*

## 4.12 Set and Get nodes: in detail
These are the Tier 1 nodes: the settings a level designer is most likely to want to change from a graph. Each Set node remembers the Properties value the first time it runs and puts it back when game mode ends.

| Component | Set (each with a matching Get) |
| --- | --- |
| Player Mouse Yaw | Mouse Yaw Sensitivity, Mouse Yaw Invert |
| Local Camera Pitch | Camera Pitch Sensitivity, Camera Pitch Invert Y |
| Basic Weapon | Projectile Damage, Projectile Speed, Projectile Lifetime, Fire Interval, Reload Time, Burst Count, Fire Mode, Infinite Clips, Clip Size |
| Advanced Weapon | Damage, Range, Fire Interval, Reload Time, Burst Count, Fire Mode, Infinite Clips, Clip Size |
| Basic AI Weapon | Accuracy, Miss Spread, Attack Range, Trigger Pulse, Aim Height |
| Basic AI Brain | Search Radius, Search Interval, Chase Speed |
| Basic AI Navigator | Speed Scale, Turn Speed, Stopping Distance |
| Player Abilities | Max Mana, Mana Regen, Mana Regen Delay, Mana Regen Cooldown |
| Player Abilities, by ability name | Ability Mana Cost, Ability Cooldown Time, Ability Damage, Ability Duration, Ability Range. Found is false when no ability has that name. |
| Climber | Grab Distance, Shimmy Speed, Ladder Speed and every other setting |
| Climb Point | Climb Point Enabled, Climb Width, Hang Offset and every other setting |
| The node names carry the component: Set Basic Weapon Fire Mode, Set AI Weapon Accuracy, Set AI Brain Search Radius, Set AI Navigator Speed Scale. |  |


### Details worth knowing
• Clip Size: ammo already loaded is cut down to fit; the next reload fills to the new size. • Reload Time and Ability Cooldown Time: a reload or cooldown already running keeps its old time. • Projectile settings apply to projectiles fired after the change. • Set Max Mana cuts current mana down if it is now above the new maximum. • Accuracy (1 perfect, 0.5 half) and Speed Scale (below 1 slower) are made for difficulty settings. • Climber: Block Action Map and Keep Collider take effect at the next grab (chapter 4.15).

### From the player's graphs: the Abilities module
Player Abilities lives on its own entity (chapter 1.8), so its component nodes cannot be used from mplayer's graphs. Every Set and Get above also exists in the global **Abilities** module with the same name and pins, acting on the Player Abilities in the level.
Vehicle Driver's tuning nodes (chapter 1.12) take effect the next frame. Get > Components and Set > Components (chapter 3.17, engine change) work on any property of any component.

