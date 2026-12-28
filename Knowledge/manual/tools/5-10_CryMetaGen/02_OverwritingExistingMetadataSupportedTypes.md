# 5.10 CryMetaGen: Overwriting existing metadata, Supported types
tags: crymetagen, tools, svfire, manual, cryengine
about: Tick Overwrite existing metadata and every supported asset that already has its own .cryasset can be ticked too, as can damaged ones.
status: reference (svfire manual v48)
---
### Overwriting existing metadata
Tick **Overwrite existing metadata** and every supported asset that already has its own .cryasset can be ticked too, as can damaged ones. You are asked to confirm, and each old file is kept as **.cryasset.crymetagen.bak**, a name Sandbox ignores.
• **Each asset keeps its ID.** The guid inside a .cryasset is the asset's identity, so an overwrite keeps it and
anything that refers to the asset keeps working. Damaged files have no readable ID and get a new one. • **Give overwritten files a new ID** makes fresh IDs instead. Use it only on purpose: references to the old IDs break. • **Read-only files** (checked in to source control) are refused.

### Supported types
Particles (.pfx) for now. What it writes matches Sandbox's own .cryasset for a .pfx byte for byte, apart from the ID and file name. Meshes, materials, textures and animations are listed so you can see what is missing, but not written yet, because each stores details (triangle counts, texture lists, source files) that still have to be measured from real files. LOD meshes never get their own file; they are listed inside the main mesh's .cryasset.
Test new metadata with Sandbox closed the first time, then check the asset appears in the Asset Browser when Sandbox opens.
