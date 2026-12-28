# 7.6 Audio components: Area (audio)
tags: audio, components, built-in, svfire, manual, cryengine
about: Area component which delivers positional data in regards to entities interacting with the area this component is attached to.
status: reference (svfire manual v48)
---
### Area (audio)
Area component which delivers positional data in regards to entities interacting with the area this component is attached to. (not in Sandbox's Add Component list: add it in the Schematyc editor or from code)
**C++:** Cry::Audio::DefaultComponents::CAreaComponent, in <DefaultComponents/Audio/AreaComponent.h>.

| Property | What it sets |
| --- | --- |
| FadeDistance | The distance over which is faded. |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **SetActive** ['m', 'In: Activate'] | Enables/Disables the component. |
|  |  |
| **SetTriggeringObjects** ['m', 'In: Triggering Objects'] | Allows for setting the object type this component reacts to. |
|  |  |


| Signal and pins | When it is sent |
| --- | --- |
| **OnNewFadeValue** ['m', 'Pins: Value'] | The fade value changed as a tracked object moved near or inside the area. Value is 0 to 1. |
| **OnFarToNear** ['m', 'No pins'] | A tracked object (Triggering Objects) came from far to near the area. |


| Signal and pins | When it is sent |
| --- | --- |
| **OnInsideToNear** ['m', 'No pins'] | A tracked object left the inside of the area but is still near it. |
| **OnNearToFar** ['m', 'No pins'] | A tracked object went from near the area to far from it. |
| **OnNearToInside** ['m', 'No pins'] | A tracked object went from near the area to inside it. |
