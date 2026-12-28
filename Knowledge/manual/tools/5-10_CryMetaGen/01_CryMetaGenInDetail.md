# 5.10 CryMetaGen: CryMetaGen: in detail
tags: crymetagen, tools, svfire, manual, cryengine
about: Sandbox's Asset Browser only shows files that have a .cryasset file next to them, for example fire.pfx and fire.pfx.cryasset.
status: reference (svfire manual v48)
---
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
