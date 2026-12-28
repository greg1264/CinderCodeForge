# 5.11 Engine change: Batch animation import
tags: engine, change, batch, animation, import, tools, svfire, manual, cryengine
about: Many Mixamo FBX animations at once, named for the Animation Sets and listed on one skeleton. Needs the engine built from source.
status: reference (svfire manual v48)
---
# 5.11 Engine change: Batch animation import
Many Mixamo FBX animations at once, named for the Animation Sets and listed on one skeleton. Needs the engine built from source.

> **Quick start**
> 1. Close Sandbox. Unzip MeshImporter_BatchImport.zip into **Code\Sandbox\Plugins** of the engine source, replacing files. In the engine's solution, right-click **MeshImporter** and pick Build.
> 2. First, one character: import its FBX in the Asset Browser with **all 4** ticked (Mesh, Skeleton, Skinned Mesh, Animation). That makes its .chr, .skin, .cdf and .chrparams.
> 3. Tools > FBX Import > Animation, then **Batch import** on its toolbar.
> 4. Add FBX files... and type each **Clip name**, such as pistol_idle.
> 5. Set Save clips to, pick the .chr as Skeleton and press Import. A Mixamo pack also needs **Skin** **from**: the pack's character FBX.


> **Tip**
> Mixamo packs have no With Skin and no In Place option. Skin from and In place do both, on temporary copies; the pack's files stay as they are.


> **Common Mistake**
> Unzipping into svfire's Code folder. MeshImporter is part of Sandbox, not Game.dll: the zip goes into the engine source, where the other Sandbox plugins are.


### It works if…

**It works if…**
- Batch import is on the Import Animation toolbar.
- Each FBX gives one clip, called exactly its Clip name, and no skeleton, mesh or material.
- The skeleton's .chrparams, named like the .chr, lists the folder.

*Every setting and node is on the next pages: "5.11 Engine change: Batch animation import: in detail".*
