# 6.4 Abilities and weapons: Basic Weapon
tags: abilities, and, weapons, node-reference, svfire, manual, cryengine
about: C++: CBasicWeaponComponent, in GameTokenSchematyc/GameTokenSchematyc.h.
status: reference (svfire manual v48)
---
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
