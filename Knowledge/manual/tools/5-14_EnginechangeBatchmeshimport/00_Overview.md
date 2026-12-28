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
