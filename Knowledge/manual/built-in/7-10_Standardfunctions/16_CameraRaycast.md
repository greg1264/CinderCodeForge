# 7.10 Standard functions: Camera, Raycast
tags: standard, functions, built-in, svfire, manual, cryengine
about: Camera, Raycast: Node and pins, GetCurrentCamera, GetRotation, GetTransform, ScreenToWorld, Node and pins, RayCast
status: reference (svfire manual v48)
---
### Camera

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **GetCurrentCamera** ['m', 'Out: Camera'] | Gets the currently active view camera. |
| **GetRotation** ['m', 'In: Camera'] ['m', 'Out: Rotation'] | Gets the specified camera's view rotation. |
| **GetTransform** ['m', 'In: Camera'] ['m', 'Out: Transform'] | Gets the specified camera's transform. |
| **ScreenToWorld** ['m', 'In: Screen'] ['m', 'Out: World'] | Unprojects screen-space coordinates to world-space. |


### Raycast

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **RayCast** ['m', 'In: Origin, Direction'] ['m', 'Out: Hit, Position, Normal, Entity Id'] | Casts a ray through the world's physical grid. |
| **RayCastFromScreen** ['m', 'In: Screen, Max Distance'] ['m', 'Out: Hit, Position, Normal, Entity Id'] | Casts a ray through the world's physical grid. |
