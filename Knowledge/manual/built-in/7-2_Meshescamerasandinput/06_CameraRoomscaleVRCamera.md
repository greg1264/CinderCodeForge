# 7.2 Meshes, cameras and input: Camera, Roomscale VR Camera
tags: meshes, cameras, and, input, built-in, svfire, manual, cryengine
about: Represents a camera that can be activated to render to screen.
status: reference (svfire manual v48)
---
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
