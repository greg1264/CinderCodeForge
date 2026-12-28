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

## 5.21 Engine change: GPU grass: in detail
Auto Merged vegetation, painted and from terrain layers, is collected per type and uploaded only when it changes. Every frame a compute pass culls by distance and view and picks the LOD, then the GBuffer draws each LOD with one indirect draw. The CPU never touches a blade, which was the old limit (about 1 ms per 1,000 draw calls).

| e_GpuGrass | Mode | What it does |
| --- | --- | --- |
| **0** | off | Default: the stock CPU merged meshes and layer vegetation. |
| **1** | on | GPU grass. |
| **2** | on + stats | Adds the GPU grass and Renderer lines on screen. |
| **3** | test | No GPU culling, every instance at LOD0. Slow: only for finding faults. |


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

### Limits (v1)
- DX11 only.
- No grass shadows, no bending when walked through (wind works), no terrain colour blending.
- GPU grass has no physics and isn't Pickable. Trees are unchanged.
- At most 32 grass types; LODs past LOD3 use LOD3.
- A layer sector built or dropped re-uploads that grass type: flying fast may hitch.


### Engine files

| Part | Files |
| --- | --- |
| **Shaders** | RunTime.ext (flag GPU_INSTANCING), HWScripts/CryFX/ModificatorVT.cfi, new GpuGrass.cfx, Shaders/CMakeLists.txt. |
| **CryCommon** | New CryRenderer/IGpuGrass.h. |
| **Renderer** | Indirect draw in DeviceCommandList, CompiledRenderObject, new GraphicsPipeline/GpuGrass (a stage before GBuffer), GraphicsPipeline.h, StandardGraphicsPipeline.cpp, Shader.h, ShaderCore.cpp, Renderer.cpp, CMakeLists. |
| **Cry3DEngine** | cvars, merged mesh files, new GpuGrassManager, terrain_node.cpp, terrain.cpp, CMakeLists. |


> **Common Mistake**
> Grass draws nowhere, or all stacked at the world centre: an old RunTime.ext. A new shader flag must list every shader type it is used in (ZVS for the GBuffer) under Precache.

Build: new files, so CMake (Configure, Generate) on the engine solutions folder, then build the whole engine solution (a CryCommon header changed). Restart Sandbox so the shaders recompile.

