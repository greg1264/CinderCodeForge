# 1.14 Character Select: Moving the sets to the character
tags: character, select, svfire, manual, cryengine
about: Three ways. Pick one per project.
status: reference (svfire manual v48)
---
### Moving the sets to the character
Three ways. Pick one per project.

| Way | Set up | What it does |
| --- | --- | --- |
| On the slot | Animation Folder From elvin, To demon. No nodes. | At the end of each swap, every set and the Default Animation. A character with empty From / To puts the own folders back. |
| Graph: one node per character | **Animations::Set Character Folder**, Character Folder objects/Characters/demon, Entity empty. | Every set keeps the last part of its own folder: .../elvin/pistol becomes .../demon/pistol. |
| Graph: one set at a time | **Animations::Set Animation Folder**, Set Name pistol, Folder objects/Characters/demon/pistol. | Only the set whose Set Names include pistol. One node per set. |

Run the graph nodes once, where the character is chosen: after Apply
Player Character, or on Character Changed, and again when a saved game loads. Leave **Entity** empty for the player; Apply Player Character's Found is a yes or no, not an entity.
With From / To empty, Character Select leaves these folders alone, even when a weapon in hand makes the swap finish a few frames after the graph ran.
