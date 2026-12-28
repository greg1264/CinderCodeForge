# 7.2 Meshes, cameras and input: Mesh
tags: meshes, cameras, and, input, built-in, svfire, manual, cryengine
about: A component containing a simple mesh that can not be animated.
status: reference (svfire manual v48)
---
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
