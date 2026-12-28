# 5.21 Engine change: GPU grass: Engine files
tags: engine, change, gpu, grass, tools, svfire, manual, cryengine
about: Build: new files, so CMake (Configure, Generate) on the engine solutions folder, then build the whole engine solution (a CryCommon header changed).
status: reference (svfire manual v48)
---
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
