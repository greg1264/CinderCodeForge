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

## 6.4 Abilities and weapons: in detail
One heading per component, with its C++ class and header. Get the component from the entity that has it, check it is not nullptr, then call the function under the node.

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


### Weapon Attachment
**C++:** CWeaponAttachmentComponent, in GameTokenSchematyc/GameTokenSchematyc.h. Get it with GetComponent<CWeaponAttachmentComponent>() on the entity that has it.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Is Weapon Attached** ['m', 'Out: Attached'] | True while this weapon is bound to a character joint. |
|  |  |
| **Set Weapon Attachment Offset** ['m', 'In: Position Offset, Rotation Offset Degrees'] | Position and rotation (degrees) of the weapon on its joint; applied straight away. |
|  |  |
| **Is Weapon Attached** ['m', 'Out: Attached'] | True while this weapon is bound to a character joint. The same function as the Is Weapon Attached above, under a second node. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Get Weapon Owner** ['m', 'Out: Owner Entity'] | The entity the weapon is attached to. |
|  |  |
| **Get Weapon Attachment Status** ['m', 'Out: Status'] | Reports why the last attachment attempt succeeded or failed. |
|  |  |
| **Set Weapon Aim Enabled** ['m', 'In: Enabled'] | Turns the per-frame aim pitch solve on or off at runtime. |
|  |  |
| **Set Aim Debug** ['m', 'In: Enabled'] | Draws the camera ray in green, the real barrel ray in red, and an angular error readout. |
|  |  |
| **Set Aim Offset** ['m', 'In: Pitch Degrees, Yaw Degrees'] | Sets the tuning correction in degrees applied after the aim solve. |
|  |  |
| **Nudge Aim Offset** ['m', 'In: Pitch Degrees, Yaw Degrees'] | Adds to the tuning correction; bind to keys and walk it in fractions of a degree while watching the error readout. |
|  |  |
| **Get Aim Offset** ['m', 'Out: Offset'] | Current tuning correction as X = pitch degrees, Y = yaw degrees; read it back to bake into the component properties. |
|  |  |
| **Set Aim Muzzle Offset** ['m', 'In: Muzzle Offset'] | Local barrel origin used by the aim solve; should match Basic Weapon's Muzzle Offset. |
|  |  |
| **Get Aim Error Degrees** ['m', 'Out: Error Degrees'] | Angle between the barrel and the line to the aim point; drive this into a HUD bar to tune without the debug draw. |
|  |  |
| **Calibrate Aim To Target** ['m', 'In: Target Entity'] ['m', 'Out: Success'] | Aim at a small target entity and fire this once; it solves the offset that puts the barrel through the target origin, applies it, and logs the numbers. |
|  |  |


| Signal and pins | When it is sent |
| --- | --- |
| **Weapon Attached** ['m', 'Pins: Owner Entity Id, Joint Name'] | Sent when an independent weapon entity is bound to a character joint. |
| **Weapon Detached** ['m', 'Pins: Previous Owner Entity Id'] | Sent after the weapon is released from its character attachment. |


