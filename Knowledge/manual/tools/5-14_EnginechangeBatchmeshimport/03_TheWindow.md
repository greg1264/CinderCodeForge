# 5.14 Engine change: Batch mesh import: The window
tags: engine, change, batch, mesh, import, tools, svfire, manual, cryengine
about: The window: Setting, Add FBX files..., Add folder..., Save to, Import as, Auto, Static
status: reference (svfire manual v48)
---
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
