# 5.21 Engine change: GPU grass: Vegetation settings that matter
tags: engine, change, gpu, grass, tools, svfire, manual, cryengine
about: The poly counter shows about half: grass drawn by the GPU never reaches the CPU counter.
status: reference (svfire manual v48)
---
### Vegetation settings that matter

| Setting | With GPU grass |
| --- | --- |
| **Auto Merged** | Ticked = goes to the GPU. Layer groups go at any triangle count. |
| **Lod Dist Ratio** | Backwards: HIGHER = cheaper LOD sooner (switch at about 20 x model size / ratio). |
| **Max View Dist Ratio** | Normal: lower = the grass ends closer. |
| **Not used** | Sprite Dist Ratio, Use Sprites, Use Instancing. |


> **Common Mistake**
> A changed ratio does nothing: GPU grass doesn't pick it up by itself. Type e_GpuGrass 0, then 2, to rebuild.

The poly counter shows about half: grass drawn by the GPU never reaches the CPU counter. FPS and draw calls are the real measure. e_ProcVegetationHidden still hides layer grass by model name.
