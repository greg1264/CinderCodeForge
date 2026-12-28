# 7.2 Meshes, cameras and input
tags: meshes, cameras, and, input, built-in, svfire, manual, cryengine
about: What the player sees and how keys reach the graph: meshes, animation, cameras, Input, child entities and debug drawing.
status: reference (svfire manual v48)
---

# 7.2 Meshes, cameras and input
What the player sees and how keys reach the graph: meshes, animation, cameras, Input, child entities and debug drawing.

> **Quick start**
> 1. A static model: Mesh, with File set to a .cgf. A character: Animated Mesh, with File set to a .cdf.
> 2. A view: Camera. The active one renders; Active ticked makes it active when the entity starts.
> 3. Keys: Input, then one Input::RegisterKeyboardAction per key in the construction graph (chapter 1.2).
> 4. Hear them with On Action Pressed, On Action Released and On Action Changed; Action Name says which.
> 5. C++: #include <DefaultComponents/Geometry/AnimatedMeshComponent.h> and so on, as each heading below shows.


> **Tip**
> Swapping a mesh in code is LoadFromDisk then ResetObject, the same two calls Character Select uses (chapter 3.20). SetObject does both for a Mesh.


> **Common Mistake**
> Registering keys from an Update graph. Register each key once, in the construction graph.


### It works if…

**It works if…**
- On Action Pressed fires with your Action Name when the key goes down.
- The Camera you expect is the one rendering.

*Every setting and node is on the next pages: "7.2 Meshes, cameras and input: in detail".*

## 7.2 Meshes, cameras and input: in detail
These are the components on mplayer that come with the engine (chapter 1.1): Animated Mesh, Camera and Input, plus the other meshes and two helpers.

### Mesh
A component containing a simple mesh that can not be animated.
**C++:** Cry::DefaultComponents::CStaticMeshComponent, in <DefaultComponents/Geometry/StaticMeshComponent.h>.

| Property | What it sets |
| --- | --- |
| Type | Determines the behavior of the static mesh. |
| File | Determines the CGF to load. |
| Material | Specifies the override material for the selected object. |
| Rendering Settings | Settings for the rendered representation of the component. |
| Physics Settings | Physical properties for the object, only used if a simple physics or character controller is applied to the entity. |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **LoadFromDisk** ['m', 'No pins'] | Loads the File property's mesh, ready for ResetObject. |
|  |  |
| **ResetObject** ['m', 'No pins'] | Puts the loaded mesh, and Material if set, on the entity. |
|  |  |
| **SetType** ['m', 'In: Type'] | Changes the type of the object. |
|  |  |
| **SetObject** ['m', 'In: Path, Set Default Mass'] | Loads the .cgf at Path and shows it. Set Default Mass takes mass or density from the file. |
|  |  |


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


### Alembic Mesh
A component containing an alembic mesh.
**C++:** Cry::DefaultComponents::CAlembicComponent, in <DefaultComponents/Geometry/AlembicComponent.h>.

| Property | What it sets |
| --- | --- |
| File | Determines the geom cache file (abc / cbc) to load. |
| Speed | Determines the play speed of the animation. |
| Material | Specifies the override material for the selected object. |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Enable** ['m', 'In: Enable'] | Enables playback of the alembic component. |
|  |  |
| **SetLooping** ['m', 'In: Loop'] | Makes the alembic component loop playback. |
|  |  |
| **IsLooping** ['m', 'Out: Looping'] | Is the alembic component looping playback?. |
|  |  |
| **SetPlaybackTime** ['m', 'In: Time'] | Skips to a certain time in the animation. |
|  |  |
| **GetPlaybackTime** ['m', 'Out: Time'] | Gets the current playback time. |
|  |  |
| **Play** ['m', 'No pins'] | Plays the alembic animation. |
|  |  |
| **Pause** ['m', 'No pins'] | Pauses the alembic animation. |
|  |  |
| **Stop** ['m', 'No pins'] | Stops the alembic animation. |
|  |  |


### Camera
Represents a camera that can be activated to render to screen.
**C++:** Cry::DefaultComponents::CCameraComponent, in <DefaultComponents/Cameras/CameraComponent.h>.

| Property | What it sets |
| --- | --- |
| Type | Method of rendering to use for the camera. Choices: Default, Omnidirectional. |
| Active | Whether or not this camera should be activated on component creation. |
| Near Plane | — |
| Far Plane | — |
| Field of View | — |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Activate** ['m', 'No pins'] | Makes this camera active. |
|  |  |
| **IsActive** ['m', 'Out: IsActive'] | True while this camera is the active one. |
|  |  |


### Roomscale VR Camera
Used for allowing Roomscale Virtual Reality gameplay.
**C++:** Cry::DefaultComponents::VirtualReality::CRoomscaleCameraComponent, in <DefaultComponents/Cameras/VirtualReality/RoomscaleCamera.h>.

