# 5.4 CryLevelGen: models
tags: crylevelgen, models, tools, svfire, manual, cryengine
about: Scatter models by rule: trees, rocks, buildings.
status: reference (svfire manual v48)
---

# 5.4 CryLevelGen: models
Scatter models by rule: trees, rocks, buildings.

> **Quick start**
> 1. **Add .cgf...** and pick a model.
> 2. Pick **Placed as**: Brush for scatter, StaticMeshEntity for props.
> 3. Set **Count** and **Radius** (about half the model's width).
> 4. Set slope and height limits. Add **Flatten r** for buildings.
> 5. Generate.


> **Tip**
> Tick **Replace previously generated objects** to re-run without touching what you placed by hand.


> **Common Mistake**
> A big Radius with a high Count places fewer than asked. The log says how many fell short.


### It works if…

**It works if…**
- Trees sit on gentle slopes, buildings on flat pads.

*Every setting and node is on the next pages: "5.4 CryLevelGen: models: in detail".*

## 5.4 CryLevelGen: models: in detail
Each row is one model plus the rules for scattering it. **Add .cgf...** scans the project's assets folder. Placement tries random positions, throws away any that break a rule or land too close to something already placed, and stops when it reaches the count or runs out of tries. If it falls short, the log says so. **What do these mean?** opens a short explanation of every column.

| Placed as | When to use it |
| --- | --- |
| Brush | Scatter: trees, rocks, clutter. Lightweight, and never gets physics, so it cannot fall over. |
| StaticMeshEntity | Props you intend to add components to later. Heavier per object, so avoid it for anything numbering in the thousands. |


| Column | Meaning |
| --- | --- |
| Count | How many to attempt. You may get fewer if the map fills up. |
| Radius m | Minimum spacing: no two objects end up closer than their radii combined. Roughly half the model's width. A large radius with a high count is the usual reason a run places fewer than asked. |
| Min / Max slope | Degrees of ground steepness. Trees about 0 to 30, buildings 0 to 5; 0 to 90 turns the filter off. |
| Min / Max Z | Terrain height in metres. Keep Min Z above the water level to stay out of the sea. |
| Scale min / max | Random size range. 0.8 to 1.2 looks natural without looking wrong. |
| Sink m | Pushes the model into the ground. Hides flat bases and floating rocks. |
| Flatten r | Levels the ground in a disc of this radius around each one. 0 leaves the ground alone, which is right for trees. |
| Blend m | How far past that disc the ground eases back. About 10 reads as a clearing; 0 gives a hard shelf. |
| Rigid body | StaticMeshEntity only. Adds physics. Leave it off for scenery, or trees topple on load. |
| Random yaw | Random spin about the vertical. Off when facing matters, as with signs. |
| Veg | Density comes from **Per m2** instead of Count, so the number scales with the matching ground. |
| Layers | Terrain layer ids this may be placed on, for example 0,2. Blank means anywhere. |
| Per m2 | With Veg ticked: how many per square metre of matching ground. |
| Tilt to ground | Leans each one onto the slope. Right for grass and rocks, wrong for trees. |


### Starting points

| Trees | Rocks | Buildings |
| --- | --- | --- |

Placed as Brush Brush StaticMeshEntity
Radius m 4 3 30
Max slope 30 45 5
Scale min / max 0.8 / 1.2 0.7 / 1.4 1 / 1
Sink m 0.2 0.3 0
Flatten r 0 0 25
Generated objects are named with a **-genN** suffix. With **Replace previously generated objects** ticked, running again removes only those and leaves anything you placed by hand alone.
Models placed with Veg ticked are still ordinary objects, one each, and are capped at 100,000 per row. For grass and dense ground cover use the Vegetation tab instead (chapter 5.6), which costs almost nothing per plant.

