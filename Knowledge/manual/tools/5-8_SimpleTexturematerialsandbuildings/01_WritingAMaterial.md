# 5.8 Simple Texture: materials and buildings: Writing a material
tags: simple, texture, materials, and, buildings, tools, svfire, manual, cryengine
about: Tick Also write a material (.mtl) and the export writes a material next to the textures, with paths relative to the project's Assets folder.
status: reference (svfire manual v48)
---
## 5.8 Simple Texture: materials and buildings: in detail

### Writing a material
Tick **Also write a material (.mtl)** and the export writes a material next to the textures, with paths relative to the project's Assets folder. If the export folder is not inside a project's Assets, the textures are still written but the material is skipped, and the checker says why.

| Material type | Shader | Use it for |
| --- | --- | --- |
| Object: rocks, walls, props | Illum | Assign in the Material Editor, or drag onto a mesh. |
| Terrain layer | Terrain.Layer | Set as a layer's material in the Terrain Editor. |


| Setting | Meaning |
| --- | --- |
| Surface type | Footsteps and bullet impacts. Read from the project's own surface types. |
| Tiling | Repeats per unit. Defaults: 1 for objects, 0.3 for terrain, as in the project's terrain materials. |
| Reflectance | 0.01 to 0.04 for ground, stone and brick. |
| Parallax from height (POM) | Uses the height map for depth. Needs **Also export height**. |
| The format was matched against the project's own materials. Detail decals, blend layers, emissive and alpha are not written; add them in the Material Editor, and Sandbox keeps everything else as written. |  |
