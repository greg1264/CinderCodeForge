# 7.3 Physics: WaterVolume
tags: physics, built-in, svfire, manual, cryengine
about: The component attaches itself to a physicalized water volume on game start and allows changing some of its parameters dynamically.
status: reference (svfire manual v48)
---
### WaterVolume
The component attaches itself to a physicalized water volume on game start and allows changing some of its parameters dynamically. (one per entity)
**C++:** Cry::DefaultComponents::CWaterVolumeComponent, in <DefaultComponents/Physics/WaterVolumeComponent.h>.

| Property | What it sets |
| --- | --- |
| Attachment Distance | Distance around the component's origin that gets sampled for water volume attachment. |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **SetDensity** ['m', 'In: Water Density'] | Sets water density for the volume. |
|  |  |
| **SetResistance** ['m', 'In: Water Resistance'] | Sets water resistance for the volume. |
|  |  |
| **SetFlow** ['m', 'In: Water Flow'] | Sets water flow vector for the volume. |
|  |  |
| **SetFixedVolume** ['m', 'In: Fixed Volume'] | Sets fixed volume of the water (used to procedurally fill vessel geometries). |
|  |  |
