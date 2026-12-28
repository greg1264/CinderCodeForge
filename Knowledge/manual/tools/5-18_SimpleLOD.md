# 5.18 Simple LOD
tags: simple, lod, tools, svfire, manual, cryengine
about: Finds the models that cost the most when they never switch LOD, and makes LOD files for them. A Sandbox pane: Tools > Simple LOD.
status: reference (svfire manual v48)
---

# 5.18 Simple LOD
Finds the models that cost the most when they never switch LOD, and makes LOD files for them. A Sandbox pane: Tools > Simple LOD.

> **Quick start**
> 1. Open the level. **Tools > Simple LOD**, **Audit** tab, **Refresh**.
> 2. Sort by **Worst case** (LOD0 triangles x copies). Red rows first.
> 3. Pick a row with no LODs, press **Make LODs...**: the **Generate LODs** tab opens with it.
> 4. Look at the preview and the Result column, then **Save LOD files**.
> 5. Back in the Audit tab, **Refresh**: the model now shows its LODs.


> **Tip**
> The audit only reads the level, it changes nothing. Save report... writes the whole list as a .csv for Excel or LibreOffice.


> **Common Mistake**
> LOD ratio works backwards: a HIGHER LodRatio switches LODs SOONER (closer to the camera). The LOD ratio column tooltip says so too.


### It works if…

**It works if…**
- The Audit lists vegetation, brushes and entity meshes with their LODs.
- Save LOD files writes <name>_lod1.cgf... next to the model.
- The model's own .cgf never changes.

*Every column and setting is on the next pages: "5.18 Simple LOD: in detail".*

## 5.18 Simple LOD: in detail
Why: big forests run because nearly every far tree is a low LOD, a sprite or culled. One model with 40,000 triangles and no LODs, placed a hundred times, costs more than the whole forest.

### Audit tab

| Column | What it shows |
| --- | --- |
| **Copies** | In the level now. Terrain-layer vegetation only counts where it is spawned. |
| **LODs, Triangles per** **LOD** | How many LODs, and the triangles of each, LOD0 first. |
| **LOD switch** | Where each LOD hands over to the next, on the first copy. |
| **View dist, Draw calls** | Where the first copy stops drawing; draw calls per copy. |
| **Sprites, Batching** | Vegetation sprites; Auto Merged, Instancing or none. |
| **LOD ratio** | Vegetation: the group's LodDistRatio. Brushes and entities: LodRatio. |
| **Worst case** | LOD0 triangles x copies: the cost if nothing ever switched LOD. |

Show, Hide OK models and Filter by name trim the list. Under it: LOD bars, and the findings with a "What to do" line each, for example "LOD switch past view distance".

### Generate LODs tab

| Setting | What it does |
| --- | --- |
| **Model**, **Load** | A .cgf inside your project's Assets folder. Make LODs... fills it in. |
| **LODs to make** | LOD0 + up to 5. Each % is of LOD0's triangles; about half per step. |
| **Result, Error** | Triangles it really got; how far the surface moved (share of the model). |
| **Protect UVs and shading** | UV seams and normals count too. Keep on. |
| **Lock open edges** | Keeps outlines of open surfaces. On many-piece models it stops the reduction: leave off there. |
| **Remove small pieces** | Lets far LODs drop bolts, twigs and single leaves. |
| **Hide small parts** | Multi-part models: parts below that size leave the far LODs. |


### Saving
**Save LOD files** writes <name>_lod1.cgf and up next to the model. Older LOD files become .bak, and the model reloads so the level shows the new LODs. Refresh the Audit tab to see them.

> **Common Mistake**
> Load refuses the model: it must be inside Assets, have no dot in its name before .cgf, and not be a compound, skinned or already-LODed model. The status line says which.

Build: new Sandbox plugin EditorSimpleLOD (with meshoptimizer inside it). After unzipping: CMake (Configure, Generate) on the engine solutions folder, reload, build EditorSimpleLOD.

