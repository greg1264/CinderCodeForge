# 1.10 Muzzle flash: Timed Particle
tags: muzzle, flash, timed, particle, character, svfire, manual, cryengine
about: A muzzle flash, or any short effect, from one node.
status: reference (svfire manual v48)
---

# 1.10 Muzzle flash: Timed Particle
A muzzle flash, or any short effect, from one node.

> **Quick start**
> 1. Add **Timed Particle** to the weapon entity.
> 2. Set **Effect** to the flash, and **Offset** to the muzzle tip (X right, Y forward, Z up).
> 3. Leave **Duration** at 0.1 for a flash.
> 4. Tick **Follow Entity** so the flash moves with the gun.
> 5. In the weapon's graph, wire the shot into **Play Particle**.


> **Tip**
> Each Play Particle is its own copy, removed after Duration even if the effect loops. Untick Follow Entity for smoke that stays where it was made.


> **Common Mistake**
> Nothing shows? **Played** is false when no Effect is set or it cannot be found. The console says which.


### It works if…

**It works if…**
- A flash shows at the muzzle on every shot.
- It is gone after Duration, even a looping effect.

*Every setting and node is on the next pages: "1.10 Muzzle flash: Timed Particle: in detail".*

## 1.10 Muzzle flash: Timed Particle: in detail
Timed Particle plays an effect the same way Player Abilities plays its cast and hit effects: each copy goes into a slot on a small effect entity of its own, and that entity is removed when Duration is up, even if the effect loops, or when the effect finishes by itself, whichever comes first.

### Properties

| Property | What it does |
| --- | --- |
| Effect | The particle effect to play. |
| Duration | Seconds each copy shows; default 0.1. It is removed then even if it loops. 0 keeps it until the effect finishes by itself. |
| Offset | Where it plays, in this entity's own space (X right, Y forward, Z up). Default 0, 1, 0: one metre in front. |
| Follow Entity | On: moves and turns with this entity. Off: stays where it was played. |


### Nodes

| Node | What it does |
| --- | --- |
| Play Particle | Plays the Effect at Offset for Duration seconds. Each call is its own copy. Played is false when no Effect is set or it cannot be found; the console says which. |
| Stop Particle | Removes every copy this component is playing, before its Duration is up. |

Play Particle can be wired to Start. Copies made in the same frame as the entity's reset are kept, so an effect started from Start is not removed straight away.

