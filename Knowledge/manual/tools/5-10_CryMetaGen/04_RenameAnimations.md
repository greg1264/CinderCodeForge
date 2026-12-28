# 5.10 CryMetaGen: Rename animations
tags: crymetagen, tools, svfire, manual, cryengine
about: Version 0.3.0 adds a Rename animations tab.
status: reference (svfire manual v48)
---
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
