# 1.14 Character Select: Each character slot
tags: character, select, svfire, manual, cryengine
about: Each character slot: Property, Name, Character File, Material, Animation Folder From / To, Health, Mana, Stamina
status: reference (svfire manual v48)
---
### Each character slot

| Property | What it does |
| --- | --- |
| Name | What the nodes pick it by, such as demon. Letter case does not matter. A slot is only used when it has both a Name and a Character File. There are eight. |
| Character File | The character's .cdf. Each .cdf needs the joints the weapons attach to. |
| Material | Optional override. Empty uses the material in the .cdf, not the old body's. |
| Animation Folder From / To | When this character is applied, From is replaced by To in every Animation Set's own folder and in the Animated Mesh's Default Animation: From elvin, To demon. Empty: Character Select leaves the folders to the graph, and only puts back folders it swapped for the character before. |
| Health, Mana, Stamina | Starting numbers, sent with Character Changed for a new game. Nothing else reads them. |
