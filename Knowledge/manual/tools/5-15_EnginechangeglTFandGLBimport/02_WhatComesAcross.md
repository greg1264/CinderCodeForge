# 5.15 Engine change: glTF and GLB import: What comes across
tags: engine, change, gltf, and, glb, import, tools, svfire, manual, cryengine
about: What comes across: Part, Meshes, Materials, Skeleton and skin, Animations, Axes and size, File names
status: reference (svfire manual v48)
---
### What comes across

| Part | What happens |
| --- | --- |
| Meshes | Triangles, normals (made when the file has none), the first UV set, one material slot per part. |
| Materials | Base colour and its texture, normal map. Textures packed inside a .glb are written next to the FBX copy as <name>_<image>.png. |
| Skeleton and skin | Every joint and weight. The rest pose is the bind pose. A turned top joint (Mesh2Motion's root) gets an unturned SkeletonRoot joint above it. |
| Animations | Each glTF animation becomes a clip: <file>_<animation>.caf, spaces turned into _ (Idle Alert -> Idle_Alert). Keys every 1/30 s plus every original key; step keys stay steps. |
| Axes and size | Written already in CRYENGINE axes (Z up, front -Y) and metres, so the importer turns nothing. |
| File names | Made safe: exported-model(3).glb gives exported-model_3.fbx and clips named after it. |
| Left out | Morph targets, vertex colours, a second UV set, cameras, lights. The summary lists them under Left out of glTF files. |
