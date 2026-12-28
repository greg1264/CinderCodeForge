# 6.2 Player and camera: Character Select
tags: player, and, camera, node-reference, svfire, manual, cryengine
about: C++: CCharacterSelectComponent, in Components/CharacterSelect.h.
status: reference (svfire manual v48)
---
### Character Select
**C++:** CCharacterSelectComponent, in Components/CharacterSelect.h. Get it with GetComponent<CCharacterSelectComponent>() on the entity that has it.

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Apply Character** ['m', 'In: Name'] ['m', 'Out: Found'] | Swaps to the character with this Name and writes it to Save Token. Character Changed follows once the new body is in. Found is false for an unknown Name. |
|  |  |
| **Apply Character Index** ['m', 'In: Index'] ['m', 'Out: Found'] | Same as Apply Character, by slot number 1-8. |
|  |  |
| **Step Character** ['m', 'In: Step'] ['m', 'Out: Index'] | For select screen arrows: Step 1 applies the next filled slot, -1 the previous; wraps around. Index is the slot applied (0 when none are filled). |
|  |  |
| **Apply Saved Character** ['m', 'Out: Found'] | Applies the character named in Save Token, e.g. right after Load Persistent Tokens. Found is false when the token is empty or unknown. |
|  |  |
| **Get Character** ['m', 'Out: Index, Name, Health, Mana, Stamina'] | The character chosen last: its slot Index (0 = none, the Animated Mesh's own File), Name and starting Health, Mana, Stamina. |
|  |  |
| **Get Character Count** ['m', 'Out: Count'] | How many slots have both a Name and a Character File. |
|  |  |


| Signal and pins | When it is sent |
| --- | --- |
| **Character Changed** ['m', 'Pins: Name, Index, Health, Mana, Stamina'] | The new character's body is in. On a new game, set max health and so on from these. |
