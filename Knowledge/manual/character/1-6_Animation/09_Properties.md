# 1.6 Animation: Properties
tags: animation, character, svfire, manual, cryengine
about: Properties: Property, Set Names, Animation Folder, Group, One Shot Names, Auto Run Speed, Slot 1 to Slot 20
status: reference (svfire manual v48)
---
### Properties

| Property | What it does |
| --- | --- |
| Set Names | The name Use Animation Set picks this set by, usually the weapon: pistol. Several names separated by commas also work, for example pistolraycast1,pistolraycast2. Not case sensitive. |
| Animation Folder | The folder of the clips, as the animation picker shows it: objects/Characters/geeos/pistol. Several folders separated by commas are searched in order, and the first one that has the clip wins. A leading Assets/ is dropped. Empty: the folder of the first slot that has an animation picked. |
| Group | The clip name prefix: pistol finds pistol_walkforward.caf. One prefix per set. Empty: the first name in Set Names. |
| One Shot Names | Names that play once on the Action Layer instead of looping. Default jump, attack1, attack2, attack3, block, reload, shoot, cast, hit, death, equip. |
| Auto Run Speed | Speed of a walk clip found by name while Set Running is on and there is no run clip. Default 1.5. |
| Slot 1 to Slot 20 | For a clip that does not follow the naming, or needs its own speed. A filled-in slot always wins over the name. Name, Animation, Run Animation, Looped, One Shot, Speed, Run Speed, Blend Time. Leave them empty to go by name only. |
