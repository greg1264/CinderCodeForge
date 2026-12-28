# 6.4 Abilities and weapons: Advanced Weapon
tags: abilities, and, weapons, node-reference, svfire, manual, cryengine
about: C++: CAdvancedWeaponComponent, in GameTokenSchematyc/GameTokenSchematyc.h.
status: reference (svfire manual v48)
---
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
