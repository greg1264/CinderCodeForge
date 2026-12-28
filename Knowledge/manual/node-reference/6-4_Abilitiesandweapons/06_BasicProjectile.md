# 6.4 Abilities and weapons: Basic Projectile
tags: abilities, and, weapons, node-reference, svfire, manual, cryengine
about: C++: CBasicProjectileComponent, in GameTokenSchematyc/GameTokenSchematyc.h.
status: reference (svfire manual v48)
---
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
