# 5.15 Engine change: glTF and GLB import: Size and facing, Animations only, and Skin from
tags: engine, change, gltf, and, glb, import, tools, svfire, manual, cryengine
about: - At scale 1 the Mesh2Motion fox is 1.7 m tall and 3.6 m long.
status: reference (svfire manual v48)
---
### Size and facing
- At scale 1 the Mesh2Motion fox is 1.7 m tall and 3.6 m long. A real fox is about 0.3 of that: scale the Animated Mesh.
- Measure the facing in your level. The svfire fox uses Animated Mesh rotation Z 180 and Navigator Facing Yaw Offset 0.
- Animal setup and the Animal Brain: chapter 1.22.


### Animations only, and Skin from
A glTF with bones and animation but no skinned mesh (an animation pack) needs **Skin from** in Batch Animation Import, set to the character's own .glb, .gltf or .fbx. Bone names match even when three.js dropped the dots (Spine_2.001 = Spine_2001). **In place** holds the hips where they start, as for Mixamo packs (chapter 5.11).
