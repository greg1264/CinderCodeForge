# 5.11 Engine change: Batch animation import: What changed in the engine
tags: engine, change, batch, animation, import, tools, svfire, manual, cryengine
about: What changed in the engine: File, BatchAnimationImport.h, .cpp, MeshImporterEditor.cpp, AssetImporterFBX.h, .cpp, CMakeLists.txt, meshimporter.waf_files
status: reference (svfire manual v48)
---
### What changed in the engine

| File | Change |
| --- | --- |
| BatchAnimationImport.h, .cpp | New: the window, Clip name, Skin from and In place (through the FBX SDK), the import loop and the .chrparams edit. |
| MeshImporterEditor.cpp | The Batch import toolbar button, on Import Animation only. |
| AssetImporterFBX.h, .cpp | SetSkipExtraTakes and SetClipNameIsFileName, on only while a batch runs. A .cdf for every skeleton; an existing .chrparams and .cdf kept; the .chrparams listed in the skeleton's asset. |
| CMakeLists.txt, meshimporter.waf_files | List the two new files. |
| Every change is marked [svfire]; search for it to find them. A fresh engine download does not have the change: unzip again and build MeshImporter again. |  |
