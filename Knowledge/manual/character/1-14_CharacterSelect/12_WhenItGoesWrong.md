# 1.14 Character Select: When it goes wrong
tags: character, select, svfire, manual, cryengine
about: When it goes wrong: Symptom, has no character named 'enemy', No clips play, and he does not move, could not load ... keeping the old body
status: reference (svfire manual v48)
---
### When it goes wrong

| Symptom | Cause and fix |
| --- | --- |
| has no character named 'enemy' | No slot has that Name and a Character File. Name the slot after what the menu sends. |
| No clips play, and he does not move | The folder is set in IPlayerMovement, every frame: move it to where the character is chosen. Or a Switch on the character name has Default unwired, which stops the chain for every other name. |
| none of these are in the character's animation list | The clip is missing from the character's folder, its name differs (a space for the underscore, magic for orb), or its .chrparams does not list that folder. |
| The new body looks in the old character's folders, such as .../elvin/pistol | Nothing moved the folders: From / To are empty and no Set Character Folder ran. The Default Animation error naming the old folder shows the same. |
| has no Animation Set with 'demon' in its Set Names | Set Animation Folder got the character's name. Give it the set's name (pistol), or use Set Character Folder. |
| could not load ... keeping the old body | The Character File path is wrong. |
| weapon(s) could not go back on the new body | The new .cdf lacks the joint the weapon attaches to. |
| A loaded game has the right body but the old clips | The folder nodes only run on a new game. Run them when a save loads as well. |
