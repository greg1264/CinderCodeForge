# 7.5 Lights and effects: Water Ripple
tags: lights, and, effects, built-in, svfire, manual, cryengine
about: Generates water ripples on a water surface.
status: reference (svfire manual v48)
---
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
