# 1.14 Character Select: Nodes on Character Select
tags: character, select, svfire, manual, cryengine
about: Nodes on Character Select: Node, Apply Character, Apply Character Index, Step Character, Apply Saved Character, Get Character, Get Character Count
status: reference (svfire manual v48)
---
### Nodes on Character Select

| Node | What it does |
| --- | --- |
| Apply Character | Swaps to the slot with this Name and writes the Name to Save Token. Found is false for an unknown Name. |
| Apply Character Index | The same, by slot number 1 to 8. |
| Step Character | Step 1 applies the next filled slot, -1 the one before; wraps around. Made for arrows on a select screen. Index is the slot applied. |
| Apply Saved Character | Applies the character named in Save Token, for example right after Load Persistent Tokens. |
| Get Character | The character chosen last: Index (0 when none), Name, Health, Mana, Stamina. |
| Get Character Count | Slots with both a Name and a Character File. |
