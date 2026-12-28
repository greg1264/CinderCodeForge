# 7.6 Audio components: SwitchState, Setting
tags: audio, components, built-in, svfire, manual, cryengine
about: Allows for setting a switch state on all audio objects created by the component this component is attached to.
status: reference (svfire manual v48)
---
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