### Basic Weapon
**C++:** CBasicWeaponComponent, in GameTokenSchematyc/GameTokenSchematyc.h. Get it with GetComponent<CBasicWeaponComponent>() on the entity that has it.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Basic Weapon Trigger Pressed** ['m', 'No pins'] | Pulls the trigger and fires. Automatic keeps firing while held; Burst fires Burst Count shots. Nothing fires while the weapon is detached, reloading or between shots. |
|  |  |
| **Basic Weapon Trigger Released** ['m', 'No pins'] | Lets go of the trigger: Automatic stops. A burst already started finishes. |
|  |  |
| **Reload Basic Weapon** ['m', 'Out: Started'] | Starts a reload. Started is false when the weapon is detached, already reloading, full, or out of spare clips (unless Infinite Clips). |
|  |  |
| **Set Basic Weapon Ammo** ['m', 'In: Ammo In Clip, Spare Clips'] | Sets the rounds in the clip (kept between 0 and Clip Size) and the spare clips. |
|  |  |
| **Get Basic Weapon Ammo** ['m', 'Out: Ammo In Clip'] | Rounds left in the clip. |
|  |  |
| **Get Basic Weapon Spare Clips** ['m', 'Out: Spare Clips'] | Spare clips left. |
|  |  |
| **Get Basic Weapon Clip Size** ['m', 'Out: Clip Size'] | Rounds a full magazine holds; use it as the HUD bar maximum. |
|  |  |
| **Is Basic Weapon Reloading** ['m', 'Out: Reloading'] | True while a reload is running. |
|  |  |
| **Set Basic Weapon Projectile** **Damage** ['m', 'In: Projectile Damage'] | Damage given to each projectile fired after this. Back to the Properties value when game mode ends. |
|  |  |
| **Get Basic Weapon Projectile** **Damage** ['m', 'Out: Projectile Damage'] | Current Projectile Damage. |
|  |  |
| **Set Basic Weapon Projectile Speed** ['m', 'In: Projectile Speed'] | Launch speed of each projectile fired after this. Back to the Properties value when game mode ends. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Get Basic Weapon Projectile Speed** ['m', 'Out: Projectile Speed'] | Current Projectile Speed. |
|  |  |
| **Set Basic Weapon Projectile** **Lifetime** ['m', 'In: Projectile Lifetime'] | Seconds before a projectile fired after this is removed; 0 keeps it. Back to the Properties value when game mode ends. |
|  |  |
| **Get Basic Weapon Projectile** **Lifetime** ['m', 'Out: Projectile Lifetime'] | Current Projectile Lifetime. |
|  |  |
| **Set Basic Weapon Fire Interval** ['m', 'In: Fire Interval'] | Seconds between shots. Back to the Properties value when game mode ends. |
|  |  |
| **Get Basic Weapon Fire Interval** ['m', 'Out: Fire Interval'] | Current Fire Interval. |
|  |  |
| **Set Basic Weapon Reload Time** ['m', 'In: Reload Time'] | Seconds a reload takes; a reload already running keeps its time. Back to the Properties value when game mode ends. |
|  |  |
| **Get Basic Weapon Reload Time** ['m', 'Out: Reload Time'] | Current Reload Time. |
|  |  |
| **Set Basic Weapon Burst Count** ['m', 'In: Burst Count'] | Shots per burst in Burst fire mode. Back to the Properties value when game mode ends. |
|  |  |
| **Get Basic Weapon Burst Count** ['m', 'Out: Burst Count'] | Current Burst Count. |
|  |  |
| **Set Basic Weapon Fire Mode** ['m', 'In: Fire Mode'] | Semi Automatic, Automatic or Burst. Back to the Properties value when game mode ends. |
|  |  |
| **Get Basic Weapon Fire Mode** ['m', 'Out: Fire Mode'] | Current Fire Mode. |
|  |  |
| **Set Basic Weapon Infinite Clips** ['m', 'In: Infinite Clips'] | Reloading never uses up a spare clip. Back to the Properties value when game mode ends. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Get Basic Weapon Infinite Clips** ['m', 'Out: Infinite Clips'] | Current Infinite Clips. |
|  |  |
| **Set Basic Weapon Clip Size** ['m', 'In: Clip Size'] | Rounds a full clip holds; ammo already loaded is cut down to fit, and the next reload fills to the new size. Back to the Properties value when game mode ends. |
|  |  |


| Signal and pins | When it is sent |
| --- | --- |
| **Basic Weapon Fired** ['m', 'Pins: Projectile Entity Id, Ammo In Clip'] | Sent after Basic Weapon spawns and launches its physical projectile. |
| **Basic Weapon Empty** ['m', 'No pins'] | Sent when Basic Weapon tries to fire with an empty clip. |
| **Basic Weapon Reloaded** ['m', 'Pins: Ammo In Clip, Spare Clips'] | A reload finished: the clip is full again. |


### Advanced Weapon
**C++:** CAdvancedWeaponComponent, in GameTokenSchematyc/GameTokenSchematyc.h. Get it with GetComponent<CAdvancedWeaponComponent>() on the entity that has it.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Advanced Weapon Trigger Pressed** ['m', 'No pins'] | Pulls the trigger and fires. Automatic keeps firing while held; Burst fires Burst Count shots. Nothing fires while the weapon is detached, reloading or between shots. |
|  |  |
| **Advanced Weapon Trigger** **Released** ['m', 'No pins'] | Lets go of the trigger: Automatic stops. A burst already started finishes. |
|  |  |
| **Reload Advanced Weapon** ['m', 'Out: Started'] | Starts a reload. Started is false when the weapon is detached, already reloading, full, or out of spare clips (unless Infinite Clips). |
|  |  |
| **Set Advanced Weapon Ammo** ['m', 'In: Ammo In Clip, Spare Clips'] | Sets the rounds in the clip (kept between 0 and Clip Size) and the spare clips. |
|  |  |
| **Set Advanced Weapon Aim** ['m', 'In: Origin, Direction, Enabled'] | While Enabled, shots start at Origin and go along Direction instead of the weapon's own aim. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Get Advanced Weapon Ammo** ['m', 'Out: Ammo In Clip'] | Rounds left in the clip. |
|  |  |
| **Get Advanced Weapon Spare Clips** ['m', 'Out: Spare Clips'] | Spare clips left. |
|  |  |
| **Get Advanced Weapon Clip Size** ['m', 'Out: Clip Size'] | Rounds a full magazine holds; use it as the HUD bar maximum. |
|  |  |
| **Is Advanced Weapon Reloading** ['m', 'Out: Reloading'] | True while a reload is running. |
|  |  |
| **Set Advanced Weapon Damage** ['m', 'In: Damage'] | Damage on each Advanced Weapon Shot. Back to the Properties value when game mode ends. |
|  |  |
| **Get Advanced Weapon Damage** ['m', 'Out: Damage'] | Current Damage. |
|  |  |
| **Set Advanced Weapon Range** ['m', 'In: Range'] | Range on each Advanced Weapon Shot, in metres. Back to the Properties value when game mode ends. |
|  |  |
| **Get Advanced Weapon Range** ['m', 'Out: Range'] | Current Range. |
|  |  |
| **Set Advanced Weapon Fire Interval** ['m', 'In: Fire Interval'] | Seconds between shots. Back to the Properties value when game mode ends. |
|  |  |
| **Get Advanced Weapon Fire Interval** ['m', 'Out: Fire Interval'] | Current Fire Interval. |
|  |  |
| **Set Advanced Weapon Reload Time** ['m', 'In: Reload Time'] | Seconds a reload takes; a reload already running keeps its time. Back to the Properties value when game mode ends. |
|  |  |
| **Get Advanced Weapon Reload** **Time** ['m', 'Out: Reload Time'] | Current Reload Time. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Set Advanced Weapon Burst Count** ['m', 'In: Burst Count'] | Shots per burst in Burst fire mode. Back to the Properties value when game mode ends. |
|  |  |
| **Get Advanced Weapon Burst Count** ['m', 'Out: Burst Count'] | Current Burst Count. |
|  |  |
| **Set Advanced Weapon Fire Mode** ['m', 'In: Fire Mode'] | Semi Automatic, Automatic or Burst. Back to the Properties value when game mode ends. |
|  |  |
| **Get Advanced Weapon Fire Mode** ['m', 'Out: Fire Mode'] | Current Fire Mode. |
|  |  |
| **Set Advanced Weapon Infinite** **Clips** ['m', 'In: Infinite Clips'] | Reloading never uses up a spare clip. Back to the Properties value when game mode ends. |
|  |  |
| **Get Advanced Weapon Infinite** **Clips** ['m', 'Out: Infinite Clips'] | Current Infinite Clips. |
|  |  |
| **Set Advanced Weapon Clip Size** ['m', 'In: Clip Size'] | Rounds a full clip holds; ammo already loaded is cut down to fit, and the next reload fills to the new size. Back to the Properties value when game mode ends. |
|  |  |


