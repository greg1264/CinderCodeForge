# 2.9 Simple UI Menu in the game: Nodes and signals
tags: simple, menu, the, game, ui, svfire, manual, cryengine
about: Nodes and signals: Node, Show Menu / Hide Menu / Toggle Menu, Is Menu Open, Go To Menu Page, Set Menu Button Text, Set Menu Label Text, Set Menu Button Enabled
status: reference (svfire manual v48)
---
### Nodes and signals

| Node | What it does |
| --- | --- |
| Show Menu / Hide Menu / Toggle Menu | Opens or closes the menu from a graph. Only needed when the toggle key isn't enough. |
| Is Menu Open | True while the menu is showing. |
| Go To Menu Page | Shows a page by name, opening the menu first if needed. |
| Set Menu Button Text | Changes the text of every button with that name. Kept when the layout reloads. |
| Set Menu Label Text | The same for labels: changes the text of every label with that name, on any page. Kept when the layout reloads. |
| Set Menu Button Enabled | Greys out or re-enables every button with that name. |
| Set Menu Sprite | Swaps the picture on every panel or button with that name to another sprite from the menu's atlas. Kept when the layout reloads. |
| Get Menu Field Text | What is currently typed in a field. |
| Set Menu Field Text | Fills in a field, for example with a suggested save name. |


| Signal | Sent when |
| --- | --- |
| Menu Button Clicked | A button is pressed. Carries **Button Name**, **Page** and **Text**. The button's own action runs as well. |
| Menu Text Entered | A field is finished with Enter. Carries **Field Name** and **Text**. |
| Menu Opened / Menu Closed | The frame after the menu opens or closes. |
| Menu Page Changed | The menu shows a different page. Carries **Page**. |
