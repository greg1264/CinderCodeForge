# 7.6 Audio components: Multi-Listener, Parameter
tags: audio, components, built-in, svfire, manual, cryengine
about: Defines which Audio Listener(s) will be used on the audio object.
status: reference (svfire manual v48)
---
### Multi-Listener
Defines which Audio Listener(s) will be used on the audio object. (not in Sandbox's Add Component list: add it
in the Schematyc editor or from code)
**C++:** Cry::Audio::DefaultComponents::CMultiListenerComponent, in <DefaultComponents/Audio/MultiListenerComponent.h>.

| Property | What it sets |
| --- | --- |
| Listeners | The listeners are set on the audio object. |


### Parameter
Allows for setting a parameter on all audio objects created by the component this component is attached to.
(not in Sandbox's Add Component list: add it in the Schematyc editor or from code)
**C++:** Cry::Audio::DefaultComponents::CParameterComponent, in <DefaultComponents/Audio/ParameterComponent.h>.

| Property | What it sets |
| --- | --- |
| Parameter | The parameter which value is applied to all audio objects. |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Set** ['m', 'In: Value'] | Sets a parameter to a specific value. |
|  |  |
