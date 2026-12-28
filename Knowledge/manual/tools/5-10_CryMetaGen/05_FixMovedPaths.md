# 5.10 CryMetaGen: Fix moved paths
tags: crymetagen, tools, svfire, manual, cryengine
about: Version 0.4.0 adds Fix moved paths.
status: reference (svfire manual v48)
---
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
