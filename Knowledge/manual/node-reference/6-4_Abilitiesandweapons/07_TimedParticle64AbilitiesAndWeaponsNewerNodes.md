# 6.4 Abilities and weapons: Timed Particle, 6.4 Abilities and weapons: newer nodes, Basic Weapon
tags: abilities, and, weapons, node-reference, svfire, manual, cryengine
about: C++: CTimedParticleComponent, in Components/TimedParticle.h.
status: reference (svfire manual v48)
---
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
