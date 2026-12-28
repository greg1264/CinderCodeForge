# 5.1 CryLevelGen: getting started: Verify orientation
tags: crylevelgen, getting, started, tools, svfire, manual, cryengine
about: Terrain is stored as a flat array, and which way its rows run was measured rather than documented.
status: reference (svfire manual v48)
---
### Verify orientation
Terrain is stored as a flat array, and which way its rows run was measured rather than documented. Verify orientation writes two unmistakable test shapes at known positions and tells you where to look.

| Marker | Shape | Expected position |
| --- | --- | --- |
| Spike | Tall and narrow, about 200 m | One quarter across, three quarters up |
| Dome | Low and wide, about 112 m | Three quarters across, one quarter up |
| The exact coordinates are printed to the log. Open the level and check both markers. If they are swapped, tick **Transpose X/Y (only if Verify says so)** and run it again. Once it is right you never touch it again for that project. |  |  |

A transposed axis is invisible in ordinary use: randomly scattered trees look right either way. You would only find out when a road or fence you drew landed in the wrong place, by which point the cause is far from obvious.
