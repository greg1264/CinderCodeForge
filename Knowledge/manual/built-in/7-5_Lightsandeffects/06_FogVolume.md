# 7.5 Lights and effects: Fog Volume
tags: lights, and, effects, built-in, svfire, manual, cryengine
about: Renders a fog effect.
status: reference (svfire manual v48)
---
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
