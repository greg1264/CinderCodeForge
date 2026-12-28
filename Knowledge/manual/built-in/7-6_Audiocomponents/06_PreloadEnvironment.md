# 7.6 Audio components: Preload, Environment
tags: audio, components, built-in, svfire, manual, cryengine
about: Used to load/unload a preload request.
status: reference (svfire manual v48)
---
### Preload
Used to load/unload a preload request. (not in Sandbox's Add Component list: add it in the Schematyc editor or
from code)
**C++:** Cry::Audio::DefaultComponents::CPreloadComponent, in <DefaultComponents/Audio/PreloadComponent.h>.

| Property | What it sets |
| --- | --- |
| Preload | The preload request to load/unload. |
| Load | Loads the preload request. |
| Unload | Unloads the preload request. |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Load** ['m', 'No pins'] | Loads the preload request. |
|  |  |
| **Unload** ['m', 'No pins'] | Unloads the preload request. |
|  |  |


### Environment
Used to assign an environment to areas and set its efficiency.
**C++:** Cry::Audio::DefaultComponents::CEnvironmentComponent, in <DefaultComponents/Audio/EnvironmentComponent.h>.

| Property | What it sets |
| --- | --- |
| Environment | The environment to assign. |
| FadeDistance | The distance over which is faded. |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **SetActive** ['m', 'In: Activate'] | Enables/Disables the component. |
|  |  |
