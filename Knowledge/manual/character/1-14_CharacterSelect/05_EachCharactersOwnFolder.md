# 1.14 Character Select: Each character's own folder
tags: character, select, svfire, manual, cryengine
about: Each character gets a folder under objects/Characters, with one folder per weapon inside it, named like the original's.
status: reference (svfire manual v48)
---
### Each character's own folder
Each character gets a folder under objects/Characters, with one folder per weapon inside it, named like the original's. The clips keep the original's names, **<group>_<action>.caf**, so pistol_idle.caf is the pistol idle for every character. Only the character part of the path differs, which is all From / To and Set Character Folder change.
Mixamo names its clips differently. Batch import's **Clip name** column (chapter 5.11) gives them these names as they are imported; CryMetaGen's **Rename animations** tab (chapter 5.10) renames clips already in a folder. Use an underscore: pistol idle.caf is a different file.
Each character's .chrparams has to list its own folders, and the weapon folders must have the same names: a demon folder called magic where elvin has orb is not found. A clip that is not in the character's animation list does not play, and the Animation Queue says which file it looked for.
