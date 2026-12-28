# 7.6 Audio components: Occlusion
tags: audio, components, built-in, svfire, manual, cryengine
about: Used to set the occlusion type.
status: reference (svfire manual v48)
---
### Occlusion
Used to set the occlusion type. (not in Sandbox's Add Component list: add it in the Schematyc editor or from
code)
**C++:** Cry::Audio::DefaultComponents::COcclusionComponent, in <DefaultComponents/Audio/OcclusionComponent.h>.

| Property | What it sets |
| --- | --- |
| Occlusion Type | The occlusion type to be used by this object. |
| Occlusion Ray Offset | The occlusion ray offset length to be used by this object. |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **SetOcclusionType** ['m', 'In: Occlusion Type'] | Allows for setting the object's occlusion type. |
|  |  |
| **SetOcclusionRayOffset** ['m', 'In: Occlusion Ray Offset'] | Allows for setting the object's occlusion ray offset length. |
|  |  |
