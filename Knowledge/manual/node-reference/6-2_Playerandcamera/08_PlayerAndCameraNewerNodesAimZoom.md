# 6.2 Player and camera: Player and camera: newer nodes, Aim Zoom, Player Mouse Yaw: gamepad stick
tags: player, and, camera, node-reference, svfire, manual, cryengine
about: Nodes added since this chapter was written.
status: reference (svfire manual v48)
---
## 6.2 Player and camera: newer nodes
Nodes added since this chapter was written. Set nodes go back to the Properties value when game mode ends.

### Aim Zoom

| Node and pins | What it does |
| --- | --- |
| **Start Zoom / Stop Zoom / Toggle Zoom** | Zooms in or out, the same as holding right mouse. |
| **Is Zoomed** ['m', 'Out: Zoomed'] | True from the moment zoom is asked for until it is released. |
| **Get Zoom Blend** ['m', 'Out: Blend'] | 0 = normal view, 1 = fully zoomed. |


### Player Mouse Yaw: gamepad stick

| Node and pins | What it does |
| --- | --- |
| **Set Stick Look** ['m', 'In: Enabled'] | Right-stick look on or off. |
| **Set Stick Yaw Speed / Set Stick Pitch Speed** ['m', 'In: Speed'] | Degrees per second at full stick, e.g. from an options slider. |
| **Set Stick Dead Zone** ['m', 'In: Dead Zone'] | Stick values below this (0-1) are ignored. |
| **Get Right Stick Y** ['m', 'Out: Y'] | Live right-stick Y after the dead zone, -1 to 1, up positive. |
