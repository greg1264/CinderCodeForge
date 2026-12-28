# 5.14 Engine change: Batch mesh import
tags: engine, change, batch, mesh, import, tools, svfire, manual, cryengine
about: Many FBX files at once into static meshes (.cgf) or skins (.skin), each with its own material. Needs the engine built from source.
status: reference (svfire manual v48)
---

# 5.14 Engine change: Batch mesh import
Many FBX files at once into static meshes (.cgf) or skins (.skin), each with its own material. Needs the engine built from source.

> **Quick start**
> 1. Close Sandbox. Unzip MeshImporter_BatchMesh.zip into **Code\Sandbox\Plugins** of the engine source, replacing files.
> 2. A file was added, so run CMake for the engine (Configure, Generate), then build the **MeshImporter** project.
> 3. Open the **Import Mesh** window and press **Batch import...** on its toolbar.
> 4. **Add FBX files...** or **Add folder...**, and set **Save to**: a folder inside Assets, like objects/props/rocks.
> 5. Leave Import as on **Auto** and press **Import**.


> **Tip**
> A pack whose textures all share names (diffuse.png, normal.png): tick **Each file in its own folder**, so they do not overwrite each other.


> **Common Mistake**
> Unzipping into svfire's Code folder. MeshImporter is part of Sandbox: the zip goes into the engine source, next to the other Sandbox plugins.


### It works if…

**It works if…**
- Batch import... is on the Import Mesh toolbar.
- The summary lists how many files, meshes, skins and materials came out.
- Each mesh has its own .mtl next to it in the Asset Browser.

*Every setting and node is on the next pages: "5.14 Engine change: Batch mesh import: in detail".*

## 5.14 Engine change: Batch mesh import: in detail
The Import Mesh window takes one FBX at a time. Batch Mesh Import runs the Asset Browser's own FBX importer on each file with one box ticked: Mesh for a .cgf, or Skinned Mesh for a .skin. So every file gives exactly what a single Asset Browser import with that box ticked gives. It lives in the same plugin as the batch animation import (chapter 5.11), and this zip holds both.

### Where the zip goes

| Step | Do this |
| --- | --- |
| 1 | Close Sandbox and the GameLauncher: running copies lock the DLLs. |
| 2 | Back up Code\Sandbox\Plugins\MeshImporter in the engine source, e.g. D:\CRYENGINE_Source-5.7.1broken. |
| 3 | Unzip MeshImporter_BatchMesh.zip into Code\Sandbox\Plugins and say yes to replacing files. Check: MeshImporter\BatchMeshImport.cpp exists. |
| 4 | Open the CMake GUI with Where to build set to <engine>\solutions_cmake\win64. Configure, then Generate. |
| 5 | Open the engine solution in solutions_cmake\win64 (not the game's), Profile x64. Right-click MeshImporter, Build. |
| 6 | Start Sandbox from the engine build. |

The zip also holds engine code install.txt: the same steps for any later change to engine code. Only edited files, nothing added or removed: skip step 4.

### The window

| Setting | What it does |
| --- | --- |
| Add FBX files... | Picks any number of .fbx files. |
| Add folder... | Every FBX in a folder and its subfolders. Files already listed are skipped. Remove selected and Clear take files off. |
| Save to | A folder inside the project's Assets, e.g. objects/props/rocks. Browse... only accepts a folder inside Assets. |
| Import as | **Auto**: skinned files become .skin, the rest .cgf (checked with the FBX SDK first). **Static**: all .cgf, skinned ones in their bind pose. **Skinned**: all .skin; files with no skin give nothing and are listed. |
| Each file in its own folder | A subfolder named after each file, for packs whose textures share names. |
| Replace meshes that already exist | Off: a mesh already there is left alone. Materials are always kept. |
| Import | Runs. Stop on the progress box ends after the current file. The summary also goes to the console as [Batch Mesh Import]. |


### What comes out

| File | What it is |
| --- | --- |
| .cgf or .skin, + .cryasset | The mesh, named after the FBX. The source .fbx is copied next to it. |
| .mtl | Its material, named after the file. Made once and never overwritten, so material edits survive a re-import. |
| Textures | The ones the FBX points to. |
| No .chr or .cdf | Skeletons and characters still come from a normal import (chapter 5.11, first step). |

A .skin is not tied to one skeleton: it fits any skeleton with the same joint names, like a Mixamo outfit on any Mixamo character. Add it in Character Tool as a skin attachment.

### When it does not work

| Message or problem | Fix |
| --- | --- |
| No Batch import... button | MeshImporter was not rebuilt, or Sandbox runs from another build. The Import Animation window's Batch import is the animation one (5.11). |
| "Pick a folder inside the project's Assets folder" | Save to points outside Assets. |
| A file "(could not open it)" | The FBX SDK cannot read it. Re-export it from the modelling program. |
| A file "(no skinned mesh in it?)" | Import as is Skinned and the file has no skin. Use Auto. |
| Textures overwrite each other | Tick Each file in its own folder and import again. |


