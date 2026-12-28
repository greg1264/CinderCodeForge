# 7.3 Physics: Local Grid, VR Interaction
tags: physics, built-in, svfire, manual, cryengine
about: Creates a local simulation grid that allows entities to be attached to larger hosts but also be physically simulated within its local environment.
status: reference (svfire manual v48)
---
### Local Grid
Creates a local simulation grid that allows entities to be attached to larger hosts but also be physically simulated within its local environment.
**C++:** Cry::DefaultComponents::CLocalGridComponent, in <DefaultComponents/Physics/LocalGridComponent.h>.

| Property | What it sets |
| --- | --- |
| Number Of Cells X | Number of cells in X dimension. |
| Number Of Cells Y | Number of cells in Y dimension. |
| Cell Size | Grid Cell Dimensions. |
| Height | Height of the grid area. |
| Acceleration Threshold | Minimal host acceleration that is applied to objects inside the grid. |


### VR Interaction
Allows for interacting with objects in VR, picking up things using the controllers.
**C++:** Cry::DefaultComponents::VirtualReality::CInteractionComponent, in <DefaultComponents/Physics/VirtualReality/VirtualRealityInteractionComponent.h>.

| Property | What it sets |
| --- | --- |
| Left Hand Model | — |
| Right Hand Model | — |
| Release On Hold Release | Whether to release the object when the key used to hold is released. |
