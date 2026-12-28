# 3.11 Driving the HUD and menus from code: Label text, button text and fields
tags: driving, the, hud, and, menus, from, code, logic-in-code, svfire, manual, cryengine
about: The four text setters look interchangeable and are not.
status: reference (svfire manual v48)
---
### Label text, button text and fields
The four text setters look interchangeable and are not. Each writes into its own override list, and the lists are consulted separately when the layout is re-read:

| Call | What it writes into |
| --- | --- |
| SetMenuLabelText | Labels only, in the label list. |
| SetMenuButtonText | Buttons and fields, in the shared text list. |
| SetMenuFieldText | The same shared text list, which is why filling a field and setting a button's caption are the same mechanism. |
| SetMenuSprite | Panels and buttons, in the sprite list. Labels are skipped: a label has no box. |
| Keeping labels apart from buttons is deliberate. A slot panel called **health**, a button called **health** and a label called **health** can coexist, and writing to one does not disturb the others. Within a kind, though, the name is shared across every page, so four labels called **count** all change together. |  |
| The override lists are also what makes a change survive the layout file being saved in the Menu Editor. Setting a label re-reads the layout and then re-applies every override on top, so a live readout is not wiped by an edit while the game runs. **GetMenuFieldText** reads the live text straight from the element, so it reflects whatever the player has typed: |  |
|  |  |
| Numbers have to be made into text first. There is no overload taking an int; format it, then set it. That is the C++ version of the ToString node in chapter 2.9. |  |
