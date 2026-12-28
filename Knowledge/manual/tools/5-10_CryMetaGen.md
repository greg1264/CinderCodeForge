# 5.10 CryMetaGen
tags: crymetagen, tools, svfire, manual, cryengine
about: Make the .cryasset files the Asset Browser needs, for one folder.
status: reference (svfire manual v48)
---

# 5.10 CryMetaGen
Make the .cryasset files the Asset Browser needs, for one folder.

> **Quick start**
> 1. **Browse...** to a folder, like Assets\particles.
> 2. Press **Scan**. Missing files are ticked.
> 3. Press **Write metadata for N checked**.
> 4. Open Sandbox and check the Asset Browser.


> **Tip**
> Overwrite keeps each asset's ID, so anything that refers to it keeps working.


> **Common Mistake**
> Two .schematyc_ent files with the same GUID confuse Sandbox. Move the old copy out of Assets.


### It works if…

**It works if…**
- New .pfx files and entity classes show in the Asset Browser.

*Every setting and node is on the next pages: "5.10 CryMetaGen: in detail".*

## 5.10 CryMetaGen: in detail
Sandbox's Asset Browser only shows files that have a **.cryasset** file next to them, for example fire.pfx and fire.pfx.cryasset. Sandbox's own repair runs over the whole Assets folder, which gets slow as a project grows. CryMetaGen scans only the folder you pick and writes the missing files there.

| Step | Do this |
| --- | --- |
| 1 | **Browse...** to a folder, for example Assets\particles. Tick **Include subfolders** to go deeper inside it. |
| 2 | Press **Scan**. Missing files are ticked automatically. |
| 3 | Press **Write metadata for N checked**. The list rescans when it is done. |


| Status | Meaning |
| --- | --- |
| Missing - can create | No .cryasset, and CryMetaGen can write one. |
| Missing - not supported yet | No .cryasset, but this type is not supported yet (below). |
| OK (has metadata) | Shown when **Also list assets that already have metadata** is ticked. |
| Metadata unreadable | A damaged .cryasset. |
| Orphaned metadata | A .cryasset whose file was deleted or renamed. Reported only, never touched. |


### Overwriting existing metadata
Tick **Overwrite existing metadata** and every supported asset that already has its own .cryasset can be ticked too, as can damaged ones. You are asked to confirm, and each old file is kept as **.cryasset.crymetagen.bak**, a name Sandbox ignores.
• **Each asset keeps its ID.** The guid inside a .cryasset is the asset's identity, so an overwrite keeps it and
anything that refers to the asset keeps working. Damaged files have no readable ID and get a new one. • **Give overwritten files a new ID** makes fresh IDs instead. Use it only on purpose: references to the old IDs break. • **Read-only files** (checked in to source control) are refused.

### Supported types
Particles (.pfx) for now. What it writes matches Sandbox's own .cryasset for a .pfx byte for byte, apart from the ID and file name. Meshes, materials, textures and animations are listed so you can see what is missing, but not written yet, because each stores details (triangle counts, texture lists, source files) that still have to be measured from real files. LOD meshes never get their own file; they are listed inside the main mesh's .cryasset.
Test new metadata with Sandbox closed the first time, then check the asset appears in the Asset Browser when Sandbox opens.

### Schematyc entities
Version 0.2.2 also writes metadata for Schematyc entity files (.schematyc_ent), so an entity class copied in from elsewhere shows in the Asset Browser. Overwrite existing metadata works for them too, keeping each asset's ID. Supported types are now particles and Schematyc entities.

| Field | Written as |
| --- | --- |
| source | Empty, as Sandbox writes it for a Schematyc entity. |
| timestamp | The .schematyc_ent file's modified time. |
| Details | None. |

A type that still cannot be written shows **Can't overwrite: type not supported yet** when Overwrite existing metadata is ticked, rather than a tick box that does nothing.
Two .schematyc_ent files with the same GUID confuse Sandbox, and renaming one is not enough. Move the old copy out of the Assets folder.

### Rename animations
Version 0.3.0 adds a **Rename animations** tab. It renames .caf clips to <group>_<slot>.caf, for example sword_walkforward.caf, the naming the Animation Set finds by itself (chapter 1.6).
The rename did not give working clips on the svfire animations, and why is not known yet. Until it is, re-import the clips and name them <group>_<name> instead. Either way the Animation Set only needs the right file names.

| Step | Do this |
| --- | --- |
| 1 | Close Sandbox. |
| 2 | Folder: the folder with the clips. Only that folder is used, not subfolders. |
| 3 | Group name: sword, pistol, rifle, orb. |
| 4 | Each clip gets a Slot guessed from its name: idle, walkforward, strafeleft, attack1 and so on. Pick or change it in the dropdown; picking one ticks the row. Strafe with no left or right is left blank for you. Own slot name adds a name that is not in the list. |
| 5 | Rename N clips. |


| What | Happens |
| --- | --- |
| The clip and its companions | Renamed together: the .caf, its .caf.cryasset and a .thmb.png. |
| The .cryasset | Only its File path line changes. The ID and the source .fbx stay. |
| The .caf itself | Not edited; it does not store its own name. |
| Red rows | Block the rename: two rows would get the same name, or the new name already exists. |
| Mixamo _Take_001 clips | Hidden unless Hide _Take_001 clips is unticked. |
| Undo last rename | Puts the newest batch back. Every batch is logged in %AppData%\CryMetaGen\renames. |
| Schematyc nodes | A node with the old clip name typed in has to be re-picked afterwards. |


### Fix moved paths
Version 0.4.0 adds **Fix moved paths**. Files like a .cdf keep the full game path of what they use, for example objects/Characters/geeos/Pistol Idle.chr. Move that file into geeos\pistol and the path breaks, and the character stops showing. This tab finds such paths and points them at where a file with the same name is now.

| Step | Do this |
| --- | --- |
| 1 | Close Sandbox. |
| 2 | Assets folder: the project's Assets folder, filled in when the folder below is inside it. |


| Step | Do this |
| --- | --- |
| 3 | Fix files in: the folder whose files get fixed, for example geeos. Pick Assets itself to also fix Schematyc entities and anything else that pointed into the moved folder. |
| 4 | Scan. Green rows can be fixed and are ticked. |
| 5 | Fix N checked. |
| • It looks in .cdf, .cryasset, .mtl, .chrparams, .schematyc_ent, .xml, .adb, .animevents, .bspace, .comb, .pfx and .ent files. Binary files are skipped. • Only the folder part of a path changes; the file name must match. • A name found more than once uses the copy inside Fix files in. If that is still not one file, the row is orange and left for you. • Relative paths such as ./x.mtl are left alone, because they move with their files. • Each changed file's old version is kept as <name>.crymetagen.bak. |  |


