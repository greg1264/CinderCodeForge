# 1.14 Character Select: Sets and folders: two different choices
tags: character, select, svfire, manual, cryengine
about: An Animation Set is one weapon's clips: pistol, sword, orb, bow.
status: reference (svfire manual v48)
---
### Sets and folders: two different choices
An Animation Set is one weapon's clips: pistol, sword, orb, bow. Use Animation Set picks the set when the weapon changes. Each set's **Animation Folder** says which character's clips it plays, so a character change moves every set's folder:

| Set | elvin | demon |
| --- | --- | --- |
| pistol | objects/Characters/elvin/pistol | objects/Characters/demon/pistol |
| sword | objects/Characters/elvin/sword | objects/Characters/demon/sword |
| orb | objects/Characters/elvin/orb | objects/Characters/demon/orb |
| bow | objects/Characters/elvin/bow | objects/Characters/demon/bow |
| Changing weapon moves between rows; changing character moves between columns. The folders stay put until the next character change, so nothing about them runs every frame. |  |  |