| Signal and pins | When it is sent |
| --- | --- |
| **Advanced Weapon Shot** ['m', 'Pins: Origin, Direction, Damage, Range,'] ['m', 'Ammo In Clip'] | Exposes the shot data so graphs can choose raycast, projectile, SensorVolume, or custom hit logic. |
| **Advanced Weapon Empty** ['m', 'No pins'] | The trigger was pulled with an empty clip. |
| **Advanced Weapon Reloaded** ['m', 'Pins: Ammo In Clip, Spare Clips'] | A reload finished: the clip is full again. |


### Basic Projectile
**C++:** CBasicProjectileComponent, in GameTokenSchematyc/GameTokenSchematyc.h. Get it with GetComponent<CBasicProjectileComponent>() on the entity that has it.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Configure Basic Projectile** ['m', 'In: Owner Entity Id, Damage, Lifetime,'] ['m', 'Destroy On Hit'] | Usually called automatically by Basic Weapon; also available for manually spawned projectiles. |
|  |  |
| **Destroy Basic Projectile** ['m', 'No pins'] | Queues this projectile for safe removal on its next update; ignored for one placed in the level. |
|  |  |


| Signal and pins | When it is sent |
| --- | --- |
| **Basic Projectile Hit** ['m', 'Pins: Projectile Entity Id, Target Entity Id,'] ['m', 'Target Name, World Hit, Owner Entity Id,'] ['m', 'Hit Position, Hit Normal, Damage'] | Sent once when a Basic Projectile collides with something other than its owner. |


### Timed Particle
**C++:** CTimedParticleComponent, in Components/TimedParticle.h. Get it with GetComponent<CTimedParticleComponent>() on the entity that has it.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Play Particle** ['m', 'Out: Played'] | Plays the Effect at Offset for Duration seconds; each call is its own copy. |
|  |  |
| **Stop Particle** ['m', 'No pins'] | Removes every copy this component is playing, before its Duration is up. |
|  |  |


## 6.4 Abilities and weapons: newer nodes

### Basic Weapon

| Node and pins | What it does |
| --- | --- |
| **Set Basic Weapon Aim** ['m', 'In: Origin, Direction, Enabled'] | Shots leave from Origin along Direction instead of Muzzle Offset and the entity's facing (the turret uses it). Enabled off: back to normal. |


### Advanced Weapon

| Node and pins | What it does |
| --- | --- |
| **Set / Get Advanced Weapon Team Raycast** **Hits** ['m', 'Team Raycast Hits'] | On: each shot casts a ray and hands what it hits to that entity's Team Raycast Hit Listener. For AI weapons. |


### Basic AI Weapon

| Node and pins | What it does |
| --- | --- |
| **Set AI Weapon Resume Chase Margin** ['m', 'In: Resume Chase Margin'] | Metres past Attack Range before Auto Attack chases again (chapter 1.21). |

From C++: CBasicWeaponComponent::SetAimOverride, CAdvancedWeaponComponent and CBasicAIWeaponComponent in GameTokenSchematyc.h.

