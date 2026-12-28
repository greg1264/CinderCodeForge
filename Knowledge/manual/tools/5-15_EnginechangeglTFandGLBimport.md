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

## 5.15 Engine change: glTF and GLB import: in detail
CRYENGINE 5.7 only reads FBX. The batch importers now turn each .glb or .gltf into a temporary FBX with the FBX SDK the editor already has, then run the normal FBX import on it: same materials, same .cgf / .skin /.caf as an FBX would give.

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


## 5.15 glTF import: Mesh2Motion animals
Mesh2Motion (free, CC0) has rigged animals with animation sets: fox, cat, dog, horse, panda and more. It exports GLB. These steps take its fox all the way into a level.

| Step | Do this |
| --- | --- |
| 1 | In Mesh2Motion pick the animal and its animations. Export **GLB** with Contents **Default** (mesh, skeleton and animations). |
| 2 | **Batch Mesh Import**: add the .glb, **Import as Skinned meshes (.skin)**, **Save to** a fresh folder such as objects/characters/nfox. |
| 3 | Asset Browser, that folder: import the **<name>.fbx** copy with **Animation** ticked. Out come the .chr, .chrparams, .cdf and one .caf per clip. |
| 4 | **Character Tool**: open the .cdf, turn **Bind Pose** off, play Walk. |
| 5 | Entity: **Animated Mesh** with the .cdf. Leave **Material** empty and **Default Animation** empty. |


### Size and facing
- At scale 1 the Mesh2Motion fox is 1.7 m tall and 3.6 m long. A real fox is about 0.3 of that: scale the Animated Mesh.
- Measure the facing in your level. The svfire fox uses Animated Mesh rotation Z 180 and Navigator Facing Yaw Offset 0.
- Animal setup and the Animal Brain: chapter 1.22.


### Animations only, and Skin from
A glTF with bones and animation but no skinned mesh (an animation pack) needs **Skin from** in Batch Animation Import, set to the character's own .glb, .gltf or .fbx. Bone names match even when three.js dropped the dots (Spine_2.001 = Spine_2001). **In place** holds the hips where they start, as for Mixamo packs (chapter 5.11).

### Where the zip goes

| Step | Do this |
| --- | --- |
| 1 | Close Sandbox and the GameLauncher. |
| 2 | Back up Code\Sandbox\Plugins\MeshImporter in the engine source. |
| 3 | Unzip MeshImporter_Gltf6.zip into Code\Sandbox\Plugins. Check: MeshImporter\GltfToFbx.cpp and MeshImporter\ThirdParty\cgltf\cgltf.h exist. |
| 4 | New files: run CMake (Configure, then Generate) into the solutions folder. Already done for an earlier MeshImporter_Gltf zip? Skip it. |
| 5 | Reload the engine solution, Profile x64. Right-click **MeshImporter**, Build. |
| 6 | Start Sandbox from the engine build. |

New files: GltfToFbx.h / .cpp and ThirdParty/cgltf (cgltf 1.14, MIT licence). Changed: BatchMeshImport.cpp, BatchAnimationImport.cpp, CMakeLists.txt and meshimporter.waf_files.

### When it goes wrong

| Symptom | Cause and fix |
| --- | --- |
| 0 clips: "it has bones and animation but no skinned mesh" | An animation-only file. Set Skin from to the character's file, or export with Contents Default. |
| Clips won't play; the timeline is 0.03 s | Character Tool's Bind Pose is on. Turn it off. |
| The model stands on its tail when a clip plays | Imported with an older converter. Import again into a fresh folder. |
| The model is invisible, about 2 cm tall | That was Mesh2Motion's own FBX export (centimetre label, metre values). Use its GLB. |
| Default.mtl errors in the console | The Animated Mesh Material field says Default. Clear it. |
| One clip keeps playing | Animated Mesh Default Animation is set. Clear it. |
| "Invalid matrix ignored" | An odd entity or component scale. Reset scales, then scale the Animated Mesh only. |
| A .glb dragged into the Asset Browser does nothing | Only the batch importers read glTF. Use Batch import. |


