# 6.2 Player and camera: Local Camera Pitch
tags: player, and, camera, node-reference, svfire, manual, cryengine
about: C++: CLocalCameraPitchComponent, in GameTokenSchematyc/GameTokenSchematyc.h.
status: reference (svfire manual v48)
---
### Local Camera Pitch
**C++:** CLocalCameraPitchComponent, in GameTokenSchematyc/GameTokenSchematyc.h. Get it with GetComponent<CLocalCameraPitchComponent>() on the entity that has it.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Apply Mouse Y** ['m', 'In: Mouse Y'] ['m', 'Out: Pitch Degrees'] | Adds Mouse Y to this entity's local Camera Component pitch and clamps it to the component limits. |
|  |  |
| **Reset Local Camera Pitch** ['m', 'No pins'] | Returns the local camera pitch to Start Pitch after a teleport or respawn. |
|  |  |
| **Get Camera Aim Origin** ['m', 'Out: Origin'] | World point the aim ray starts from. |
|  |  |
| **Get Camera Aim Direction** ['m', 'Out: Direction'] | World forward axis of the camera; the ray under a centred crosshair, including character yaw and camera pitch. |
|  |  |
| **Set Camera Pitch Limits** ['m', 'In: Minimum, Maximum'] | Changes how far up and down the camera can look; re-clamps the current pitch straight away. |
|  |  |
| **Get Camera Pitch Degrees** ['m', 'Out: Pitch Degrees'] | Current local camera pitch in degrees. |
|  |  |
| **Set Camera Pitch Sensitivity** ['m', 'In: Sensitivity'] | Degrees per unit of mouse Y, e.g. from an options slider. Back to the Properties value when game mode ends. |
|  |  |
| **Get Camera Pitch Sensitivity** ['m', 'Out: Sensitivity'] | Current Sensitivity. |
|  |  |
| **Set Camera Pitch Invert Y** ['m', 'In: Invert Y'] | Reverses the vertical mouse direction. Back to the Properties value when game mode ends. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Get Camera Pitch Invert Y** ['m', 'Out: Invert Y'] | Current Invert Y. |
|  |  |
| **Get Camera Pitch Minimum** ['m', 'Out: Minimum'] | Current Minimum. |
|  |  |
| **Get Camera Pitch Maximum** ['m', 'Out: Maximum'] | Current Maximum. |
|  |  |
