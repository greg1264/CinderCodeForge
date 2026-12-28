# 5.11 Engine change: Batch animation import: First: one character with all 4 ticked
tags: engine, change, batch, animation, import, tools, svfire, manual, cryengine
about: Batch import only adds animations; it needs a skeleton to put them on.
status: reference (svfire manual v48)
---
### First: one character with all 4 ticked
Batch import only adds animations; it needs a skeleton to put them on. Make that the usual way, once per character: import the character's own FBX in the Asset Browser with all four types ticked. svfire's characters each get this first import, then their own batches onto their own .chr.

| File | Comes from | On a re-import |
| --- | --- | --- |
| .cgf | Mesh: the static mesh. | Replaced. |
| .chr | Skeleton. Batch import's Skeleton box points at this file. | Replaced. |
| .skin and .mtl | Skinned Mesh: the body on that skeleton, and its material. | Replaced. |
| .cdf | The skeleton with its skins. This is what Character Select and the Animated Mesh load, and what the character pickers list. | Kept, with any attachments. |


| File | Comes from | On a re-import |
| --- | --- | --- |
| .chrparams | The skeleton's animation list, named like the .chr and listing the import folder. Batch import adds folders to it. | Kept, with every folder in it. |
| The engine change also fixed three ways a character could lose its animations. The .cdf used to be written only with Animation ticked too, so a character imported without it could not be picked. A re-import wrote a new .chrparams over the old one. And a .chrparams the skeleton's asset did not list stayed behind, under its old name, when the skeleton was renamed. Now every skeleton gets its .cdf, an existing .chrparams is kept, and the .chrparams is listed in the skeleton's asset. |  |  |
| The engine finds the list by name: demon.chr reads demon.chrparams and nothing else. Rename characters in the Asset Browser, which moves the listed .chrparams along, not in Explorer. A character made before this change may still need its .chrparams renamed to match, or a .cdf written: a Model line for the .chr and a CA_SKIN attachment for the .skin. |  |  |
