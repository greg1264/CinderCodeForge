# 7.5 Lights and effects: Projector Light
tags: lights, and, effects, built-in, svfire, manual, cryengine
about: Emits light from its position in a general direction, constrained to a specified angle.
status: reference (svfire manual v48)
---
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
