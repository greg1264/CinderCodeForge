# 5.11 Engine change: Batch animation import: Mixamo packs: Skin from and In place
tags: engine, change, batch, animation, import, tools, svfire, manual, cryengine
about: A pack, such as the Pro Longbow Pack, is one character FBX with its skin plus animation files with no skin.
status: reference (svfire manual v48)
---
### Mixamo packs: Skin from and In place
A pack, such as the Pro Longbow Pack, is one character FBX with its skin plus animation files with no skin. The engine's converter makes no clip from a file with no skin, and packs have no With Skin download. Nor do they have In Place, so a walk carries the hips forward, 139 cm in standing walk forward.

| Setting | What happens to each file |
| --- | --- |
| Skin from | A file with no skin is copied, with the Skin from character's skin added and this file's motion on its bones, matched by name. The clip is made from the copy. |
| In place | On each level axis where the hips end more than 10 cm from where they started, they are held at their first position. Axes without travel keep their sway, and idles are left alone. |
| Both work on temporary copies; the pack's files are never changed, and the original small FBX is the one kept next to the clip. Lunges such as standing dive forward stay on the spot too, which is what a game that moves the character itself wants. |  |
