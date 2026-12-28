# 7.5 Lights and effects: Point Light
tags: lights, and, effects, built-in, svfire, manual, cryengine
about: Emits light from its origin into all directions.
status: reference (svfire manual v48)
---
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
