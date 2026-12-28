# 5.15 Engine change: glTF and GLB import: glTF import: Mesh2Motion animals
tags: engine, change, gltf, and, glb, import, tools, svfire, manual, cryengine
about: Mesh2Motion (free, CC0) has rigged animals with animation sets: fox, cat, dog, horse, panda and more.
status: reference (svfire manual v48)
---
## 5.15 glTF import: Mesh2Motion animals
Mesh2Motion (free, CC0) has rigged animals with animation sets: fox, cat, dog, horse, panda and more. It exports GLB. These steps take its fox all the way into a level.

| Step | Do this |
| --- | --- |
| 1 | In Mesh2Motion pick the animal and its animations. Export **GLB** with Contents **Default** (mesh, skeleton and animations). |
| 2 | **Batch Mesh Import**: add the .glb, **Import as Skinned meshes (.skin)**, **Save to** a fresh folder such as objects/characters/nfox. |
| 3 | Asset Browser, that folder: import the **<name>.fbx** copy with **Animation** ticked. Out come the .chr, .chrparams, .cdf and one .caf per clip. |
| 4 | **Character Tool**: open the .cdf, turn **Bind Pose** off, play Walk. |
| 5 | Entity: **Animated Mesh** with the .cdf. Leave **Material** empty and **Default Animation** empty. |
