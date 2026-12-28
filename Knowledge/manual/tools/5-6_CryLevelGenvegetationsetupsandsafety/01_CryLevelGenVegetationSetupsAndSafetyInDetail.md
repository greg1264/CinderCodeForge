# 5.6 CryLevelGen: vegetation, setups and safety: CryLevelGen: vegetation, setups and safety: in detail
tags: crylevelgen, vegetation, setups, and, safety, tools, svfire, manual, cryengine
about: The Vegetation tab writes engine vegetation, not objects.
status: reference (svfire manual v48)
---
## 5.6 CryLevelGen: vegetation, setups and safety: in detail
The Vegetation tab writes **engine vegetation**, not objects. The engine grows plants from the terrain layers you name here when the level loads, so a whole map of grass costs nothing per plant. Paint the layers first (Terrain tab), then choose which layers each plant grows on.

| Column | Meaning |
| --- | --- |
| CGF path | The plant or tree model. Use Add .cgf... |
| Terrain layers | Click the cell and tick which painted layers it grows on. Nothing grows until at least one layer is ticked and actually painted; the log says so if not. |
| Spacing | Metres between plants, so **lower is denser**. Grass 0.5 to 2, scrub 2 to 5, forest 8 to 15, single large trees 20 to 40. |
| Size, Size var | Base scale (1 is the model's own size) and random variation. 0.3 gives a natural spread. |
| Elev from / to | Height range in metres. Keep the bottom above the water level. |
| Slope from / to | Degrees. Raise the first to keep a plant off flat ground; lower the second to keep it off cliffs. |
| Tilt | Lean towards the slope. 0 stands upright, right for trees; raise it for grass that follows the ground. |
| Bending | Wind sway. 0 is rigid. |
| Rand rot | Random spin about the vertical. |
| Shadow | Casts shadows. Expensive across a dense field; consider off for grass. |
| Merged | Merged into the terrain for cheaper drawing, but plants stop being individual objects. |

The tool warns when a plant's layer covers less than half a percent of the map, because vegetation on a barely painted layer is invisible however dense it is. Plants the tool writes are tagged so it can find them again; vegetation you set up in Sandbox is left alone.
