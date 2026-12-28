# 1.6 Animation: Clips found by name
tags: animation, character, svfire, manual, cryengine
about: A set does not need its slots filled in.
status: reference (svfire manual v48)
---
### Clips found by name
A set does not need its slots filled in. When Play From Set gets a name with nothing picked for it, it looks for **<Animation Folder>/<Group>_<name>.caf**. With Group **pistol** and Animation Folder **objects/Characters/geeos/pistol**, the name walkforward plays objects/Characters/geeos/pistol/pistol_walkforward.caf.

| Name sent to Play From Set | Clip it plays (Group pistol) |
| --- | --- |
| idle | pistol_idle.caf, looped. |
| walkforward, walkbackward, strafeleft, straferight | pistol_walkforward.caf and so on, looped. These are the Move Direction Queue's names (chapter 1.4). |
| The same names while Set Running is on | pistol_runforward, pistol_runbackward, pistol_runleft, pistol_runright. If there is no run clip, the walk clip plays at Auto Run Speed. |
| attack1, reload, shoot and the rest of One Shot Names | pistol_attack1.caf and so on, once, on the Action Layer over the walk. |

Put the weapon first in every clip name: pistol_idle, sword_idle. The engine tells clips apart by file name only, not by folder, so two **Walk_mixamo_com.caf** files in different folders collide and only one loads. The log says **Duplicate animation reference not supported**.
