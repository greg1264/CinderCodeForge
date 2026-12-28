# 5.21 Engine change: GPU grass
tags: engine, change, gpu, grass, tools, svfire, manual, cryengine
about: Grass the graphics card culls and draws by itself: a couple of draw calls for a whole field instead of thousands. Switched with the console 
status: reference (svfire manual v48)
---
# 5.21 Engine change: GPU grass
Grass the graphics card culls and draws by itself: a couple of draw calls for a whole field instead of thousands. Switched with the console variable e_GpuGrass.

> **Quick start**
> 1. Install the engine change (Cry3DEngine, renderer, a CryCommon header, Engine/Shaders). CMake, then build the engine solution.
> 2. Vegetation panel: tick **Auto Merged** on the grass groups, painted or terrain layer. Leave trees unticked.
> 3. Console: **e_GpuGrass 2**. The grass moves to the GPU and a stats line shows top left.
> 4. Compare in Simple Render (5.19): e_GpuGrass 0, then 2, at the same spot.
> 5. Keep it: **e_GpuGrass 1** (no stats), or add it to console_variables in Game.cryproject.


> **Tip**
> The layout is the same both ways: same spots, thinning and random numbers. Switching refills the layer sectors, so an A/B test is fair.


> **Common Mistake**
> The log says "[GpuGrass] Renderer has no GPU grass support": you run DX12, or Engine/Shaders is the old one. Grass then stays on the CPU path.


### It works if…

**It works if…**
- The stats line counts types, instances, painted areas + layer sectors and draws.
- The Renderer line shows drawn = compiled, skipped 0, culling ran.
- Draw calls drop and the stutter in grassy places is gone.

*Every setting and limit is on the next pages: "5.21 Engine change: GPU grass: in detail".*
