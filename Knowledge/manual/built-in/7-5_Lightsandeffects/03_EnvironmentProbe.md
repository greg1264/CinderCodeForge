# 7.5 Lights and effects: Environment Probe
tags: lights, and, effects, built-in, svfire, manual, cryengine
about: Captures an image of its full surroundings and used to light nearby objects with reflective materials.
status: reference (svfire manual v48)
---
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
