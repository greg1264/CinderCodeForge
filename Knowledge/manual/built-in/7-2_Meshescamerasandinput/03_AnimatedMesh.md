# 7.2 Meshes, cameras and input: Animated Mesh
tags: meshes, cameras, and, input, built-in, svfire, manual, cryengine
about: A component containing a simple mesh that can be animated.
status: reference (svfire manual v48)
---
### Animated Mesh
A component containing a simple mesh that can be animated.
**C++:** Cry::DefaultComponents::CAnimatedMeshComponent, in <DefaultComponents/Geometry/AnimatedMeshComponent.h>.

| Property | What it sets |
| --- | --- |
| Type | Determines the behavior of the static mesh. |
| File | Determines the animated mesh to load. |
| Material | Specifies the override material for the selected object. |
| Rendering Settings | Settings for the rendered representation of the component. |
| Use Raw Animation Name | Specifies whether the default animation is specified as a file or a raw animation name. |
| Default Animation | Specifies the animation we want to play by default. |
| Loop Default | Whether or not to loop the default animation. |
| Default Animation Speed | Speed at which to play the default animation. |
| Physics | Physical properties for the object, only used if a simple physics or character controller is applied to the entity. |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **PlayAnimation** ['m', 'In: Animation File, Looped'] | Plays a low-level animation file on the animated mesh. |
|  |  |
| **PlayAnimationByName** ['m', 'In: Raw Animation Name, Looped'] | Plays a low-level animation on the animated mesh by using the raw animation name. |
|  |  |
| **SetPlaybackSpeed** ['m', 'In: Speed'] | Sets the speed at which animations are played. |
|  |  |
| **SetPlaybackWeight** ['m', 'In: Weight'] | Sets the weight at which animations are played. |
|  |  |
| **SetLayer** ['m', 'In: Layer'] | Sets the layer at which animations are played. |
|  |  |
| **SetType** ['m', 'In: Type'] | Changes the type of the object. |
|  |  |
