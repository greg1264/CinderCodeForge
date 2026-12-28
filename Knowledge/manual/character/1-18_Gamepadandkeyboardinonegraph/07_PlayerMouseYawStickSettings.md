# 1.18 Gamepad and keyboard in one graph: Player Mouse Yaw: stick settings
tags: gamepad, and, keyboard, one, graph, character, svfire, manual, cryengine
about: Every Set lasts until game mode ends, then the Properties value comes back (chapter 3.16).
status: reference (svfire manual v48)
---
### Player Mouse Yaw: stick settings

| Property | What it does |
| --- | --- |
| Stick Look | Right stick turns and looks. Default on. |
| Stick Yaw Speed | Degrees per second at full right-stick X. Default 180. |
| Stick Pitch Speed | Camera degrees per second at full right-stick Y. Needs Drive Camera Pitch. Default 120. |
| Stick Dead Zone | Stick values below this (0 to 1) are ignored, so a stick that drifts does not turn the view. Default 0.15. |


| Node and pins | What it does |
| --- | --- |
| **Set / Get Stick Look** ['m', 'In / Out: Enabled'] | Turns stick look on or off, e.g. from an options page. |
| **Set / Get Stick Yaw Speed** ['m', 'In / Out: Speed'] | Turn speed, e.g. from an options slider. |
| **Set / Get Stick Pitch Speed** ['m', 'In / Out: Speed'] | Camera pitch speed. |
| **Set / Get Stick Dead Zone** ['m', 'In / Out: Dead Zone'] | 0 to 0.95. |
| **Get Right Stick X / Y** ['m', 'Out: X / Y'] | The live right stick after the dead zone, -1 to 1. Up is positive. |

Every Set lasts until game mode ends, then the Properties value comes back (chapter 3.16).
