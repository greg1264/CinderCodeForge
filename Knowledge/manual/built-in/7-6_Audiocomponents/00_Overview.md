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
