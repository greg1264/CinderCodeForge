# 6.2 Player and camera: Screen Raycast, Climber
tags: player, and, camera, node-reference, svfire, manual, cryengine
about: From C++: CAimZoomComponent (Components/AimZoom.h), CPlayerMouseYawComponent and CScreenRaycastComponent (GameTokenSchematyc.h), CClimberComponent (Components/C
status: reference (svfire manual v48)
---
### Screen Raycast

| Node and pins | What it does |
| --- | --- |
| **Screen Raycast Action Shoot** | Wire before a shooting raycast: rays pass through plants, brushes and terrain between camera and player. Stays on until Action Use. |
| **Screen Raycast Action Use** | Wire before a use raycast: rays hit everything, near plants included (the default). |


### Climber

| Node and pins | What it does |
| --- | --- |
| **Set Block Action Map** ['m', 'In: Action Map'] | The action map turned off while climbing (default inputbindings). Chapter 1.17. |

From C++: CAimZoomComponent (Components/AimZoom.h), CPlayerMouseYawComponent and CScreenRaycastComponent (GameTokenSchematyc.h), CClimberComponent (Components/Climb.h): the same names as functions.
