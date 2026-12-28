# 5.15 Engine change: glTF and GLB import
tags: engine, change, gltf, and, glb, import, tools, svfire, manual, cryengine
about: Batch Mesh Import and Batch Animation Import take .glb and .gltf files too: Mesh2Motion animals, Khronos samples, Blender exports. No Blende
status: reference (svfire manual v48)
---
# 5.15 Engine change: glTF and GLB import
Batch Mesh Import and Batch Animation Import take .glb and .gltf files too: Mesh2Motion animals, Khronos samples, Blender exports. No Blender round trip needed.

> **Quick start**
> 1. Install the MeshImporter change (next pages), build **MeshImporter**, restart Sandbox.
> 2. Import Mesh window: **Batch import...**, then **Add FBX / glTF files...** and pick the .glb.
> 3. Animals: **Import as Skinned meshes (.skin)** and a fresh **Save to** folder. Import.
> 4. Asset Browser: import the **<name>.fbx** copy it left there, with **Animation** ticked: .chr, .cdf and the .caf clips.
> 5. Character Tool: open the .cdf, turn **Bind Pose** off, play a clip.


> **Tip**
> The FBX copy kept next to the mesh is a normal FBX. Re-import it from the Asset Browser any time, like any other FBX.


> **Common Mistake**
> A Mesh2Motion export with Contents **Skeleton + Animations** has no mesh, so nothing becomes a clip. Export with Contents **Default**.


### It works if…

**It works if…**
- The summary says the glTF file was turned into FBX first.
- The model stands upright in the Character Tool.
- Walk plays with Bind Pose off.

*Every setting and step is on the next pages: "5.15 Engine change: glTF and GLB import: in detail".*
