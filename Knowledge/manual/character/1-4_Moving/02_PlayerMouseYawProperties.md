# 1.4 Moving: Player Mouse Yaw properties
tags: moving, character, svfire, manual, cryengine
about: Player Mouse Yaw properties: Property, Sensitivity, Invert, Enabled, Automatic Input, Drive Camera Pitch, Yaw Only
status: reference (svfire manual v48)
---
### Player Mouse Yaw properties

| Property | Meaning |
| --- | --- |
| Sensitivity | Yaw degrees applied per unit of mouse X. |
| Invert | Reverses the horizontal direction. |
| Enabled | Turns mouse yaw off without removing the component. |
| Automatic Input | The component listens for mouse X itself. With this on, no graph wiring is needed for turning at all. |
| Drive Camera Pitch | Raw mouse Y is passed straight to the Local Camera Pitch component on the same entity. |
| Yaw Only | Rebuilds the body rotation from its Z angle alone, so body tilt from a slope or a collision can never reach the camera. |
| Action Map | Automatic yaw pauses while this action map is disabled, so the mouse stops turning the player while a menu is open. |
