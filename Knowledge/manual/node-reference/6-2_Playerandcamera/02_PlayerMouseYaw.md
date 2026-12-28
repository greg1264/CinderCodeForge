# 6.2 Player and camera: Player Mouse Yaw
tags: player, and, camera, node-reference, svfire, manual, cryengine
about: C++: CPlayerMouseYawComponent, in GameTokenSchematyc/GameTokenSchematyc.h.
status: reference (svfire manual v48)
---
### Player Mouse Yaw
**C++:** CPlayerMouseYawComponent, in GameTokenSchematyc/GameTokenSchematyc.h. Get it with GetComponent<CPlayerMouseYawComponent>() on the entity that has it.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Apply Mouse X To Character Yaw** ['m', 'In: Mouse X'] ['m', 'Out: Applied Degrees'] | Optional manual input node; Automatic Input on the component normally handles Mouse X without graph wiring. |
|  |  |
| **Apply Mouse Y To Camera Pitch** ['m', 'In: Mouse Y'] ['m', 'Out: Pitch Degrees'] | Optional manual node; Drive Camera Pitch normally routes Mouse Y to Local Camera Pitch without graph wiring. |
|  |  |
| **Set Mouse Yaw Options** ['m', 'In: Sensitivity, Invert, Enabled'] | Sensitivity, Invert and Enabled in one node. Back to the Properties values when game mode ends. |
|  |  |
| **Get Character Forward Direction** ['m', 'Out: Direction'] | Returns the owning character's live horizontal forward direction after mouse yaw. |
|  |  |
| **Get Character Right Direction** ['m', 'Out: Direction'] | Returns the owning character's live horizontal right direction after mouse yaw. |
|  |  |
| **Build Character Move Direction** ['m', 'In: Forward Amount, Right Amount'] ['m', 'Out: Direction'] | Combines forward/back and right/left amounts into a normalized direction using current character yaw. |
|  |  |
| **Set Mouse Yaw Sensitivity** ['m', 'In: Sensitivity'] | Yaw degrees per unit of mouse X, e.g. from an options slider. Back to the Properties value when game mode ends. |
|  |  |
| **Get Mouse Yaw Sensitivity** ['m', 'Out: Sensitivity'] | Current Sensitivity. |
|  |  |
| **Set Mouse Yaw Invert** ['m', 'In: Invert'] | Reverses the horizontal mouse direction. Back to the Properties value when game mode ends. |
|  |  |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Get Mouse Yaw Invert** ['m', 'Out: Invert'] | Current Invert. |
|  |  |
