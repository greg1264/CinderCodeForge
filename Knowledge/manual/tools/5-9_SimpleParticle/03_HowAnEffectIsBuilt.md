# 5.9 Simple Particle: How an effect is built
tags: simple, particle, tools, svfire, manual, cryengine
about: An effect is a list of components, and each component is one emitter: one kind of particle, such as flame, glow, smoke or a light.
status: reference (svfire manual v48)
---
### How an effect is built
An effect is a list of components, and each component is one emitter: one kind of particle, such as flame, glow, smoke or a light. Each component is a stack of features, and each feature does one job.

| Feature | Its job |
| --- | --- |
| SpawnRate / SpawnCount | How many particles: a steady stream, or one burst. |
| LifeTime / LifeImmortal | How long each particle lives. |
| LocationSphere, LocationBox, LocationOffset | Where particles start. |
| VelocityDirectional, VelocityOmniDirectional | Which way and how fast they move. |
| MotionPhysics | Gravity, drag and wind. |
| FieldSize, FieldOpacity, FieldColor | How they look. Curves under them change the value over each particle's life. |
| RenderSprites, AppearanceMaterial | Draw them as flat sprites with a texture. |
| AppearanceTexture Tiling | Flipbook (animated) textures. |
| LightLight | Makes the particle a light instead of a sprite. |

So fire is a flame component (rising, shrinking, fading sprites), plus a glow component (big soft orange sprites), plus an optional light.
