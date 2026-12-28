# 5.21 Engine change: GPU grass: Engine change: GPU grass: in detail
tags: engine, change, gpu, grass, tools, svfire, manual, cryengine
about: Auto Merged vegetation, painted and from terrain layers, is collected per type and uploaded only when it changes.
status: reference (svfire manual v48)
---
## 5.21 Engine change: GPU grass: in detail
Auto Merged vegetation, painted and from terrain layers, is collected per type and uploaded only when it changes. Every frame a compute pass culls by distance and view and picks the LOD, then the GBuffer draws each LOD with one indirect draw. The CPU never touches a blade, which was the old limit (about 1 ms per 1,000 draw calls).

| e_GpuGrass | Mode | What it does |
| --- | --- | --- |
| **0** | off | Default: the stock CPU merged meshes and layer vegetation. |
| **1** | on | GPU grass. |
| **2** | on + stats | Adds the GPU grass and Renderer lines on screen. |
| **3** | test | No GPU culling, every instance at LOD0. Slow: only for finding faults. |
