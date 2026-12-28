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
