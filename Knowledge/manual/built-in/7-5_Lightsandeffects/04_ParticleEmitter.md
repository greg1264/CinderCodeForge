# 7.5 Lights and effects: Particle Emitter
tags: lights, and, effects, built-in, svfire, manual, cryengine
about: Emits a particle effect.
status: reference (svfire manual v48)
---
### Particle Emitter
Emits a particle effect.
**C++:** Cry::DefaultComponents::CParticleComponent, in <DefaultComponents/Effects/ParticleComponent.h>.

| Property | What it sets |
| --- | --- |
| Enabled | Whether or not the particle should emit by default. |
| Effect | Determines the particle effect to load. |
| Emitter Attributes | — |
| Emitter Features | — |
| Spawn Parameters | — |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Activate** ['m', 'In: Active'] | Enables / disables particle emitter. |
|  |  |
| **IsActive** ['m', 'Out: Active'] | True while the emitter is on. |
|  |  |
