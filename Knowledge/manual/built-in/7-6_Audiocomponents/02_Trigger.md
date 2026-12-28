# 7.6 Audio components: Trigger
tags: audio, components, built-in, svfire, manual, cryengine
about: Allows for execution of an audio trigger at provided transformation.
status: reference (svfire manual v48)
---
### Trigger
Allows for execution of an audio trigger at provided transformation.
**C++:** Cry::Audio::DefaultComponents::CTriggerComponent, in <DefaultComponents/Audio/TriggerComponent.h>.

| Property | What it sets |
| --- | --- |
| Play | This trigger gets executed when Play is called. |
| Stop | This trigger gets executed when Stop is called. |
| Debug | Debug functionality. |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Play** ['m', 'No pins'] | Executes the PlayTrigger. |
|  |  |
| **Stop** ['m', 'No pins'] | Stops the PlayTrigger if no StopTrigger assigned otherwise executes the StopTrigger. |
|  |  |


| Signal and pins | When it is sent |
| --- | --- |
| **Finished** ['m', 'No pins'] | The Play trigger finished. |
