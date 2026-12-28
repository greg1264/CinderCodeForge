# 7.5 Lights and effects: Rain
tags: lights, and, effects, built-in, svfire, manual, cryengine
about: Adds a rain effect in the radius of the entity.
status: reference (svfire manual v48)
---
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
