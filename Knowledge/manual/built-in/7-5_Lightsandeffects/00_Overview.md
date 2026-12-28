# 7.5 Lights and effects
tags: lights, and, effects, built-in, svfire, manual, cryengine
about: Lights, reflection probes, particle emitters, decals, fog, rain and water ripples.
status: reference (svfire manual v48)
---
# 7.5 Lights and effects
Lights, reflection probes, particle emitters, decals, fog, rain and water ripples.

> **Quick start**
> 1. Light: Point Light shines all ways, Projector Light in a cone.
> 2. Switch either on or off with its Enable node.
> 3. Particles: Particle Emitter with Effect set to a .pfx; Activate turns it on and off.
> 4. Decal, Fog Volume, Rain and Water Ripple each have Enable or Spawn and Remove nodes.
> 5. C++: #include <DefaultComponents/Lights/PointLightComponent.h> and so on.


> **Tip**
> Timed Particle (chapter 1.10) plays an effect for a set time and cleans up after itself; Particle Emitter is the plain on and off version.


> **Common Mistake**
> An Environment Probe's Generate node only exists in editor builds of the engine; it is behind SUPPORT_ENVIRONMENT_PROBE_GENERATION.


### It works if…

**It works if…**
- Enable false turns the light off in game mode.
- The particle effect plays when Activate is true.

*Every setting and node is on the next pages: "7.5 Lights and effects: in detail".*
