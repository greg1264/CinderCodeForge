# 1.6 Animation: When Play From Set finds nothing
tags: animation, character, svfire, manual, cryengine
about: A clip also has to be in the character's animation list, the .chrparams next to its .chr.
status: reference (svfire manual v48)
---
### When Play From Set finds nothing
A clip also has to be in the character's animation list, the .chrparams next to its .chr. When nothing is found, the warning lists every path it tried:

```cpp
[Animation Queue] 'mplayer': Animation Set 'pistol' has no
animation picked for 'idle', and none of these are in the
character's animation list:
'objects/Characters/geeos/pistol/pistol_idle.caf'
```

| Mistake | Fix |
| --- | --- |
| Set Names holds directions (walkforward, walkbackward) | Set Names is the weapon: pistol. |
| Group lists several weapons (sword,pistol,orb) | One prefix per set, and one set per weapon. |
| Play From Set is given the weapon name | The weapon goes to Use Animation Set. Play From Set gets idle, walkforward, attack1. |
| Warning says Animation Folder / Group aren't set | Fill in Animation Folder, or pick an animation in one slot so its folder is used. |
| Error: Animation file ... not found in Animation List | Animated Mesh's own Animation property still names an old clip. Clear it or pick the new one. |
