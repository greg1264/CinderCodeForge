# 2.9 Simple UI Menu in the game: Doing something custom from a button, Changing a label while the game runs
tags: simple, menu, the, game, ui, svfire, manual, cryengine
about: Give the button action none and a clear Name.
status: reference (svfire manual v48)
---
### Doing something custom from a button
Give the button action **none** and a clear Name. In the entity's graph, start from **Menu Button Clicked**. If only one button uses action none you can connect your nodes straight to it; with several, run **Button Name** into a **Switch [String]** and give each button its own output.

### Changing a label while the game runs
**Set Menu Label Text** writes into a named label, so a menu can show live numbers: a health readout, a potion count, a slot's item name. The text input is a string, so a number from a game token goes through **ToString** first. **Found** is false when no label has that name.
