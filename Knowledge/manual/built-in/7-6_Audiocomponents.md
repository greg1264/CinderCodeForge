# 7.6 Audio components
tags: audio, components, built-in, svfire, manual, cryengine
about: The engine's audio system components. svfire plays its sounds with Simple Audio instead (chapter 1.9).
status: reference (svfire manual v48)
---

# 7.6 Audio components
The engine's audio system components. svfire plays its sounds with Simple Audio instead (chapter 1.9).

> **Quick start**
> 1. Sound on an entity: Trigger, with Play set to an audio trigger made in the Audio Controls Editor.
> 2. Play and Stop are its nodes; Finished fires when it ends.
> 3. Hearing: one Listener, usually on the player or the camera.
> 4. Parameter, SwitchState and Setting change how the audio objects on the entity play.
> 5. C++: namespace Cry::Audio::DefaultComponents, headers under <DefaultComponents/Audio/...>.


> **Tip**
> svfire uses miniaudio through Simple Audio, which needs no Audio Controls Editor setup. These components are here so the engine's side is covered too.


> **Common Mistake**
> Expecting most of these in Sandbox's Add Component list. Area, DefaultTrigger, Multi-Listener, Occlusion, Parameter, Preload, SwitchState, Setting and Velocity Tracking are hidden there; add them in the Schematyc editor.


### It works if…

**It works if…**
- The trigger plays when Play runs.
- Finished fires when it ends.

*Every setting and node is on the next pages: "7.6 Audio components: in detail".*

## 7.6 Audio components: in detail
These belong to the engine's audio system (CryAudio), set up with the Audio Controls Editor. Their C++ namespace is Cry::Audio::DefaultComponents.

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


### SwitchState
Allows for setting a switch state on all audio objects created by the component this component is attached to.
(not in Sandbox's Add Component list: add it in the Schematyc editor or from code)
**C++:** Cry::Audio::DefaultComponents::CSwitchStateComponent, in <DefaultComponents/Audio/SwitchStateComponent.h>.

| Property | What it sets |
| --- | --- |
| SwitchState | The switch state which value is applied to all audio objects. |
| Set | Sets the switch to the specific state. |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Set** ['m', 'No pins'] | Sets the switch to the state in the component's properties. |
|  |  |


### Setting
Allows to load and unload a setting. (not in Sandbox's Add Component list: add it in the Schematyc editor or
from code)
**C++:** Cry::Audio::DefaultComponents::CSettingComponent, in <DefaultComponents/Audio/SettingComponent.h>.

| Property | What it sets |
| --- | --- |
| Setting | The setting which gets loaded or unloaded. |
| Load | Loads the setting. |
| Unload | Unloads the setting. |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Load** ['m', 'No pins'] | Loads the setting. |
|  |  |
| **Unload** ['m', 'No pins'] | Unloads the setting. |
|  |  |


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


### Velocity Tracking
Used to toggle absolute or relative velocity tracking. (not in Sandbox's Add Component list: add it in the
Schematyc editor or from code)
**C++:** Cry::Audio::DefaultComponents::CVelocityComponent, in <DefaultComponents/Audio/VelocityComponent.h>.

| Property | What it sets |
| --- | --- |
| Track Absolute Velocity | If enabled calculates the absolute velocity of the object. |
| Track Relative Velocity | If enabled calculates the relative velocity of the object. |


