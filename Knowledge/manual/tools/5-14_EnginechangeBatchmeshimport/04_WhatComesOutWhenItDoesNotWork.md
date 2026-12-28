# 5.14 Engine change: Batch mesh import: What comes out, When it does not work
tags: engine, change, batch, mesh, import, tools, svfire, manual, cryengine
about: A .skin is not tied to one skeleton: it fits any skeleton with the same joint names, like a Mixamo outfit on any Mixamo character.
status: reference (svfire manual v48)
---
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
