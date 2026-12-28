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

## 7.5 Lights and effects: in detail

### Point Light
Emits light from its origin into all directions.
**C++:** Cry::DefaultComponents::CPointLightComponent, in <DefaultComponents/Lights/PointLightComponent.h>.

| Property | What it sets |
| --- | --- |
| Active | Determines whether the light is enabled. |
| Radius | Determines the range of the point light. |
| View Distance | Determines the distance in which this light will be active. |
| Optics | Specific Optic Options. |
| Color | Color emission information. |
| Shadows | Shadow casting settings. |
| Options | Specific Light Options. |
| Animations | Light style / animation properties. |
| Shape | Area light shape properties. |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Enable** ['m', 'In: Enable'] | Enables or disables the light component. |
|  |  |


### Projector Light
Emits light from its position in a general direction, constrained to a specified angle.
**C++:** Cry::DefaultComponents::CProjectorLightComponent, in <DefaultComponents/Lights/ProjectorLightComponent.h>.

| Property | What it sets |
| --- | --- |
| Active | Determines whether the light is enabled. |
| Range | Range of the light. |
| Angle | Maximum angle to emit light to, from the light's forward axis. |
| Projector Options | Inside: Near Plane, Projected Texture, Material. |
| Optics | Specific Optic Options. |
| Color | Color emission information. |


| Property | What it sets |
| --- | --- |
| Shadows | Shadow casting settings. |
| Options | Specific Light Options. |
| Animations | Light style / animation properties. |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Enable** ['m', 'In: Enable'] | Enables or disables the light component. |
|  |  |


### Environment Probe
Captures an image of its full surroundings and used to light nearby objects with reflective materials.
**C++:** Cry::DefaultComponents::CEnvironmentProbeComponent, in <DefaultComponents/Lights/EnvironmentProbeComponent.h>.

| Property | What it sets |
| --- | --- |
| Active | Determines whether the environment probe is enabled. |
| Box Size | Size of the area the probe affects. |
| Options | Specific Probe Options. Inside: Ignore VisAreas, Sort Priority, Maximum Attenuation Falloff, Affect Volumetric Fog, Only Affect Volumetric Fog, Only Affect This Area, Use Box Projection. |
| Color | Probe Color emission information. |
| Generation Parameters | Parameters for default cube map generation and load. Inside: Cube Map Path, Load Texture Automatically, Resolution, Generate. |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **LoadFromDisk** ['m', 'In: Cube map Texture Path'] | Loads a cube map texture from disk and applies it. |
|  |  |
| **SetCubemap** ['m', 'In: Specular cube map texture id, Diffuse'] ['m', 'cube map texture id'] | Sets the cube map from already loaded textures. |
|  |  |
| **Generate** ['m', 'In: Output Texture Path'] | Generates the cubemap to the specified path. |
|  |  |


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


### Decal
Exposes support for spawning decals.
**C++:** Cry::DefaultComponents::CDecalComponent, in <DefaultComponents/Effects/DecalComponent.h>.

| Property | What it sets |
| --- | --- |
| Default Spawn | Whether or not to automatically spawn the decal. |
| Material | The material we want to use on decals. |
| Follow Entity | Whether or not the decal follows the entity. |
| Projection Type | The method of projection we want to use. Choices: Planar, Static Objects, Terrain, Terrain and Static Objects. |
| Projection Depth | The depth at which we should project the decal. |
| Sort Priority | Sorting priority, used to resolve depth issues with other decals. |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Spawn** ['m', 'No pins'] | Spawns the decal. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Remove** ['m', 'No pins'] | Removes the spawned decal, if any. |
|  |  |


### Fog Volume
Renders a fog effect.
**C++:** Cry::DefaultComponents::CFogComponent, in <DefaultComponents/Effects/FogComponent.h>.

| Property | What it sets |
| --- | --- |
| Active | Whether or not the fog volume is currently active. |
| Type | Type of shape to use for rendering the fog volume. Choices: Ellipsoid, Box. |
| Size | Size of the fog volume. |
| Color | Color of the fog volume. |
| Emission | Specifies the color to be multiplied by EmissionIntensity. |
| Emission Intensity | Specifies how much luminance (kcd/m2) the fog emits. |
| Options | Inside: Ignore VisAreas, Sort Priority, Maximum Attenuation Falloff, Affect Volumetric Fog, Only Affect Volumetric Fog, Only Affect This Area, Use Box Projection. |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Enable** ['m', 'In: Enable'] | Enables or disables the fog component. |
|  |  |


### Rain
Adds a rain effect in the radius of the entity.
**C++:** Cry::DefaultComponents::CRainComponent, in <DefaultComponents/Effects/RainComponent.h>.

| Property | What it sets |
| --- | --- |
| Enable | Enables or disables the rain. |
| Color | Color of the rain. |
| Amount | Amount of rain. |
| Ignore Visareas | Defines if the rain should ignore visareas. |
| Disable Occlusion | Enables or disables occlusion. |
| Radius | Radius of the rain area. |


| Property | What it sets |
| --- | --- |
| Glossiness | Fake glossiness. |
| Reflection Amount | Reflection amount. |
| Diffuse Darkening | Diffuse darkening of the rain. |
| Rain Drops Amount | Amount of rain drops falling. |
| Rain Drops Speed | Falling speed of the rain drops. |
| Rain Drops Lighting | Lighting of the rain drops. |
| Mist Amount | Amount of the mist. |
| Mist Height | Height of the mist. |
| Puddles Amount | Amount of puddles. |
| Puddles Mask Amount | Amount of puddles masks. |
| Puddles Ripple Amount | Amount of ripples on the puddles surface. |
| SplashesAmount | Amount splashes on surfaces. |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Enable** ['m', 'In: Enable'] | Enables or disables the component. |
|  |  |
| **IsEnabled** ['m', 'Out: Enabled'] | Returns if the component is enabled. |
|  |  |


### Water Ripple
Generates water ripples on a water surface.
**C++:** Cry::DefaultComponents::CWaterRippleComponent, in <DefaultComponents/Effects/WaterRippleComponent.h>.

| Property | What it sets |
| --- | --- |
| Scale | Scale of the ripple generator. |
| Strength | — |
| Frequency | — |
| Random Frequency | — |
| Random Scale | — |
| Random Strength | — |


| Property | What it sets |
| --- | --- |
| Enable | — |
| Auto Spawn | — |
| Spawn On Movement | — |
| Random Offset | — |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Enable** ['m', 'In: Enable'] | Enables or disables the component. |
|  |  |
| **SpawnRippleAtPosition** ['m', 'In: Position, Strength, Scale'] | Spawns ripple, if there is water at the position. |
|  |  |
| **IsEnabled** ['m', 'Out: Enabled'] | Returns if the component is enabled. |
|  |  |


