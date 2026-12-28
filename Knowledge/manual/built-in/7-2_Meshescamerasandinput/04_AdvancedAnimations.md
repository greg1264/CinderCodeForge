# 7.2 Meshes, cameras and input: Advanced Animations
tags: meshes, cameras, and, input, built-in, svfire, manual, cryengine
about: Exposes playback of more advanced animations going through the Mannequin systems.
status: reference (svfire manual v48)
---
### Advanced Animations
Exposes playback of more advanced animations going through the Mannequin systems.
**C++:** Cry::DefaultComponents::CAdvancedAnimationComponent, in <DefaultComponents/Geometry/AdvancedAnimationComponent.h>.

| Property | What it sets |
| --- | --- |
| Type | Determines the behavior of the static mesh. |
| Character | Determines the character to load. |
| Material | Specifies the override material for the selected object. |
| Rendering Settings | Settings for the rendered representation of the component. |
| Animation Database | Path to the Mannequin .adb file. |
| Default Scope Context Name | Default Mannequin scope settings. |
| Animation Driven Motion | Whether or not to use root motion in the animations. |
| Use Ground Alignment | Enables adjustment of leg positions to align to the ground surface. |
| Physics | Physical properties for the object, only used if a simple physics or character controller is applied to the entity. |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **ActivateContext** ['m', 'In: Context Name'] | Activates a Mannequin context. |
|  |  |
| **QueueFragment** ['m', 'In: Fragment Name'] | Queues a Mannequin fragment for playback. |
|  |  |
| **SetTag** ['m', 'In: Tag Name, Set'] | Sets a Mannequin tag's state to true or false. |
|  |  |
| **SetMotionParameter** ['m', 'In: Motion Parameter, Value'] | Sets a motion parameter to affect a blend space. |
|  |  |
| **SetType** ['m', 'In: Type'] | Changes the type of the object. |
|  |  |
