# 7.6 Audio components: DefaultTrigger, Listener
tags: audio, components, built-in, svfire, manual, cryengine
about: Allows for execution of a default audio trigger.
status: reference (svfire manual v48)
---
### DefaultTrigger
Allows for execution of a default audio trigger. (not in Sandbox's Add Component list: add it in the Schematyc
editor or from code)
**C++:** Cry::Audio::DefaultComponents::CDefaultTriggerComponent, in <DefaultComponents/Audio/DefaultTriggerComponent.h>.

| Property | What it sets |
| --- | --- |
| Trigger | This trigger gets executed when Execute is called. Choices: mute_all, unmute_all, pause_all, resume_all. |
| Execute | Executes the default trigger. |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Execute** ['m', 'No pins'] | Executes the Trigger. |
|  |  |


### Listener
Audio Listener from which transformation the audio is recorded.
**C++:** Cry::Audio::DefaultComponents::CListenerComponent, in <DefaultComponents/Audio/ListenerComponent.h>.

| Property | What it sets |
| --- | --- |
| Listener | The listener of this component. |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **SetOffset** ['m', 'In: Offset'] | Sets an offset to the listener component. |
|  |  |