| Property | What it sets |
| --- | --- |
| Active | Whether or not this camera should be activated on component creation. |
| Near Plane | — |
| Far Plane | — |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Activate** ['m', 'No pins'] | Makes this camera active. |
|  |  |
| **IsActive** ['m', 'Out: IsActive'] | True while this camera is the active one. |
|  |  |


### Input
Exposes support for inputs and action maps. (not in Sandbox's Add Component list: add it in the Schematyc
editor or from code)
**C++:** Cry::DefaultComponents::CInputComponent, in <DefaultComponents/Input/InputComponent.h>.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **RegisterKeyboardAction** ['m', 'In: Group Name, Name, Input Id, Receive'] ['m', 'Press Events, Receive Release Events,'] ['m', 'Receive Hold Events'] | Registers the action and binds the keyboard input to it. |
|  |  |
| **RegisterMouseAction** ['m', 'In: Group Name, Name, Input Id, Receive'] ['m', 'Press Events, Receive Release Events,'] ['m', 'Receive Hold Events'] | Registers the action and binds the mouse input to it. |
|  |  |
| **RegisterXboxAction** ['m', 'In: Group Name, Name, Input Id, Receive'] ['m', 'Press Events, Receive Release Events,'] ['m', 'Receive Hold Events'] | Registers the action and binds the Xbox input to it. |
|  |  |
| **RegisterPS4Action** ['m', 'In: Group Name, Name, Input Id, Receive'] ['m', 'Press Events, Receive Release Events,'] ['m', 'Receive Hold Events'] | Registers the action and binds the PS4 input to it. |
|  |  |


| Signal and pins | When it is sent |
| --- | --- |
| **On Action Pressed** ['m', 'Pins: Action Name, Value'] | A registered action was pressed (Receive Press Events). |
| **On Action Released** ['m', 'Pins: Action Name, Value'] | A registered action was released (Receive Release Events). |
| **On Action Changed** ['m', 'Pins: Action Name, Value'] | A registered action is held, or its analog value changed (Receive Hold Events). |


### Child Entity
Spawns an entity of the specified type at creation.
**C++:** Cry::DefaultComponents::CChildEntityComponent, in <DefaultComponents/Utilities/ChildEntityComponent.h>.

| Property | What it sets |
| --- | --- |
| Entity Class | Class of the entity we want to spawn. |
| Lock Transformation | Whether to lock the spawned entities transformation to its parent. |
| Ignore Collisions With | Whether to ignore all collisions with the child. |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **GetChildEntityId** ['m', 'Out: EntityId'] | Gets the bound child entity's identifier. |
|  |  |


### Debug Draw
Allows drawing debug information to the screen.
**C++:** Cry::DefaultComponents::CDebugDrawComponent, in <DefaultComponents/Debug/DebugDrawComponent.h>.

| Property | What it sets |
| --- | --- |
| Draw Persistent Text | Whether or not to draw the persistent text to screen. |
| Persistent Text | Persistent text to draw to screen. |
| Persistent Text Color | Color of the text to draw to screen. |
| Scale With Camera Distance | — |
| Persistent View Distance | View distance of the persistent text. |
| Persistent Font Size | Size of the persistent font. |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **DrawSphere** ['m', 'In: Position, Radius, Color, Duration'] | Draws a sphere in the world. |
|  |  |
| **DrawDirection** ['m', 'In: Position, Radius, Direction, Color,'] ['m', 'Duration'] | Draws a direction in the world. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **DrawLine** ['m', 'In: Start Position, End Position, Color,'] ['m', 'Duration'] | Draws a line in the world. |
|  |  |
| **DrawPlanarDisc** ['m', 'In: Position, Inner Radius, Outer Radius,'] ['m', 'Color, Duration'] | Draws a planar disc in the world. |
|  |  |
| **DrawCone** ['m', 'In: Position, Direction, Base Radius,'] ['m', 'Height, Color, Duration'] | Draws a cone in the world. |
|  |  |
| **DrawCylinder** ['m', 'In: Position, Direction, Radius, Height,'] ['m', 'Color, Duration'] | Draws a cylinder in the world. |
|  |  |
| **Draw2DText** ['m', 'In: Text, Size, Color, Duration'] | Draws 2D text onto the screen. |
|  |  |
| **DrawText** ['m', 'In: Text, X, Y, Size, Color, Duration'] | Draws 2D text onto a specific part of the screen. |
|  |  |
| **DrawText3D** ['m', 'In: Text, Position, Size, Color, Duration'] | Draws text in the world. |
|  |  |
| **Draw2DLine** ['m', 'In: Start X, Start Y, End X, End Y, Color,'] ['m', 'Duration'] | Draws a 2D line on the screen. |
|  |  |


