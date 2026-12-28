# 1.14 Character Select: From any graph, and on each Animation Set
tags: character, select, svfire, manual, cryengine
about: From any graph, and on each Animation Set: Node, Characters::Apply Player Character, Animations::Set Character Folder, Animations::Set Animation Folder, Animations::Get Animation Folder
status: reference (svfire manual v48)
---
### From any graph, and on each Animation Set

| Node | What it does |
| --- | --- |
| Characters::Apply Player Character | Apply Character on the entity's Character Select. Entity empty: the Local Player. |
| Game Tokens::Set String, token player_character | Chooses the character before the level loads, from a menu level with no player. Character Select wears it at start. |
| Animations::Set Character Folder | Every Animation Set on Entity (empty: the player) uses Character Folder plus the last part of its own folder. Found is false when there are no sets. |
| Animations::Set Animation Folder | The set(s) whose Set Names include Set Name use Folder. Set Name is a set (pistol), not a character. |
| Animations::Get Animation Folder | The folder the set named Set Name is using now. |
| Set / Get Animation Folder on an Animation Set | The same for one set, from that set's own node. Its title starts with the set's component name: Animation Set pistol::Set Animation Folder. Esc puts the Properties value back. |
